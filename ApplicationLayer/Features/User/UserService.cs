using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.User.DTOs;

namespace ApplicationLayer.Features.User;

public class UserService (
    IUserRepository userRepository,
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
}