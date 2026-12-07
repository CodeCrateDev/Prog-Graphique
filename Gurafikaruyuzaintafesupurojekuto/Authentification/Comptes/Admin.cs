namespace Authentification.Comptes
{
    public class Admin : IEntite
    {
        public bool IsAdmin => true;

        public string NomUtilisateur
        {
            get;
            set
            {
                if (value.Length <= 0)
                    throw new ArgumentException("Le nom d'utilisateur est obligatoire.");

                if (value.Length > 32)
                    throw new ArgumentException("Le nom d'utilisateur ne peut pas être plus long que 32 charactères.");

                field = value;
            }
        }

        public string MotDePasse
        {
            get;
            set
            {
                if (value.Length <= 0)
                    throw new ArgumentException("Le mot de passe est obligatoire.");

                if (value.Length > 64)
                    throw new ArgumentException("Le mot de passe ne peut pas être plus long que 64 charactères.");

                field = value;
            }
        }

        internal Admin(string nomUtilisateur, string motDePasse)
        {
            NomUtilisateur = nomUtilisateur;
            MotDePasse = motDePasse;
        }

        public string PasswordHash()
        {
            return BC.HashPassword(MotDePasse);
        }
    }
}
