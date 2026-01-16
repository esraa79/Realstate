using Pharmacy.Application.DTOs;

namespace Pharmacy.Application.Interfaces;

public interface IAuthService
{
    Task<string?> AuthenticateAsync(LoginDto loginDto);
    Task<bool> RegisterAsync(RegisterDto registerDto);
}
