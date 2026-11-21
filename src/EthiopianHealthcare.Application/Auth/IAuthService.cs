using System;
using System.Collections.Generic;
using System.Text;

namespace EthiopianHealthcare.Application.Auth
{
    public record LoginRequest(string Email, string Password);

    public record LoginResponse(
        string Token,
        string FullName,
        string Role,
        string FacilityCode, 
        bool MustChangePassword,
        string? FacilityName);

    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);
        Task<bool> ChangePasswordAsync(string userId, string currentPassword, string newPassword, CancellationToken ct = default);
        Task<string> GenerateTemporaryPasswordAsync(string staffId, CancellationToken ct = default);
    }
}
