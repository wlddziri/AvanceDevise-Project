using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvanceDevise.Core.Entities
{
    public class ResCalcul
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EmployeeMatricule { get; set; } = string.Empty;

        [ForeignKey("EmployeeMatricule")]
        public Employee? Employee { get; set; }

        public int Mois { get; set; }
        public int Annee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantDevise { get; set; } // EUR

        [Column(TypeName = "decimal(18,4)")]
        public decimal TauxChangeApplique { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DeficitDeduit { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal MontantFinalTND { get; set; }

        public DateTime DateCalcul { get; set; } = DateTime.Now;
    }
}
