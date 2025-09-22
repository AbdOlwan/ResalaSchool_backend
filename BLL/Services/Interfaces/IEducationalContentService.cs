using Shared_Layer.API_Responses;
using Shared_Layer.DTOs;

namespace BLL.Services.Interfaces
{
    public interface IEducationalContentService
    {
        Task<IEnumerable<PhaseDto>> GetPhasesAsync();
        Task<IEnumerable<GradeDto>> GetGradesByPhaseAsync(int phaseId);
        Task<IEnumerable<TermDto>> GetTermsByGrradIdAsync(int gradeid);
        Task<IEnumerable<CourseDto>> GetCoursesAsync(int gradeId, int termId);
        Task<IEnumerable<UnitDto>> GetUnitsByCourseAsync(int courseId);
        Task<IEnumerable<LessonDto>> GetLessonsByUnitAsync(int unitId, int userId);
        Task<LessonDetailDto?> GetLessonDetailsAsync(int lessonId);
    }


}
