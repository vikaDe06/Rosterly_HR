using Rosterly_HR.Models;

namespace Rosterly_HR
{
    
    public static class Session
    {
        public static User CurrentUser;

        public static bool IsAdmin()
        {
            return CurrentUser != null && CurrentUser.Role == "HRAdmin";
        }
    }
}