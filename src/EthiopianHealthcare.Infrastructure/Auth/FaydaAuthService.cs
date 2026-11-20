using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace EthiopianHealthcare.Infrastructure.Auth
{
    public interface IFaydaAuthService
    {
        string GenerateAuthorizationUrl(string state, string codeVerifier);
        Task<(string FaydaId, string FullName, string Phone)> ExchangeCodeForUserInfoAsync(string code, string codeVerifier);
    }
    public class FaydaAuthService : IFaydaAuthService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public FaydaAuthService(IConfiguration config)
        {
            _config = config;
            _httpClient = new HttpClient();
        }

        public string GenerateAuthorizationUrl(string state, string codeVerifier)
        {
            var clientId = _config["FaydaSettings:ClientId"];
            var authEndpoint = _config["FaydaSettings:AuthorizationEndpoint"];
            var redirectUri = _config["FaydaSettings:RedirectUri"];

            // PKCE Challenge
            using var sha256 = SHA256.Create();
            var challengeBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(codeVerifier));
            var codeChallenge = Base64UrlEncoder.Encode(challengeBytes);

            return $"{authEndpoint}?client_id={clientId}&response_type=code&redirect_uri={redirectUri}" +
                   $"&scope=openid%20profile&state={state}&nonce={Guid.NewGuid()}" +
                   $"&code_challenge={codeChallenge}&code_challenge_method=S256&acr_values=mosip:idp:acr:generated-code";
        }

        //public async Task<(string FaydaId, string FullName, string Phone)> ExchangeCodeForUserInfoAsync(string code, string codeVerifier)
        //{
        //    var clientId = _config["FaydaSettings:ClientId"];
        //    var tokenEndpoint = _config["FaydaSettings:TokenEndpoint"];
        //    var redirectUri = _config["FaydaSettings:RedirectUri"];
        //    var privateKeyBase64 = _config["FaydaSettings:PrivateKeyBase64"];

        //    // 1. Generate Client Assertion (JWT signed with your private key)
        //    var clientAssertion = GenerateClientAssertion(clientId, tokenEndpoint, privateKeyBase64);

        //    // 2. Exchange code for tokens
        //    var requestData = new Dictionary<string, string>
        //{
        //    { "grant_type", "authorization_code" },
        //    { "code", code },
        //    { "redirect_uri", redirectUri },
        //    { "client_id", clientId },
        //    { "client_assertion_type", "urn:ietf:params:oauth:client-assertion-type:jwt-bearer" },
        //    { "client_assertion", clientAssertion },
        //    { "code_verifier", codeVerifier }
        //};

        //    var response = await _httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(requestData));
        //    response.EnsureSuccessStatusCode();

        //    var tokenResponse = await response.Content.ReadFromJsonAsync<JsonElement>();
        //    var accessToken = tokenResponse.GetProperty("access_token").GetString();

        //    // 3. Fetch User Info
        //    _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        //    var userInfoResponse = await _httpClient.GetAsync(_config["FaydaSettings:UserInfoEndpoint"]);
        //    userInfoResponse.EnsureSuccessStatusCode();

        //    var userInfo = await userInfoResponse.Content.ReadFromJsonAsync<JsonElement>();

        //    // Extract the Fayda data (Note: In production, verify the JWT signature of the userInfo response!)
        //    return (
        //        userInfo.GetProperty("sub").GetString()!, // Fayda ID
        //        userInfo.GetProperty("name").GetString()!,
        //        userInfo.TryGetProperty("phone_number", out var phone) ? phone.GetString()! : ""
        //    );
        //}


        public async Task<(string FaydaId, string FullName, string Phone)> ExchangeCodeForUserInfoAsync(string code, string codeVerifier)
        {
            // ---------------------------------------------------------
            // TEMPORARY MOCK FOR TESTING - REMOVE IN PRODUCTION
            // ---------------------------------------------------------
            await Task.Delay(500); // Simulate network delay

            Console.WriteLine($"--> API: Mock Fayda Exchange for Code: {code}");

            // Return fake Fayda data
            return (
                "FAYDA-12345-TEST",         // Fake Fayda ID
                "Tirunesh Dibaba (Fayda)",  // Fake Full Name
                "0911223344"                // Fake Phone
            );
        }

        private string GenerateClientAssertion(string clientId, string audience, string privateKeyBase64)
        {
            // Decode the private JWK
            var privateKeyJson = Encoding.UTF8.GetString(Convert.FromBase64String(privateKeyBase64));
            var jwk = new JsonWebKey(privateKeyJson);

            var handler = new JsonWebTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = clientId,
                Subject = new System.Security.Claims.ClaimsIdentity(new[] { new System.Security.Claims.Claim("sub", clientId) }),
                Audience = audience,
                Expires = DateTime.UtcNow.AddMinutes(5),
                SigningCredentials = new SigningCredentials(jwk, SecurityAlgorithms.RsaSha256)
            };

            return handler.CreateToken(descriptor);
        }
    }
}
