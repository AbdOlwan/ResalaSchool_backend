using BLL.Services.Interfaces.UserServic;
using DAL.Entities;
using DAL.Repositories.Interfaces.Public;
using MapsterMapper;
using Shared_Layer.API_Responses;
using Shared_Layer.DTOs;


namespace BLL.Services.Implementaion.UserService
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        // IConfiguration is no longer needed as we are not generating JWTs
        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<UserDto?>> GetUserByIdAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user == null)
            {
                return Result<UserDto?>.Fail("User not found.");
            }

            var userDto = _mapper.Map<UserDto>(user);
            return Result<UserDto?>.Ok(userDto);
        }

        public async Task<Result<UserDto?>> GetUserProfileAsync(int id)
        {
            // Fetch user with their badges included using the navigation properties
            var user = await _unitOfWork.Users.FindFirstOrDefaultAsync(
                u => u.Id == id,
                includeProperties: "UserBadges.Badge"
            );

            if (user == null)
            {
                return Result<UserDto?>.Fail("User not found.");
            }

            // The mapping from User to UserDto is defined in MappingConfig.cs
            var userDto = _mapper.Map<UserDto>(user);

            // Fetch total points separately using the UserProgressRepository
            userDto.TotalPoints = await _unitOfWork.UserProgress.GetUserTotalPointsAsync(id);

            return Result<UserDto?>.Ok(userDto);
        }

        public async Task<Result<IEnumerable<UserDto>?>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
            return Result<IEnumerable<UserDto>>.Ok(userDtos);
        }

        public async Task<Result<UserDto?>> RegisterAsync(RegisterUserDto registerDto)
        {
            // Check if the user already exists using the method from IUserRepository
            if (await _unitOfWork.Users.CheckUserExistsAsync(registerDto.Email))
            {
                return Result<UserDto?>.Fail("Email is already registered.");
            }

            var user = new User
            {

                FullName = registerDto.FullName,
                Email = registerDto.Email,
                PasswordHash = registerDto.Password
            };

            // Add the new user via the generic repository method
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            // Map the newly created user to a DTO and return it
            var userDto = _mapper.Map<UserDto>(user);
            return Result<UserDto?>.Ok(userDto, "User registered successfully.");
        }

        public async Task<Result<UserDto?>> LoginAsync(LoginRequestDto loginDto)
        {
            // Get the user by email using the method from IUserRepository
            var user = await _unitOfWork.Users.GetUserByEmailAsync(loginDto.Email);

            if (user == null || loginDto.Password != user.PasswordHash)
            {
                return Result<UserDto?>.Fail("Invalid email or password.");
            }

            // If login is successful, return the user's full profile data
            // This reuses the GetUserProfileAsync logic to provide rich data on login
            return await GetUserProfileAsync(user.Id);
        }
    }
}
