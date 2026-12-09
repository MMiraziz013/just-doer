using ApplicationLayer.Features.Auth.DTOs;

namespace ApplicationLayer.Features.Auth;

public record AuthResult(AuthResponse Response, string RefreshToken);
