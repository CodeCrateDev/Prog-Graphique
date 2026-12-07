using Authentification.Comptes;
using Authentification.Dialogs;
using SharedUtils;
using MySql.Data.MySqlClient;
using System.Data;
using System.Data.Common;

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
            try
            {
                using MySqlConnection con = new MySqlConnection(DBConnection.DB_INFO);
                using MySqlCommand commande = new MySqlCommand(
                    "SELECT * FROM adherants WHERE num_adherant = @numAdherant",
                    con
                );

                commande.Parameters.AddWithValue("@numAdherant", numAdherant);

                await con.OpenAsync();
                
                using DbDataReader r = await commande.ExecuteReaderAsync();

                //if (!r.HasRows)


                while (await r.ReadAsync())
                {
                    string nom      = r.GetString("nom");
                    string prenom   = r.GetString("prenom");
                    string adresse  = r.GetString("adresse");

                    DateOnly dateNaissance = DateOnly.FromDateTime(r.GetDateTime("date_naissance"));

                    uint age = (uint)r.GetInt32("age");

                    Instance._entite = new Adherant(
                        numAdherant,
                        nom,
                        prenom,
                        adresse,
                        dateNaissance,
                        age
                    );
                }
            }
            catch (MySqlException ex)
            {
                //message d'erreur eventuel
            }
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
