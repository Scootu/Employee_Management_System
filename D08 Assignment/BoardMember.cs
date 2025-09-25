using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D08_Assignment
{
    public class BoardMember : Employee
    {
        // Board members ignore vacation stock entirely
        public override bool RequestVacation(DateTime From, DateTime To)
        {
            Console.WriteLine($"[BoardMember {EmployeeID}] Vacation request accepted (not a full-time employee).");
            return true;
        }

        // Board members ignore age > 60 rule
        public override void EndOfYearOperation()
        {
            Console.WriteLine($"[BoardMember {EmployeeID}] End of year check skipped (no retirement).");
        }

        // Resignation triggers layoff
        public void Resign()
        {
            OnEmployeeLayOff(new EmployeeLayOffEventArgs
            {
                Cause = LayOffCause.Resignation
            });
        }
    }
}
