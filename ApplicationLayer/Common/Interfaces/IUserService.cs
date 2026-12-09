using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.User.DTOs;

namespace ApplicationLayer.Common.Interfaces;

public interface IUserService
{
    Task<Result<GetUserDto>> GetUserByIdAsync(Guid userId);

    //TODO: Complete the user interface & implement User Service
}