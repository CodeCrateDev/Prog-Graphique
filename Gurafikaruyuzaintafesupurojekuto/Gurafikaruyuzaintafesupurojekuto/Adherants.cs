using Org.BouncyCastle.Asn1.Crmf;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gurafikaruyuzaintafesupurojekuto
{
    internal class Adherants
    {
        public int num_adherant { get; set; }

        public string nom { get; set; }
        public string prenom { get; set; }
        public string adresse { get; set; }
        public DateOnly date_naissance { get; set; }
        public int age { get; set; }
    }
}
