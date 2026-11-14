using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text;

using Microsoft.EntityFrameworkCore;

using Indy3ShopInvoicing.Models;
using Indy3ShopInvoicing.Services;

// TODO: In the future, across all services, we would want to store session tokens that the app user sends with their
//       requests. This way we can determine if that user has the correct permissions to use certain methods.
//       Currently, the app user just passes in a user id which they can very easily forge.

// TODO: We should create our own exceptions that we can throw and catch

public class UserSession
{
    public int Id { get; }
    public string Name { get; }
    public bool IsAdmin { get; }

    public UserSession(AppUser appUser)
    {
        Id = appUser.UserId;
        Name = appUser.Username;
        // TODO: This should be configurable, we don't know exactly what the Admin role may be in the database
        IsAdmin = appUser.Role.RoleName.Equals("Admin");
    }
}

public static class AccountService
{
    public static UserSession SignIn(string username, string password)
    {
        var db = DatabaseService.CreateContext();
        var user = db.AppUsers.Include(e => e.Role).SingleOrDefault(e => e.Username == username);

        if (user == null)
            throw new AuthenticationException("User doesn't exist");

        if (user.IsActive != true)
            throw new AuthenticationException("User is no longer active");

        if (!verifyPassword(password, user.PasswordHash))
            throw new AuthenticationException("Incorrect Password");

        user.LastLoginAt = DateTime.Now;
        db.SaveChanges();

        return new UserSession(user);
    }

    public static int CreateAccount(string accessCode, string username, string password)
    {
        var db = DatabaseService.CreateContext();

        var now = DateTime.Now;
        var sha256 = SHA256.Create();
        var accessCodeHash = Convert.ToHexStringLower(sha256.ComputeHash(Encoding.UTF8.GetBytes(accessCode)));

        var registrationAccessCode = db.RegistrationAccessCodes.FirstOrDefault(v =>
            v.AccessCodeHash == accessCodeHash
            && v.IsUsed == false
            && v.ExpiresAt > now
        );

        // TODO: Make custom exceptions
        if (registrationAccessCode == null)
            throw new AuthenticationException("Invalid Access Code");

        // TODO: Make custom exceptions
        var checkDuplicate = db.AppUsers.Any(e => e.Username == username);
        if (checkDuplicate)
            throw new AuthenticationException("User with this username already exists");

        var newUser = new AppUser
        {
            Username = username,
            PasswordHash = hashPassword(password),
            // TODO: We likely want this to be configurable. We don't know what the Default role will be in the database
            // TODO: We likely also want another method to promote a user to admin or demote them employee
            //       For this we likely want multiple levels of admins, all of these access control stuff should likely
            //       be placed in some configuration file and we then we read the permission configuration from there so
            //       the application can fit the needs of each auto shop
            RoleId = 2, // Employee
            IsActive = true
        };

        db.AppUsers.Add(newUser);
        registrationAccessCode.IsUsed = true;
        registrationAccessCode.UsedAt = now;
        db.SaveChanges();

        return newUser.UserId;
    }

    public static void ChangeUsername(UserSession session, string currentPassword, string username)
    {
        var db = DatabaseService.CreateContext();

        var user = db.AppUsers.SingleOrDefault(e => e.UserId == session.Id);
        if (user == null)
            throw new ArgumentException("App User doesn't exist");

        var checkUsernameExists = db.AppUsers.Any(e => e.Username == username);
        if (checkUsernameExists)
            throw new ArgumentException("Username is already taken");

        if (!verifyPassword(currentPassword, user.PasswordHash))
            throw new AuthenticationException("Incorrect password");

        user.Username = username;
        db.SaveChanges();
    }

    public static void ChangePassword(UserSession session, string currentPassword, string newPassword)
    {
        var db = DatabaseService.CreateContext();

        var user = db.AppUsers.SingleOrDefault(e => e.UserId == session.Id);
        if (user == null)
            throw new ArgumentException("App User doesn't exist");

        if (!verifyPassword(currentPassword, user.PasswordHash))
            throw new AuthenticationException("Incorrect password");

        user.PasswordHash = hashPassword(newPassword);
        db.SaveChanges();
    }

    // TODO: Take in the UserSession to ensure only admins can update users
    public static void UpdateUser(int userId, string username, string password)
    {
        var db = DatabaseService.CreateContext();

        var checkExistingUsername = db.AppUsers.Any(e => e.Username == username);
        if (checkExistingUsername)
            throw new ArgumentException("Username is taken");

        var user = db.AppUsers.SingleOrDefault(e => e.UserId == userId);
        if (user == null)
            throw new ArgumentException("App User doesn't exist");

        user.Username = username;
        user.PasswordHash = hashPassword(password);

        db.SaveChanges();
    }

    // TODO: This should take in the UserSession so we can determine the user calling us is an admin
    public static void SetUserActiveStatus(int userId, bool active)
    {
        var db = DatabaseService.CreateContext();

        var user = db.AppUsers.SingleOrDefault(e => e.UserId == userId);
        if (user == null)
            throw new ArgumentException("App User doesn't exist");

        // TODO: We need to be able to make sense roles, we don't know how the application will be deployed, a different
        //       role could have Id of 1 or the role name for the admin role may be different.
        if (user.RoleId == 1)
            throw new ArgumentException("Can't change active status of admins");

        user.IsActive = active;
        db.SaveChanges();
    }

    // TODO: Take in the UserSession to ensure only an admin is generating the invoice
    // TODO: Instead of generating and dealing with access codes, we may want to allow only admin accounts to create new
    //       users and then on first login, prompt the user to create their password.
    // TODO: We likely want to make access code length as well as expiration date configurable
    public static string GenerateRegistrationAccessCode(UserSession user)
    {
        // Ensure that the user is an admin
        if (!user.IsAdmin)
            throw new AuthenticationException("Only an admin can create Registration Access Codes");

        // Letters that could be confused with numbers are removed
        char[] allowedCharacters = "ABCDEFGHJQLMNPQRSTUVWXYZabcdefghijqmnopqrstuvwxyz".ToCharArray();
        const int AccessCodeLength = 10;

        var chars = new char[AccessCodeLength];
        for (int i = 0; i < AccessCodeLength; i++)
            chars[i] = allowedCharacters[RandomNumberGenerator.GetInt32(allowedCharacters.Length)];
        var accessCodeString = new string(chars);

        // FIXME: This isn't really cryptographically secure since no salting is happening with this hash so it is
        //        vulnerable to rainbow tables. Additionally, if we somehow generate the same access code hash, we don't
        //        generate a new one to avoid that collision.
        var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(accessCodeString));

        var now = DateTime.Now;

        var db = DatabaseService.CreateContext();
        var accessCode = new RegistrationAccessCode
        {
            AccessCodeHash = Convert.ToHexStringLower(hash),
            IsUsed = false,
            ExpiresAt = now.AddDays(7),
            CreatedByUserId = user.Id,
            // CreatedAt = now, // This should be automatically applied by the database
        };

        db.RegistrationAccessCodes.Add(accessCode);
        db.SaveChanges();

        return accessCodeString;
    }

    public static List<AppUser> GetAllAppUsers()
    {
        var db = DatabaseService.CreateContext();
        return db.AppUsers
            .Include(e => e.Role)
            .OrderBy(e => e.Username)
            .ToList();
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
