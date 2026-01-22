using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AvanceDevise.Core.Entities
{
    public enum EmployeeType
    {
        PNC, // Personnel Navigant Commercial (Cabin Crew)
        PNT  // Personnel Navigant Technique (Pilots)
    }

    public class Employee
    {
        [Key]
        public string Matricule { get; set; } = string.Empty;

        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        public EmployeeType Fonction { get; set; } // PNC or PNT

        public string Base { get; set; } = "TUN"; // TUN, DJE, MIR

        // Navigation properties if needed, e.g., List<Deficit>
        public ICollection<Deficit> Deficits { get; set; } = new List<Deficit>();
        public ICollection<ResCalcul> Calculs { get; set; } = new List<ResCalcul>();
    }
}
