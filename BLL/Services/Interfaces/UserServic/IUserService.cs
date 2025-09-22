using Shared_Layer.API_Responses;
using Shared_Layer.DTOs;

namespace BLL.Services.Interfaces.UserServic
{
    public interface IUserService
    {
        Task<Result<UserDto?>> GetUserByIdAsync(int id);
        Task<Result<UserDto?>> GetUserProfileAsync(int id);
        Task<Result<IEnumerable<UserDto>?>> GetAllUsersAsync();
        Task<Result<UserDto?>> RegisterAsync(RegisterUserDto registerDto);
        Task<Result<UserDto?>> LoginAsync(LoginRequestDto loginDto);
    }
}
