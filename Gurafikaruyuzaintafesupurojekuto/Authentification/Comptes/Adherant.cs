using System.Text.RegularExpressions;

namespace Authentification.Comptes
{
    public class Adherant : IEntite
    {
        private const string NUMERO_REGEX = "^[A-Z]{2}-[0-9]{4}-[0-9]{3}$";

        public bool IsAdmin => false;

        public string Numero
        {
            get;
            set
            {
                if (!Regex.IsMatch(value, NUMERO_REGEX))
                    throw new ArgumentException("Le numéro de l'hadérant doit être de format AA-0000-000.");

                field = value;
            }
        }

        public string Nom
        {
            get;
            set
            {
                if (value.Length <= 0)
                    throw new ArgumentException("Le nom est obligatoire.");

                if (value.Length > 255)
                    throw new ArgumentException("Le nom ne peut pas être plus long que 255 charactères.");

                field = value;
            }
        }

        public string Prenom
        {
            get;
            set
            {
                if (value.Length <= 0)
                    throw new ArgumentException("Le prenom est obligatoire.");


                if (value.Length > 255)
                    throw new ArgumentException("Le prenom ne peut pas être plus long que 255 charactères.");

                field = value;
            }
        }

        public string Adresse
        {
            get;
            set
            {
                if (value.Length <= 0)
                    throw new ArgumentException("L'adresse est obligatoire.");


                if (value.Length > 255)
                    throw new ArgumentException("L'adresse ne peut pas être plus long que 255 charactères.");

                field = value;
            }
        }

        public DateOnly DateNaissance 
        { 
            get => dateNaissance; 
            set
            {
                Age = CalculateAge(value);

                dateNaissance = value;
            }
        }

        private DateOnly dateNaissance;

        public uint Age 
        { 
            get; 
            private set
            {
                if (value < 18)
                    throw new ArgumentException("L'adhérant doit avoir un minimum de 18 ans.");

                field = value;
            }
        }

        internal Adherant(string numero, string nom, string prenom, string adresse, DateOnly dateNaissance, uint age)
        {
            Numero = numero;
            Nom = nom;
            Prenom = prenom;
            Adresse = adresse;
            Age = age;

            this.dateNaissance = dateNaissance;
        }

        private uint CalculateAge(DateOnly birthDate)
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            int age = today.Year - birthDate.Year;

            if (birthDate > today.AddYears(-age))
                age--;

            return (uint)age;
        }
    }
}
