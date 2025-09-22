using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces.Public;


namespace BLL.Services.Implementaion
{
    public class GamificationService : IGamificationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GamificationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // [Expert's Note]: هذه الدالة مسؤولة عن تسجيل الإجابة الصحيحة وتحديث النقاط
        public async Task<UserProgress> RecordCorrectAnswerAsync(int userId, Exercise exercise)
        {
            // الخطوة 1: التأكد من أن المستخدم لم يجب على هذا السؤال من قبل
            bool alreadyAnswered = await _unitOfWork.UserExerciseAttempts
                .AnyAsync(a => a.UserId == userId && a.ExerciseId == exercise.Id && a.IsCorrect);
            if (alreadyAnswered)
            {
                var progress = await _unitOfWork.UserProgress.GetUserProgressAsync(userId, exercise.LessonId);
                if (progress == null)
                {
                    // هذا الوضع لا يجب أن يحدث. وجود محاولة سابقة يعني وجوب وجود سجل تقدم.
                    // إطلاق استثناء هنا هو الخيار الصحيح للإشارة إلى وجود بيانات غير متناسقة.
                    throw new InvalidOperationException("User progress not found for a lesson that has already been attempted.");
                }
                return progress;
            }

            // الخطوة 2: تسجيل المحاولة الصحيحة
            var newAttempt = new UserExerciseAttempt
            {
                UserId = userId,
                ExerciseId = exercise.Id,
                LessonId = exercise.LessonId,
                IsCorrect = true
            };
            await _unitOfWork.UserExerciseAttempts.AddAsync(newAttempt);

            // الخطوة 3: تحديث نقاط الدرس (UserProgress)
            var userProgress = await _unitOfWork.UserProgress.GetUserProgressAsync(userId, exercise.LessonId);

            if (userProgress == null)
            {
                userProgress = new UserProgress
                {
                    UserId = userId,
                    LessonId = exercise.LessonId,
                    PointsEarned = exercise.Points, // استخدام النقاط من التمرين نفسه
                    LastAttempt = DateTime.UtcNow
                };
                await _unitOfWork.UserProgress.AddAsync(userProgress);
            }
            else
            {
                userProgress.PointsEarned += exercise.Points; // إضافة النقاط الجديدة
                userProgress.LastAttempt = DateTime.UtcNow;
                _unitOfWork.UserProgress.Update(userProgress);
            }

            // الخطوة 4: التحقق مما إذا كان الدرس قد اكتمل
            await CheckLessonCompletionAsync(userProgress);

            await _unitOfWork.SaveChangesAsync();
            return userProgress;
        }

        // [Expert's Note]: دالة جديدة للتحقق من إكمال الدرس
        private async Task CheckLessonCompletionAsync(UserProgress progress)
        {
            if (progress.IsCompleted) return; // تم إكماله بالفعل

            // جلب عدد التمارين الكلي في الدرس
            int totalExercises = await _unitOfWork.Exercises.CountAsync(e => e.LessonId == progress.LessonId);

            // جلب عدد الإجابات الصحيحة للطالب في هذا الدرس
            int correctAnswers = await _unitOfWork.UserExerciseAttempts
                .CountAsync(a => a.UserId == progress.UserId && a.LessonId == progress.LessonId && a.IsCorrect);

            if (correctAnswers >= totalExercises)
            {
                progress.IsCompleted = true;
                _unitOfWork.UserProgress.Update(progress);
            }
        }

        // [Expert's Note]: هذه الدالة هي المكان الذي تضع فيه منطق منح الأوسمة
        // يمكن استدعاؤها بعد كل إجابة صحيحة
        public async Task CheckAndAwardBadgesAsync(int userId)
        {
            var userBadges = await _unitOfWork.UserBadges.GetBadgesByUserIdAsync(userId);
            var userBadgeIds = userBadges.Select(ub => ub.BadgeId).ToList();

            // مثال 1: وسام "المثابر الصغير" عند إكمال أول درس
            var firstLessonBadge = await _unitOfWork.Badges.FindFirstOrDefaultAsync(b => b.Name == "المثابر الصغير");
            if (firstLessonBadge != null && !userBadgeIds.Contains(firstLessonBadge.Id))
            {
                int completedLessonsCount = await _unitOfWork.UserProgress.CountAsync(up => up.UserId == userId && up.IsCompleted);
                if (completedLessonsCount >= 1)
                {
                    await _unitOfWork.UserBadges.AddAsync(new UserBadge { UserId = userId, BadgeId = firstLessonBadge.Id });
                }
            }

            // مثال 2: وسام "نجم النقاط" عند الوصول إلى 100 نقطة
            var pointsBadge = await _unitOfWork.Badges.FindFirstOrDefaultAsync(b => b.Name == "نجم النقاط");
            if (pointsBadge != null && !userBadgeIds.Contains(pointsBadge.Id))
            {
                int totalPoints = await _unitOfWork.UserProgress.GetUserTotalPointsAsync(userId);
                if (totalPoints >= 100)
                {
                    await _unitOfWork.UserBadges.AddAsync(new UserBadge { UserId = userId, BadgeId = pointsBadge.Id });
                }
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
