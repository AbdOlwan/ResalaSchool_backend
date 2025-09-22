using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Shared_Layer.API_Responses;
using Shared_Layer.DTOs;

namespace At_Seba_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EducationalContentController : ControllerBase
    {
        private readonly IEducationalContentService _educationalContentService;

        public EducationalContentController(IEducationalContentService educationalContentService)
        {
            _educationalContentService = educationalContentService;
        }

        [HttpGet("phases")]
        public async Task<IActionResult> GetPhases()
        {
            var phases = await _educationalContentService.GetPhasesAsync();
            return Ok(Result<IEnumerable<PhaseDto>>.Ok(phases));
        }

        [HttpGet("phases/{phaseId}/grades")]
        public async Task<IActionResult> GetGradesByPhase(int phaseId)
        {
            var grades = await _educationalContentService.GetGradesByPhaseAsync(phaseId);
            return Ok(Result<IEnumerable<GradeDto>>.Ok(grades));
        }

        [HttpGet("grades/{gradeId}/terms")]
        public async Task<IActionResult> GetTermsByGrade(int gradeId)
        {
            var terms = await _educationalContentService.GetTermsByGrradIdAsync(gradeId); // تم تغيير اسم الدالة في الخدمة لتعكس أنها تجلب كل الفصول
            return Ok(Result<IEnumerable<TermDto>>.Ok(terms));
        }

        [HttpGet("courses")]
        public async Task<IActionResult> GetCourses([FromQuery] int gradeId, [FromQuery] int termId)
        {
            var courses = await _educationalContentService.GetCoursesAsync(gradeId, termId);
            return Ok(Result<IEnumerable<CourseDto>>.Ok(courses));
        }

        [HttpGet("courses/{courseId}/units")]
        public async Task<IActionResult> GetUnitsByCourse(int courseId)
        {
            var units = await _educationalContentService.GetUnitsByCourseAsync(courseId);
            return Ok(Result<IEnumerable<UnitDto>>.Ok(units));
        }

        [HttpGet("units/{unitId}/lessons")]
        public async Task<IActionResult> GetLessonsByUnit(int unitId, [FromQuery] int userId)
        {
            // Note for MVP: In a real-world application with authentication (like JWT),
            // the userId would be extracted from the token claims, not passed as a query parameter.
            // This approach is acceptable for an MVP.
            var lessons = await _educationalContentService.GetLessonsByUnitAsync(unitId, userId);
            return Ok(Result<IEnumerable<LessonDto>>.Ok(lessons));
        }

        [HttpGet("lessons/{lessonId}")]
        public async Task<IActionResult> GetLessonDetails(int lessonId)
        {
            var lesson = await _educationalContentService.GetLessonDetailsAsync(lessonId);

            if (lesson == null)
            {
                return NotFound(Result<LessonDetailDto>.Fail("Lesson not found."));
            }

            return Ok(Result<LessonDetailDto?>.Ok(lesson));
        }
    }
}
