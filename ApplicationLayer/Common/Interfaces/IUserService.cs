using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.User.DTOs;

namespace ApplicationLayer.Common.Interfaces;

public interface IUserService
{
    Task<Result<GetUserDto>> GetUserByIdAsync(Guid userId);
    Task<Result<List<GetUserDto>>> GetUsersAsync();
    Task<Result<GetUserDto>> GetCurrentUserAsync();
}
