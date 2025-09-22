using BLL.Services.Interfaces;
using DAL.Repositories.Interfaces.Public;
using MapsterMapper;
using Shared_Layer.DTOs;

namespace BLL.Services.Implementaion
{
    public class EducationalContentService : IEducationalContentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EducationalContentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PhaseDto>> GetPhasesAsync()
        {
            var phases = await _unitOfWork.Phases.GetAllAsync();
            return _mapper.Map<IEnumerable<PhaseDto>>(phases);
        }

        public async Task<IEnumerable<GradeDto>> GetGradesByPhaseAsync(int phaseId)
        {
            var grades = await _unitOfWork.Grades.GetGradesByPhaseIdAsync(phaseId);
            return _mapper.Map<IEnumerable<GradeDto>>(grades);
        }
        public async Task<IEnumerable<TermDto>> GetTermsByGrradIdAsync(int gradeid)
        {
            var terms = await _unitOfWork.Terms.GetTermsByGrradIdAsync(gradeid);
            return _mapper.Map<IEnumerable<TermDto>>(terms);
        }

        public async Task<IEnumerable<CourseDto>> GetCoursesAsync(int gradeId, int termId)
        {
            var courses = await _unitOfWork.Courses.GetAllAsync(
                filter: c => c.GradeId == gradeId && c.TermId == termId,
                includeProperties: "Grade,Term"
            );
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }

        public async Task<IEnumerable<UnitDto>> GetUnitsByCourseAsync(int courseId)
        {
            var units = await _unitOfWork.Units.GetUnitsByCourseIdAsync(courseId);
            return _mapper.Map<IEnumerable<UnitDto>>(units);
        }

        // [Expert's Note]: تم إعادة صياغة هذه الدالة بالكامل لتحسين الأداء
        // الكود القديم كان يستدعي قاعدة البيانات مرة لكل درس (N+1 Problem)
        // الكود الجديد يستدعيها مرتين فقط مهما كان عدد الدروس، مما يجعله أسرع بكثير
        public async Task<IEnumerable<LessonDto>> GetLessonsByUnitAsync(int unitId, int userId)
        {
            var lessons = await _unitOfWork.Lessons.GetLessonsByUnitIdAsync(unitId);
            var lessonDtos = _mapper.Map<IEnumerable<LessonDto>>(lessons).ToList(); // ToList() للسماح بالتعديل

            if (!lessonDtos.Any())
            {
                return lessonDtos; // إذا لم تكن هناك دروس، ارجع مباشرة
            }

            // 1. احصل على IDs لكل الدروس
            var lessonIds = lessonDtos.Select(l => l.Id);

            // 2. احصل على كل بيانات التقدم دفعة واحدة
            var userProgresses = await _unitOfWork.UserProgress.GetProgressForLessonsAsync(userId, lessonIds);

            // 3. حول القائمة إلى Dictionary لسهولة الوصول (Key هو LessonId)
            var progressMap = userProgresses.ToDictionary(p => p.LessonId);

            // 4. قم بتحديث DTOs باستخدام الـ Dictionary
            foreach (var lessonDto in lessonDtos)
            {
                // حاول الحصول على التقدم من الـ Dictionary
                if (progressMap.TryGetValue(lessonDto.Id, out var progress))
                {
                    lessonDto.UserScore = progress.PointsEarned;
                }
                else
                {
                    lessonDto.UserScore = 0; // القيمة الافتراضية إذا لم يكن هناك تقدم
                }
            }

            return lessonDtos;
        }

        public async Task<LessonDetailDto?> GetLessonDetailsAsync(int lessonId)
        {
            var lesson = await _unitOfWork.Lessons.FindFirstOrDefaultAsync(
                predicate: l => l.Id == lessonId,
                // [Expert's Note]: قمنا بإضافة Contents هنا لضمان تحميل محتوى الدرس أيضاً
                includeProperties: "Contents,Exercises.Options,Exercises.MatchingOptions"
            );

            if (lesson == null) return null;

            return _mapper.Map<LessonDetailDto>(lesson);
        }
    }
}
