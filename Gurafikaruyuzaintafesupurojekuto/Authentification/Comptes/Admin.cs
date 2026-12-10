namespace Authentification.Comptes
{
    public class Admin : IEntite
    {
        public bool IsAdmin => true;

        public string NomUtilisateur { get; }

        internal Admin(string nomUtilisateur)
        {
            NomUtilisateur = nomUtilisateur;
        }
    }
}
