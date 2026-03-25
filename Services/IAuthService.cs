using FlexiConnectApi.DTOs;
using FlexiConnectApi.Models;

namespace FlexiConnectApi.Services
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);
        Task<string> LoginAsync(LoginDto dto);
        Task<User?> ValidateUserAsync(string username, string password);
        Task<string> GenerateTokenForUserAsync(string username);
    }
}