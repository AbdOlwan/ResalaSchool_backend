using BLL.Services.Interfaces.UserServic;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace At_Seba_School.Controllers
{
    [ApiController]
    [Route("api/users/{userId}/progress")] // Best practice: Nest progress routes under the user
    public class UserProgressController : ControllerBase
    {
        private readonly IUserProgressService _userProgressService;

        public UserProgressController(IUserProgressService userProgressService)
        {
            _userProgressService = userProgressService;
        }

        /// <summary>
        /// Gets a summary dashboard for a specific user, including total points and lesson counts.
        /// </summary>
        /// <param name="userId">The user's ID from the route.</param>
        /// <returns>A dashboard summary object.</returns>
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetUserDashboard(int userId)
        {
            // Note for MVP: In a real app with JWT, you'd verify that the logged-in user
            // is authorized to view this data, or you'd get the userId from the token itself.
            var result = await _userProgressService.GetUserDashboardAsync(userId);

            if (!result.Success)
            {
                // This would typically happen if the user ID does not exist.
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Gets a detailed list of all lessons the user has made progress in.
        /// </summary>
        /// <param name="userId">The user's ID from the route.</param>
        /// <returns>A list of lesson progress details.</returns>
        [HttpGet("lessons")]
        public async Task<IActionResult> GetDetailedLessonProgress(int userId)
        {
            var result = await _userProgressService.GetLessonProgressForUserAsync(userId);

            // This endpoint is designed to always return a successful result with a (possibly empty) list.
            return Ok(result);
        }
    }
}
