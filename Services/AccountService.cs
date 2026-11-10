using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text;
using Indy3ShopInvoicing.Models;
using Indy3ShopInvoicing.Services;

// TODO: In the future, across all services, we would want to store session tokens that the app user sends with their
//       requests. This way we can determine if that user has the correct permissions to use certain methods.
//       Currently, the app user just passes in a user id which they can very easily forge.

public static class AccountService
{
    public static AppUser SignIn(string username, string password)
    {
        var db = DatabaseService.CreateContext();

        var user = db.AppUsers.Single(v => v.Username == username && v.IsActive == true);

        if (!verifyPassword(password, user.PasswordHash))
            throw new AuthenticationException("Incorrect Password");

        return user;
    }

    public static string GenerateRegistrationAccessCode(int appUserId)
    {
        var db = DatabaseService.CreateContext();

        // Ensure that the user is an admin
        var user = db.AppUsers.Single(v => v.UserId == appUserId && v.IsActive == true);
        if (!user.Role.RoleName.Equals("admin"))
            throw new AuthenticationException("Only an admin can create Registration Access Codes");

        // Letters that could be confused with numbers are removed
        char[] allowedCharacters = "ABCDEFGHJQLMNPQRSTUVWXYZabcdefghijqmnopqrstuvwxyz".ToCharArray();
        const int AccessCodeLength = 8;

        var chars = new char[AccessCodeLength];
        for (int i = 0; i < AccessCodeLength; i++)
            chars[i] = allowedCharacters[RandomNumberGenerator.GetInt32(allowedCharacters.Length)];
        var accessCodeString = new string(chars);

        // FIXME: This isn't really cryptographically secure since no salting is happening with this hash; additionally,
        //        if we somehow generate the same access code hash, we don't generate a new one to avoid that collision.
        var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(accessCodeString));

        var now = DateTime.Now;
        var accessCode = new RegistrationAccessCode
        {
            AccessCodeHash = Convert.ToHexStringLower(hash),
            IsUsed = false,
            ExpiresAt = now.AddDays(7),
            CreatedByUserId = user.UserId,
            CreatedAt = now,
            CreatedByUser = user
        };

        db.RegistrationAccessCodes.Add(accessCode);

        db.SaveChanges();
        return accessCodeString;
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
