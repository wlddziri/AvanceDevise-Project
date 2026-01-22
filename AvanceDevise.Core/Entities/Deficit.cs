using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvanceDevise.Core.Entities
{
    public class Deficit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string EmployeeMatricule { get; set; } = string.Empty;

        [ForeignKey("EmployeeMatricule")]
        public Employee? Employee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }

        public DateTime DateSaisie { get; set; } = DateTime.Now;

        // "Period" could be represented as a date (Start of month) or string "MM/YYYY"
        // Using DateTime for better querying
        public DateTime MoisConcerne { get; set; } 
    }
}
