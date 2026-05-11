using ExpenseTracker.Core.Application.DTOs.User;

namespace ExpenseTracker.Core.Application.Interfaces
{
    public interface IAccountServiceForWebApp
    {
        Task<LoginResponseDto> AuthenticateAsync(LoginDto loginDto);
        Task<DeleteResponseDto> DeleteAsync(string id);
        Task<List<UserDto>> GetAllUserAsync();
        Task<UserDto?> GetUserByEmailAsync(string email);
        Task<RegisterResponseDto> RegisterAsync(RegisterDto registerDto);
        Task SignOutAsync();
    }
}