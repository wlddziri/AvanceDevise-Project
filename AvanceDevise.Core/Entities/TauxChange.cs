using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvanceDevise.Core.Entities
{
    public class TauxChange
    {
        [Key]
        public int Id { get; set; }

        public int Mois { get; set; }
        public int Annee { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Valeur { get; set; } // 1 EUR = X TND

        public DateTime DateSaisie { get; set; } = DateTime.Now;
    }
}
