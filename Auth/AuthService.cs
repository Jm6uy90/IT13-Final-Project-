using System;
using System.Collections.Generic;

namespace Student_Assessment_System_with_Item_Analysis
{
  
    public interface IAuthService
    {
        /// <param name="role">"Admin", "Teacher" or "Student"</param>
        /// <returns>true if the credentials are valid for that role</returns>
        bool Authenticate(string username, string password, string role);
    }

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
            string[] account;
            if (!Accounts.TryGetValue(role ?? "", out account)) return false;
            return string.Equals(username, account[0], StringComparison.OrdinalIgnoreCase)
                   && password == account[1];
        }
    }
}
