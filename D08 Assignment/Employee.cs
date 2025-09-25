using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D08_Assignment
{
    public enum LayOffCause
    {
        VacationStockEnd,
        AgeLimitExceeded,
        SalesTargetNotAchieved,
        Resignation
    }

    public class EmployeeLayOffEventArgs : EventArgs
    {
        public LayOffCause Cause { get; set ; }
    }

    public class Employee
    {
        public event EventHandler<EmployeeLayOffEventArgs> EmployeeLayOff;

        protected virtual void OnEmployeeLayOff(EmployeeLayOffEventArgs e)
        {
            EmployeeLayOff?.Invoke(this, e);
        }

        public int EmployeeID { get; set; }
        public DateTime BirthDate { get; set; }
        public int VacationStock { get; set; }

        public virtual bool RequestVacation(DateTime From, DateTime To)
        {
            int totalDays = (To - From).Days;

            if (VacationStock >= totalDays)
            {
                VacationStock -= totalDays;
                return true;
            }
            else
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs
                {
                    Cause = LayOffCause.VacationStockEnd
                });
                return false;
            }
        }

        public virtual void EndOfYearOperation()
        {
            int age = DateTime.Now.Year - BirthDate.Year;
            if (BirthDate.Date > DateTime.Now.AddYears(-age)) age--; // adjust if birthday not yet reached

            if (age > 60)
            {
                OnEmployeeLayOff(new EmployeeLayOffEventArgs
                {
                    Cause = LayOffCause.AgeLimitExceeded
                });
            }
        }
    }

}
