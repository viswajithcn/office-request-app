using OfficeRequest.API.DTOs;

namespace OfficeRequest.API.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
        Task<UserDto?> RegisterAsync(RegisterRequestDto request);
        Task<UserDto?> GetCurrentUserAsync(int userId);
    }
}
