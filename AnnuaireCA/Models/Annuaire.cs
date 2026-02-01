using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnnuaireCA.Models
{
    public class Annuaire
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(5)]
        public string Eds { get; set; }

        [MaxLength(100)]
        public string NomEds { get; set; }

        [MaxLength(7)]
        public string Identifiant { get; set; }

        [MaxLength(50)]
        public string Prenom { get; set; }

        [MaxLength(50)]
        public string Nom { get; set; }

        [MaxLength(120)]
        public string Email { get; set; }

        [MaxLength(10)]
        public string TelFixe { get; set; }

        [MaxLength(10)]
        public string TelPortable { get; set; }

        [MaxLength(100)]
        public string Manager { get; set; }

        [MaxLength(4)]
        public string Actif { get; set; }

        [Ignore]
        public string EdsNomEds => $"{Eds},{NomEds}";

        [Ignore]
        public string NomEdsEds => $"{NomEds} ({Eds})";

        [Ignore]
        //public string CallTelFixe => $"📞 {TelFixe}";
        public string CallTelFixe => $"☏ {TelFixe}";

        [Ignore]
        //public string CallTelPortable => $"📲 {TelPortable}";
        public string CallTelPortable => $"☏ {TelPortable}";

    }

}
