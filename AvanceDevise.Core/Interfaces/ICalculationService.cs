using System.Threading.Tasks;
using AvanceDevise.Core.Entities;

namespace AvanceDevise.Core.Interfaces
{
    public interface ICalculationService
    {
        // returns the calculated result
        Task<ResCalcul> CalculateAdvanceAsync(string employeeMatricule, int mois, int annee, decimal inputAmountInfoIfAny);
    }
}
