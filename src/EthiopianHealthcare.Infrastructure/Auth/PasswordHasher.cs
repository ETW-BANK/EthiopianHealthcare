
namespace EthiopianHealthcare.Infrastructure.Auth
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            // Handle the old "PLACEHOLDER_HASH" for existing test users
            if (hashedPassword == "PLACEHOLDER_HASH")
                return password == "password123";

            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
