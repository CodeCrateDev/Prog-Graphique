using System;
using System.Collections.Generic;
using System.Text;


    namespace Gurafikaruyuzaintafesupurojekuto.Model
    {
        public class Activite
        {
            public uint IdActivite { get; set; }
            public string Nom { get; set; } = string.Empty;
            public uint IdCategorie { get; set; }
            public decimal CoutOrganisation { get; set; }
            public decimal PrixVente { get; set; }
        }
    }