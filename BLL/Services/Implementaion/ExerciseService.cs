using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces.Public;
using MapsterMapper;
using Shared_Layer.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BLL.Services.Implementaion
{
    public class ExerciseService : IExerciseService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IGamificationService _gamificationService;

        public ExerciseService(IUnitOfWork unitOfWork, IMapper mapper, IGamificationService gamificationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _gamificationService = gamificationService;
        }

        // ... (دالة SubmitAnswerAsync الموجودة مسبقًا تبقى كما هي)
        public async Task<AnswerResultDto?> SubmitAnswerAsync(int userId, SubmitAnswerDto answerDto)
        {
            // الكود الحالي بدون تغيير
            var exercise = await _unitOfWork.Exercises.FindFirstOrDefaultAsync(
                e => e.Id == answerDto.ExerciseId,
                includeProperties: "Options,MatchingOptions"
            );

            if (exercise == null)
            {
                return null; // Exercise not found
            }

            bool isCorrect = CheckIfAnswerIsCorrect(exercise, answerDto);

            int pointsAwarded = 0;
            if (isCorrect)
            {
                var progress = await _gamificationService.RecordCorrectAnswerAsync(userId, exercise);
                pointsAwarded = exercise.Points;
                await _gamificationService.CheckAndAwardBadgesAsync(userId);
            }

            var result = new AnswerResultDto
            {
                IsCorrect = isCorrect,
                PointsAwarded = pointsAwarded
            };

            if (exercise.Type == ExerciseType.MultipleChoice)
            {
                result.CorrectOptionId = exercise.Options.FirstOrDefault(o => o.IsCorrect)?.Id;
            }

            return result;
        }

        // --- [التطبيقات الجديدة] ---

        public async Task<IEnumerable<ExerciseDto>> GetExercisesForLessonAsync(int lessonId)
        {
            // 1. استدعاء الدالة من الـ Repository
            var exercisesFromDb = await _unitOfWork.Exercises.GetExercisesByLessonIdAsync(lessonId);

            // 2. تحويل القائمة من Entity إلى DTO باستخدام Mapper
            return _mapper.Map<IEnumerable<ExerciseDto>>(exercisesFromDb);
        }

        public async Task<ExerciseDto?> GetExerciseByIdAsync(int exerciseId)
        {
            // نستخدم FindFirstOrDefaultAsync مع تضمين الخيارات لضمان جلب كل البيانات
            var exerciseFromDb = await _unitOfWork.Exercises.FindFirstOrDefaultAsync(
                e => e.Id == exerciseId,
                includeProperties: "Options,MatchingOptions"
            );

            if (exerciseFromDb == null) return null;

            return _mapper.Map<ExerciseDto>(exerciseFromDb);
        }

        public async Task<IEnumerable<ExerciseDto>> GetRandomQuizForLessonAsync(int lessonId, int numberOfQuestions)
        {
            var randomExercisesFromDb = await _unitOfWork.Exercises.GetRandomExercisesForLessonAsync(lessonId, numberOfQuestions);

            return _mapper.Map<IEnumerable<ExerciseDto>>(randomExercisesFromDb);
        }


        private bool CheckIfAnswerIsCorrect(Exercise exercise, SubmitAnswerDto answerDto)
        {
            // الكود الحالي بدون تغيير
            switch (exercise.Type)
            {
                case ExerciseType.MultipleChoice:
                    var correctOption = exercise.Options.FirstOrDefault(o => o.IsCorrect);
                    return correctOption != null && correctOption.Id == answerDto.SelectedOptionId;

                case ExerciseType.FillInBlank:
                    return string.Equals(exercise.CorrectAnswerText, answerDto.AnswerText, StringComparison.OrdinalIgnoreCase);

                // TODO: أضف هنا منطق التحقق لباقي أنواع التمارين
                case ExerciseType.Reorder:
                    return false; // للتنفيذ لاحقاً

                case ExerciseType.Matching:
                    return false; // للتنفيذ لاحقاً

                default:
                    return false;
            }
        }
    }
}