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
        string FacilityCode);

    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);
    }
}
