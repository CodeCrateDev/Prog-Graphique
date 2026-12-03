using Authentification.Comptes;
using Authentification.Dialogs;

namespace Authentification
{
    public class AuthService
    {
        private static AuthService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new AuthService();

                return _instance;
            }
        }

        private static AuthService _instance;

        private IEntite _entite;

        public static bool IsLoggedIn
        {
            get
            {
                return Instance._entite != null;
            }
        }
        public static bool IsAdmin
        {
            get
            {
                return Instance._entite.IsAdmin;
            }
        }

        public static Adherant Adherant
        {
            get
            {
                if (Instance._entite.IsAdmin)
                    return null;

                return Instance._entite as Adherant;
            }
        }
        public static Admin Admin
        {
            get
            {
                if (!Instance._entite.IsAdmin)
                    return null;

                return Instance._entite as Admin;
            }
        }

        public static async Task<LoginResult> Login()
        {
            await new AdherantLoginDialog().ShowAsync();

            return LoginResult.Failed;
        }

        internal static async Task AttemptAdherantLogin(string numAdherant)
        {

        }

        internal static async Task AttemptAdminLogin()
        {

        }

        public static async Task<bool> CreateAdherant()
        {
            return false;
        }

        public static async Task<bool> CreateAdmin()
        {
            return false;
        }
    }
}
