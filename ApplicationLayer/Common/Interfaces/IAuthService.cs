using ApplicationLayer.Common.Models;
using ApplicationLayer.Features.Auth;
using ApplicationLayer.Features.Auth.DTOs;
using ApplicationLayer.Features.User.DTOs;
using DomainLayer.Enums;

namespace ApplicationLayer.Common.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResult>> RegisterAsync(RegisterRequestDto request, UserRole role = UserRole.User);
    Task<Result<AuthResult>> LoginAsync(LoginRequestDto request);
    Task<Result<AuthResult>> RefreshAsync(string  refreshToken);
    Task<Result<bool>> RevokeRefreshTokenAsync(string refreshToken);
}