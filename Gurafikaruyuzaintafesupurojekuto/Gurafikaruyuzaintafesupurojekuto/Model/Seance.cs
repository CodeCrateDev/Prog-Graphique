using System;
using System.Collections.Generic;
using System.Text;

namespace Gurafikaruyuzaintafesupurojekuto.Model
{
    public class Seance
    {
        public uint IdSeance { get; set; }
        public uint IdActivite { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public uint PlacesMax { get; set; }
        public uint PlacesOccupees { get; set; }

        public long PlacesDisponibles { get; set; }
    }
}
