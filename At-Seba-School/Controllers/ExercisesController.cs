using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Shared_Layer.API_Responses;
using Shared_Layer.DTOs;

namespace At_Seba_School.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExercisesController : ControllerBase
    {
        private readonly IExerciseService _exerciseService;

        public ExercisesController(IExerciseService exerciseService)
        {
            _exerciseService = exerciseService;
        }

        // --- [Endpoints جديدة] ---

        /// <summary>
        /// [جديد]: جلب جميع التمارين المرتبطة بدرس معين.
        /// </summary>
        /// <param name="lessonId">معرف الدرس</param>
        [HttpGet("lesson/{lessonId}")]
        [ProducesResponseType(typeof(Result<IEnumerable<ExerciseDto>>), 200)]
        [ProducesResponseType(typeof(Result<object>), 404)]
        public async Task<IActionResult> GetByLessonId(int lessonId)
        {
            var exercises = await _exerciseService.GetExercisesForLessonAsync(lessonId);

            if (exercises == null || !exercises.Any())
            {
                return NotFound(Result<object>.Fail($"No exercises found for lesson with ID {lessonId}."));
            }

            return Ok(Result<IEnumerable<ExerciseDto>>.Ok(exercises));
        }

        /// <summary>
        /// [جديد]: جلب تمرين معين باستخدام المعرف الخاص به.
        /// </summary>
        /// <param name="id">معرف التمرين</param>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Result<ExerciseDto>), 200)]
        [ProducesResponseType(typeof(Result<object>), 404)]
        public async Task<IActionResult> GetById(int id)
        {
            var exercise = await _exerciseService.GetExerciseByIdAsync(id);

            if (exercise == null)
            {
                return NotFound(Result<object>.Fail($"Exercise with ID {id} not found."));
            }

            return Ok(Result<ExerciseDto>.Ok(exercise));
        }

        /// <summary>
        /// [جديد]: جلب عدد محدد من التمارين العشوائية لدرس معين (للاختبارات).
        /// </summary>
        /// <param name="lessonId">معرف الدرس</param>
        /// <param name="count">عدد الأسئلة المطلوبة</param>
        [HttpGet("lesson/{lessonId}/quiz")]
        [ProducesResponseType(typeof(Result<IEnumerable<ExerciseDto>>), 200)]
        [ProducesResponseType(typeof(Result<object>), 404)]
        public async Task<IActionResult> GetRandomQuiz(int lessonId, [FromQuery] int count = 5) // القيمة الافتراضية 5 أسئلة
        {
            var exercises = await _exerciseService.GetRandomQuizForLessonAsync(lessonId, count);

            if (exercises == null || !exercises.Any())
            {
                return NotFound(Result<object>.Fail($"Could not generate a quiz for lesson with ID {lessonId}."));
            }

            return Ok(Result<IEnumerable<ExerciseDto>>.Ok(exercises));
        }

        // --- [Endpoint حالي] ---

        /// <summary>
        /// استقبال إجابة الطالب على تمرين معين.
        /// </summary>
        [HttpPost("submit")]
        [ProducesResponseType(typeof(Result<AnswerResultDto>), 200)]
        [ProducesResponseType(typeof(Result<object>), 400)]
        [ProducesResponseType(typeof(Result<object>), 404)]
        public async Task<IActionResult> SubmitAnswer([FromQuery] int userId, [FromBody] SubmitAnswerDto answerDto)
        {
            // ملاحظة: في بيئة الإنتاج، سيأتي معرف المستخدم من الـ Token وليس كـ Query Parameter
            if (answerDto == null)
            {
                return BadRequest(Result<AnswerResultDto>.Fail("Answer data is required."));
            }

            var result = await _exerciseService.SubmitAnswerAsync(userId, answerDto);

            if (result == null)
            {
                return NotFound(Result<AnswerResultDto>.Fail("Exercise not found."));
            }

            return Ok(Result<AnswerResultDto>.Ok(result));
        }
    }
}