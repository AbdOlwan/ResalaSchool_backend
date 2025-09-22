using DAL.Entities;


namespace BLL.Services.Interfaces
{
    public interface IGamificationService
    {
        Task<UserProgress> RecordCorrectAnswerAsync(int userId, Exercise exercise);
        Task CheckAndAwardBadgesAsync(int userId);
    }

}
