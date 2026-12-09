using ApplicationLayer.Common.Interfaces;
using ApplicationLayer.Common.Models;
using ApplicationLayer.Common.Settings;
using ApplicationLayer.Features.Auth.DTOs;
using DomainLayer.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ApplicationLayer.Features.Auth;

public class AuthService(
    IDataContext context,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IOptions<JwtSettings> jwtSettings,
    IUserRepository userRepository)
    : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;

    public async Task<Result<AuthResult>> RegisterAsync(RegisterRequestDto request, UserRole role = UserRole.User)
    {
        // if username already exists
        request.Username = request.Username.Trim();
        var existingUser = await context.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (existingUser != null)
        {
            return Result.Failure<AuthResult>("This username is already registered"); // Bu telefon raqami allaqachon ro'yxatdan o'tgan
        }

        // create new user
        var user = new DomainLayer.Entities.User()
        {
            Username = request.Username,
            PasswordHash = passwordHasher.Hash(request.Password),
            Role = role,
            IsActive = true
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        // generate token
        var token = jwtTokenService.GenerateToken(user);

        // generate refresh token
        var refreshToken = await userRepository.CreateRefreshTokenAsync(user.Id);

        if (string.IsNullOrEmpty(refreshToken))
        {
            return Result.Failure<AuthResult>("Unable to create refresh token");
        }

        var authResponse = new AuthResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Role = user.Role.ToString(),
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes)
        };

        var authResult = new AuthResult(authResponse, refreshToken);

        return authResult;
    }

    public async Task<Result<AuthResult>> LoginAsync(LoginRequestDto request)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive);

        if (user == null)
        {
            return Result.Failure<AuthResult>("Invalid username or password ");
        }

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result.Failure<AuthResult>("Invalid username or password");
        }

        var token = jwtTokenService.GenerateToken(user);

        // generate refresh token
        var refreshToken = await userRepository.CreateRefreshTokenAsync(user.Id);

        if (string.IsNullOrEmpty(refreshToken))
        {
            return Result.Failure<AuthResult>("Unable to create refresh token");
        }

        var authResponse = new AuthResponse
        {
            UserId = user.Id,
            Username = user.Username,
            Role = user.Role.ToString(),
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes)
        };

        var authResult = new AuthResult(authResponse, refreshToken);
        return  authResult;
    }

    public async Task<Result<AuthResult>>  RefreshAsync(string refreshToken)
    {
        var dbToken = await userRepository.GetRefreshTokenAsync(refreshToken);

        if (dbToken is null || dbToken.ExpiresAt < DateTime.UtcNow)
        {
            return Result.Failure<AuthResult>("Invalid refresh token");
        }

        if (dbToken.IsRevoked)
        {
            return Result.Failure<AuthResult>("Refresh token has been revoked");
        }

        var user = await userRepository.GetUserById(dbToken.UserId);
        if (!user!.IsActive)
        {
            return Result.Failure<AuthResult>("Account is inactive");
        }

        var token = jwtTokenService.GenerateToken(user!);

        var authResponse = new AuthResponse
        {
            UserId = user!.Id,
            Username = user.Username,
            Role = user.Role.ToString(),
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes)
        };

        var authResult = new AuthResult(authResponse, refreshToken);
        return authResult;
    }

    public async Task<Result<bool>> RevokeRefreshTokenAsync(string refreshToken)
    {
        var isRevoked = await userRepository.RevokeRefreshTokenAsync(refreshToken);
        if (isRevoked is null)
        {
            return false;
        }

        return isRevoked;
    }
}