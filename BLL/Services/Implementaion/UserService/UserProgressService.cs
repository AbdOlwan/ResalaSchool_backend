using BLL.Services.Interfaces.UserServic;
using DAL.Repositories.Interfaces.Public;
using MapsterMapper;
using Shared_Layer.API_Responses;
using Shared_Layer.DTOs;


namespace BLL.Services.Implementaion.UserService
{
    public class UserProgressService : IUserProgressService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserProgressService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<UserDashboardDto?>> GetUserDashboardAsync(int userId)
        {
            // First, check if the user exists
            var userExists = await _unitOfWork.Users.AnyAsync(u => u.Id == userId);
            if (!userExists)
            {
                return Result<UserDashboardDto?>.Fail("User not found.");
            }

            // 1. Get total points using the optimized repository method
            var totalPoints = await _unitOfWork.UserProgress.GetUserTotalPointsAsync(userId);

            // 2. Get all progress records for the user to calculate lesson counts
            var userProgressRecords = await _unitOfWork.UserProgress.GetUserProgressByUserIdAsync(userId);

            var completedLessons = 0;
            var inProgressLessons = 0;

            if (userProgressRecords != null && userProgressRecords.Any())
            {
                completedLessons = userProgressRecords.Count(p => p.IsCompleted);
                inProgressLessons = userProgressRecords.Count(p => !p.IsCompleted);
            }

            // 3. Assemble the dashboard DTO
            var dashboard = new UserDashboardDto
            {
                TotalPoints = totalPoints,
                CompletedLessonsCount = completedLessons,
                InProgressLessonsCount = inProgressLessons
            };

            return Result<UserDashboardDto?>.Ok(dashboard);
        }

        public async Task<Result<IEnumerable<UserProgressDto>?>> GetLessonProgressForUserAsync(int userId)
        {
            // [Expert's Note]: It's crucial to include the related "Lesson" entity here
            // to be able to access the Lesson's Title for the DTO.
            // This requires modifying the repository or using the generic repository's include feature.
            var progressRecords = await _unitOfWork.UserProgress.GetAllAsync(
                filter: p => p.UserId == userId,
                includeProperties: "Lesson" // This ensures the Lesson navigation property is loaded
            );

            if (progressRecords == null)
            {
                return Result<IEnumerable<UserProgressDto>>.Ok(new List<UserProgressDto>());
            }

            // Map the entity models to the DTOs
            var progressDtos = _mapper.Map<IEnumerable<UserProgressDto>>(progressRecords);

            return Result<IEnumerable<UserProgressDto>>.Ok(progressDtos);
        }
    }
}
