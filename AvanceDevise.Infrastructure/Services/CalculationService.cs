using System;
using System.Linq;
using System.Threading.Tasks;
using AvanceDevise.Core.Entities;
using AvanceDevise.Core.Interfaces;

namespace AvanceDevise.Infrastructure.Services
{
    public class CalculationService : ICalculationService
    {
        private readonly IRepository<Employee> _employeeRepo;
        private readonly IRepository<Deficit> _deficitRepo;
        private readonly IRepository<TauxChange> _rateRepo;
        private readonly IRepository<ResCalcul> _resCalculRepo;

        public CalculationService(
            IRepository<Employee> employeeRepo,
            IRepository<Deficit> deficitRepo,
            IRepository<TauxChange> rateRepo,
            IRepository<ResCalcul> resCalculRepo)
        {
            _employeeRepo = employeeRepo;
            _deficitRepo = deficitRepo;
            _rateRepo = rateRepo;
            _resCalculRepo = resCalculRepo;
        }

        public async Task<ResCalcul> CalculateAdvanceAsync(string employeeMatricule, int mois, int annee, decimal inputAmountInfoIfAny)
        {
            // 1. Get Employee
            var employee = await _employeeRepo.GetByIdAsync(employeeMatricule);
            if (employee == null) throw new Exception("Employee not found");

            // 2. Get Exchange Rate
            // Assuming one rate per month/year
            var rates = await _rateRepo.FindAsync(r => r.Mois == mois && r.Annee == annee);
            var rateEntity = rates.FirstOrDefault();
            if (rateEntity == null) throw new Exception($"Exchange rate not found for {mois}/{annee}");
            decimal rate = rateEntity.Valeur;

            // 3. Determine Base Amount (EUR)
            decimal baseAmountEUR = 0;
            if (employee.Fonction == EmployeeType.PNT)
            {
                // "For pilots: only 250 EUR"
                baseAmountEUR = 250;
            }
            else // PNC
            {
                // Use input amount (from file or default)
                baseAmountEUR = inputAmountInfoIfAny > 0 ? inputAmountInfoIfAny : 155; // Default fallback if 0
            }

            // 4. Handle Deficit (PNC only, multiple of 5)
            decimal deficitDeducted = 0;
            if (employee.Fonction == EmployeeType.PNC)
            {
                // Find deficits for this period? Or just outstanding deficits?
                // Logic: "Manage the cash shortfall amount ... deducted from the foreign currency amount"
                // Assuming we look for a deficit recorded for this month or previous?
                // Using "MoisConcerne" logic.
                // NOTE: User said "List ... sent ... 20 days after end of month".
                // So for the current advance calculation, maybe we deduct LAST month's deficit?
                // Or this month's? I'll assume we look for a deficit entry matching the calculation period for now,
                // or simpler: ANY Unpaid deficit. But let's stick to the specific "Mois" passed in.
                
                // Fetch deficits for this employee
                // In a real app, we might sum all unpaid, but let's look for one matching the month/year or just 'latest'.
                // I will assume the deficit to deduct is linked to the same period or passed in context.
                // Let's query by EmployeeId and assume the "Deficit" has the same Month/Year.
                var deficits = await _deficitRepo.FindAsync(d => d.EmployeeMatricule == employeeMatricule && 
                                                                 d.MoisConcerne.Month == mois && // Simplification
                                                                 d.MoisConcerne.Year == annee);
                
                var deficitList = deficits.ToList();
                if (deficitList.Any())
                {
                    decimal totalDeficit = deficitList.Sum(d => d.Montant);
                    // "If a flight attendant has a cash shortfall that is a multiple of 5"
                    if (totalDeficit % 5 == 0)
                    {
                        deficitDeducted = totalDeficit;
                        baseAmountEUR -= totalDeficit; // Deducted from EUR
                    }
                }
            }

            if (baseAmountEUR < 0) baseAmountEUR = 0;

            // 5. Calculate Final TND
            decimal amountTND = baseAmountEUR * rate;

            // 6. Save Result
            var result = new ResCalcul
            {
                EmployeeMatricule = employeeMatricule,
                Mois = mois,
                Annee = annee,
                MontantDevise = baseAmountEUR,
                TauxChangeApplique = rate,
                DeficitDeduit = deficitDeducted,
                MontantFinalTND = amountTND,
                DateCalcul = DateTime.Now
            };

            await _resCalculRepo.AddAsync(result);
            await _resCalculRepo.SaveChangesAsync();

            return result;
        }
    }
}
