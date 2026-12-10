#nullable enable
using System.Collections.Generic;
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

        public static event Action? SessionEnded;

        public static void Logout()
        {
            _entite = null;
            SessionEnded?.Invoke();
        }

        public static async Task<LoginResult> Login()
        {
            var dialog = new AdherantLoginDialog();
            if (await dialog.ShowAsync() != ContentDialogResult.Primary)
                return default;

            IEntite? account = dialog.AuthenticatedAccount;
            if (account == null)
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
        public static async Task<List<Adherant>> GetAdherants()
        {
            var adherants = new List<Adherant>();

            using var con = new MySqlConnection(DBConnection.DB_INFO);
            using var commande = new MySqlCommand(
                """
        SELECT num_adherant, nom, prenom, adresse, date_naissance, age
        FROM adherants
        ORDER BY nom, prenom
        """,
                con);

            await con.OpenAsync();

            using DbDataReader lecteur = await commande.ExecuteReaderAsync();

            while (await lecteur.ReadAsync())
            {
                adherants.Add(new Adherant(
                    lecteur.GetString("num_adherant"),
                    lecteur.GetString("nom"),
                    lecteur.GetString("prenom"),
                    lecteur.GetString("adresse"),
                    DateOnly.FromDateTime(lecteur.GetDateTime("date_naissance")),
                    (uint)lecteur.GetInt32("age")));
            }

            return adherants;
        }
        internal static async Task<Admin?> AttemptAdminLogin(string nomUtilisateur, string motDePasse)
        {
            if (!MotDePasseValide(motDePasse))
                return null;

            using var con = new MySqlConnection(DBConnection.DB_INFO);
            using var commande = new MySqlCommand(
                "SELECT nom_utilisateur, mot_de_passe FROM administrateurs WHERE nom_utilisateur = @nomUtilisateur",
                con);
            commande.Parameters.AddWithValue("@nomUtilisateur", nomUtilisateur);

            await con.OpenAsync();
            using DbDataReader lecteur = await commande.ExecuteReaderAsync();
            if (!await lecteur.ReadAsync())
                return null;

            string? hash = lecteur["mot_de_passe"] as string;
            if (hash == null)
                return null;

            return BC.Verify(motDePasse, hash) ? new Admin(lecteur.GetString("nom_utilisateur")) : null;
        }

        public static async Task<bool> CreateAdherant(string nom, string prenom, string adresse, DateOnly dateNaissance)
        {
            if (!IsAdmin)
                throw new UnauthorizedAccessException("Connectez-vous comme administrateur pour ajouter un adhérent.");

            nom = nom.Trim();
            prenom = prenom.Trim();
            adresse = adresse.Trim();
            ValiderAdherant(nom, prenom, adresse, dateNaissance);

            using var con = new MySqlConnection(DBConnection.DB_INFO);
            using var commande = new MySqlCommand(
                "INSERT INTO adherants (nom, prenom, adresse, date_naissance) VALUES (@nom, @prenom, @adresse, @dateNaissance)",
                con);
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.Add("@dateNaissance", MySqlDbType.Date).Value = dateNaissance.ToDateTime(TimeOnly.MinValue);

            await con.OpenAsync();
            return await commande.ExecuteNonQueryAsync() == 1;
        }

        public static async Task<bool> UpdateAdherant(
            string numero, string nom, string prenom, string adresse, DateOnly dateNaissance)
        {
            var session = _entite ?? throw new UnauthorizedAccessException(
                "Connectez-vous pour modifier un adhérent.");

            nom = nom.Trim();
            prenom = prenom.Trim();
            adresse = adresse.Trim();
            ValiderAdherant(nom, prenom, adresse, dateNaissance);

            var connectionString = new MySqlConnectionStringBuilder(DBConnection.DB_INFO)
            {
                UseAffectedRows = false
            };
            using var con = new MySqlConnection(connectionString.ConnectionString);
            using var commande = new MySqlCommand(
                """
                UPDATE adherants
                SET nom = @nom, prenom = @prenom, adresse = @adresse, date_naissance = @dateNaissance
                WHERE num_adherant = @numero
                """,
                con);
            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.Add("@dateNaissance", MySqlDbType.Date).Value = dateNaissance.ToDateTime(TimeOnly.MinValue);

            await con.OpenAsync();
            if (_entite != session || await commande.ExecuteNonQueryAsync() != 1)
                return false;

            if (_entite == session && session is Adherant adherant && adherant.Numero == numero)
            {
                adherant.Nom = nom;
                adherant.Prenom = prenom;
                adherant.Adresse = adresse;
                adherant.DateNaissance = dateNaissance;
            }

            return true;
        }

        public static async Task<bool> DeleteAdherant(string numero)
        {
            var session = _entite ?? throw new UnauthorizedAccessException(
                "Connectez-vous pour supprimer un adhérent.");

            using var con = new MySqlConnection(DBConnection.DB_INFO);
            await con.OpenAsync();

            await using var transaction = await con.BeginTransactionAsync();
            if (_entite != session)
                return false;

            using var supprimerParticipations = new MySqlCommand(
                "DELETE FROM participations WHERE num_adherant = @numero", con, transaction);
            supprimerParticipations.Parameters.AddWithValue("@numero", numero);
            await supprimerParticipations.ExecuteNonQueryAsync();

            using var supprimerAdherant = new MySqlCommand(
                "DELETE FROM adherants WHERE num_adherant = @numero", con, transaction);
            supprimerAdherant.Parameters.AddWithValue("@numero", numero);
            if (await supprimerAdherant.ExecuteNonQueryAsync() != 1 || _entite != session)
                return false;

            await transaction.CommitAsync();

            if (Adherant?.Numero == numero)
                Logout();

            return true;
        }

        private static void ValiderAdherant(string nom, string prenom, string adresse, DateOnly dateNaissance)
        {
            if (nom.Length == 0 || nom.Length > 255)
                throw new ArgumentException("Le nom doit contenir de 1 à 255 caractères.");
            if (prenom.Length == 0 || prenom.Length > 255)
                throw new ArgumentException("Le prénom doit contenir de 1 à 255 caractères.");
            if (adresse.Length == 0 || adresse.Length > 255)
                throw new ArgumentException("L’adresse doit contenir de 1 à 255 caractères.");
            if (dateNaissance > DateOnly.FromDateTime(DateTime.Today.AddYears(-18)))
                throw new ArgumentException("L’adhérent doit avoir au moins 18 ans.");
        }

        public static async Task<bool> CreateAdmin(string nomUtilisateur, string motDePasse)
        {
            if (!IsAdmin)
                throw new UnauthorizedAccessException("Connectez-vous comme administrateur pour créer un compte administrateur.");

            nomUtilisateur = nomUtilisateur.Trim();
            if (nomUtilisateur.Length == 0 || nomUtilisateur.Length > 32)
                throw new ArgumentException("Le nom d’utilisateur doit contenir de 1 à 32 caractères.");
            if (!MotDePasseValide(motDePasse))
                throw new ArgumentException("Le mot de passe doit contenir de 1 à 64 caractères, avec un maximum de 72 octets UTF-8 et sans caractère nul.");

            string hash = await Task.Run(() => BC.HashPassword(motDePasse));
            using var con = new MySqlConnection(DBConnection.DB_INFO);
            using var commande = new MySqlCommand(
                "INSERT INTO administrateurs (nom_utilisateur, mot_de_passe) VALUES (@nomUtilisateur, @hash)",
                con);
            commande.Parameters.AddWithValue("@nomUtilisateur", nomUtilisateur);
            commande.Parameters.AddWithValue("@hash", hash);

            await con.OpenAsync();
            return await commande.ExecuteNonQueryAsync() == 1;
        }

        // BCrypt only uses the first 72 bytes of a password.
        private static bool MotDePasseValide(string motDePasse) =>
            motDePasse.Length > 0 && motDePasse.Length <= 64 && !motDePasse.Contains('\0') &&
            Encoding.UTF8.GetByteCount(motDePasse) <= 72;
    }
}
