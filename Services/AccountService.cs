using System.Security.Cryptography;

using Indy3ShopInvoicing.Models;
using Indy3ShopInvoicing.Services;

public static class AccountService
{
    public static AppUser? SignIn(string username, string password)
    {
        var db = DatabaseService.CreateContext();

        var user = db.AppUsers.Single(v => v.Username == username && v.IsActive == true);

        if (!verifyPassword(password, user.PasswordHash))
            return null;

        return user;
    }

    private static string hashPassword(string password)
    {
        int iterations = 600000;
        int keySize = 32;
        var salt = RandomNumberGenerator.GetBytes(16);

        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            keySize
        );

        return $"{iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    private static bool verifyPassword(string password, string hashString)
    {
        string[] sections = hashString.Split(":");
        if (sections.Length != 3) return false;

        int iterations = int.Parse(sections[0]);
        byte[] salt = Convert.FromBase64String(sections[1]);
        byte[] storedHash = Convert.FromBase64String(sections[2]);

        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            storedHash.Length
        );

        return CryptographicOperations.FixedTimeEquals(hash, storedHash);
    }
}
