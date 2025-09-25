using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D08_Assignment
{
    public class SalesPerson : Employee
    {
        public int AchievedTarget { get; set; }

        // SalesPerson should not be fired because of vacation
        public override bool RequestVacation(DateTime From, DateTime To)
        {
            Console.WriteLine($"[SalesPerson {EmployeeID}] Vacation request accepted (no stock check).");
            return true; // Always succeeds
        }

        public bool CheckTarget(int Quota)
        {
            if (AchievedTarget < Quota)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs
                {
                    Cause = LayOffCause.SalesTargetNotAchieved
                });
                return false;
            }

            Console.WriteLine($"[SalesPerson {EmployeeID}] Target achieved!");
            return true;
        }
    }
}
