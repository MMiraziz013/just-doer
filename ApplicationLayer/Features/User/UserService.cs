using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.User.DTOs;

namespace ApplicationLayer.Features.User;

public class UserService (
    IUserRepository userRepository,
    ICurrentUserService currentUserService,
    IAutoMapper autoMapper) : IUserService
{
    public async Task<Result<GetUserDto>> GetUserByIdAsync(Guid userId)
    {
        var user = await userRepository.GetUserById(userId);

        if (user is null)
        {
            return Result.Failure<GetUserDto>("User is not found");
        }

        var userDto = autoMapper.ToGetUserDto(user);

        return userDto!;
    }

    public async Task<Result<List<GetUserDto>>> GetUsersAsync()
    {
        var users = await userRepository.GetAllUsers();
        var userDtos = users
            .Where(u => u.IsActive)
            .OrderBy(u => u.Username)
            .Select(u => autoMapper.ToGetUserDto(u)!)
            .ToList();

        return userDtos;
    }

    public async Task<Result<GetUserDto>> GetCurrentUserAsync()
    {
        var userId = currentUserService.UserId;
        if (userId is null)
        {
            return Result.Failure<GetUserDto>("Not logged in");
        }

        return await GetUserByIdAsync(userId.Value);
    }
}
