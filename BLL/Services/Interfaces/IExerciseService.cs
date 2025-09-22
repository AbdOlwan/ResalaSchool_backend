using Shared_Layer.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BLL.Services.Interfaces
{
    public interface IExerciseService
    {
        /// <summary>
        /// يستقبل إجابة الطالب ويتحقق منها ويسجل النقاط.
        /// </summary>
        Task<AnswerResultDto?> SubmitAnswerAsync(int userId, SubmitAnswerDto answerDto);

        /// <summary>
        /// [وظيفة جديدة]: جلب كل التمارين الخاصة بدرس معين.
        /// </summary>
        /// <param name="lessonId">معرف الدرس</param>
        /// <returns>قائمة من التمارين على هيئة DTOs.</returns>
        Task<IEnumerable<ExerciseDto>> GetExercisesForLessonAsync(int lessonId);

        /// <summary>
        /// [وظيفة جديدة]: جلب تمرين معين باستخدام المعرف الخاص به.
        /// </summary>
        /// <param name="exerciseId">معرف التمرين</param>
        /// <returns>كائن DTO للتمرين المطلوب.</returns>
        Task<ExerciseDto?> GetExerciseByIdAsync(int exerciseId);

        /// <summary>
        /// [وظيفة جديدة]: جلب عدد محدد من التمارين العشوائية لدرس معين لإنشاء اختبار قصير.
        /// </summary>
        /// <param name="lessonId">معرف الدرس</param>
        /// <param name="numberOfQuestions">عدد الأسئلة المطلوب</param>
        /// <returns>قائمة من التمارين العشوائية.</returns>
        Task<IEnumerable<ExerciseDto>> GetRandomQuizForLessonAsync(int lessonId, int numberOfQuestions);
    }
}