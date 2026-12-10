#nullable enable

using Authentification.Comptes;
using Authentification.Dialogs;
using Microsoft.UI.Xaml.Controls;
using MySql.Data.MySqlClient;
using SharedUtils;
using System.Data;
using System.Data.Common;
using System.Text;

namespace Authentification
{
    public class AuthService
    {
        private static IEntite? _entite;

        public static bool IsLoggedIn => _entite != null;
        public static bool IsAdmin => _entite?.IsAdmin == true;
        public static Adherant? Adherant => _entite as Adherant;
        public static Admin? Admin => _entite as Admin;

        public static async Task<LoginResult> Login()
        {
            var dialog = new AdherantLoginDialog();
            if (await dialog.ShowAsync() != ContentDialogResult.Primary || dialog.AuthenticatedAccount is not IEntite account)
                return default;

            _entite = account;
            return new LoginResult
            {
                As = account.IsAdmin ? LoginResult.ConnectedAs.Admin : LoginResult.ConnectedAs.Adherant
            };
        }

        internal static async Task<Adherant?> AttemptAdherantLogin(string numAdherant)
        {
            using var con = new MySqlConnection(DBConnection.DB_INFO);
            using var commande = new MySqlCommand(
                "SELECT nom, prenom, adresse, date_naissance, age FROM adherants WHERE num_adherant = @numAdherant",
                con);
            commande.Parameters.AddWithValue("@numAdherant", numAdherant);

            await con.OpenAsync();
            using DbDataReader lecteur = await commande.ExecuteReaderAsync();
            if (!await lecteur.ReadAsync())
                return null;

            return new Adherant(
                numAdherant,
                lecteur.GetString("nom"),
                lecteur.GetString("prenom"),
                lecteur.GetString("adresse"),
                DateOnly.FromDateTime(lecteur.GetDateTime("date_naissance")),
                (uint)lecteur.GetInt32("age"));
        }

        internal static async Task<Admin?> AttemptAdminLogin(string nomUtilisateur, string motDePasse)
        {
            // BCrypt only uses the first 72 bytes of a password.
            if (motDePasse.Length == 0 || motDePasse.Length > 64 || motDePasse.Contains('\0') ||
                Encoding.UTF8.GetByteCount(motDePasse) > 72)
                return null;

            using var con = new MySqlConnection(DBConnection.DB_INFO);
            using var commande = new MySqlCommand(
                "SELECT nom_utilisateur, mot_de_passe FROM administrateurs WHERE nom_utilisateur = @nomUtilisateur",
                con);
            commande.Parameters.AddWithValue("@nomUtilisateur", nomUtilisateur);

            await con.OpenAsync();
            using DbDataReader lecteur = await commande.ExecuteReaderAsync();
            if (!await lecteur.ReadAsync() || lecteur["mot_de_passe"] is not string hash)
                return null;

            return BC.Verify(motDePasse, hash) ? new Admin(lecteur.GetString("nom_utilisateur")) : null;
        }

        public static Task<bool> CreateAdherant() => Task.FromResult(false);

        public static Task<bool> CreateAdmin() => Task.FromResult(false);
    }
}
