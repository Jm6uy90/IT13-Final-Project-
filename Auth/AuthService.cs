using System;
using System.Collections.Generic;

namespace Student_Assessment_System_with_Item_Analysis
{
    /// <summary>
    /// Backend contract for logging in.
    /// The login form only talks to this interface, so the database version
    /// can replace the demo one without touching any UI code.
    /// </summary>
    public interface IAuthService
    {
        /// <param name="role">"Admin", "Teacher" or "Student"</param>
        /// <returns>true if the credentials are valid for that role</returns>
        bool Authenticate(string username, string password, string role);
        UserIdentity AuthenticateUser(string username, string password, string role);
    }

    public sealed class UserIdentity
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
    }

    /// <summary>
    /// TEMPORARY demo accounts so the UI can be tested without a database.
    /// Backend: write a class (e.g. DbAuthService) that implements IAuthService,
    /// then change the one line in AdminLogin.cs that says "new DemoAuthService()".
    /// </summary>
    public class DemoAuthService : IAuthService
    {
        private static readonly Dictionary<string, string[]> Accounts =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                { "Admin",   new[] { "admin",   "admin123"   } },
                { "Teacher", new[] { "teacher", "teacher123" } },
                { "Student", new[] { "student", "student123" } },
            };

        public bool Authenticate(string username, string password, string role)
        {
            return AuthenticateUser(username, password, role) != null;
        }

        public UserIdentity AuthenticateUser(string username, string password, string role)
        {
            string[] account;
            if (!Accounts.TryGetValue(role ?? "", out account)) return null;
            if (!string.Equals(username, account[0], StringComparison.OrdinalIgnoreCase) || password != account[1]) return null;
            return new UserIdentity { UserId = 0, Username = account[0], Role = role };
        }
    }
}
