using Shared_Layer.API_Responses;
using Shared_Layer.DTOs;


namespace BLL.Services.Interfaces.UserServic
{
    public interface IUserProgressService
    {
        /// <summary>
        /// Retrieves a summary dashboard of the user's progress.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A DTO containing summary data like total points and lesson counts.</returns>
        Task<Result<UserDashboardDto?>> GetUserDashboardAsync(int userId);

        /// <summary>
        /// Retrieves the detailed progress for all lessons a user has started.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A list of DTOs, each representing progress in a specific lesson.</returns>
        Task<Result<IEnumerable<UserProgressDto>?>> GetLessonProgressForUserAsync(int userId);
    }
}
