using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D08_Assignment
{
    public class Club
    {
        public int ClubID { get; set; }
        public string ClubName { get; set; }

        private List<Employee> Members = new List<Employee>();

        public void AddMember(Employee e)
        {
            if (e != null)
            {
                Members.Add(e);

                // Subscribe to EmployeeLayOff event
                e.EmployeeLayOff += RemoveMember;
            }
        }

        // Event handler for layoff
        public void RemoveMember(object sender, EmployeeLayOffEventArgs e)
        {
            if (sender is Employee emp)
            {
                if (e.Cause == LayOffCause.VacationStockEnd)
                {
                    Console.WriteLine($"[Club: {ClubName}] Employee {emp.EmployeeID} removed. Cause: {e.Cause}");
                    Members.Remove(emp);
                }
                else if (e.Cause == LayOffCause.AgeLimitExceeded)
                {
                    Console.WriteLine($"[Club: {ClubName}] Employee {emp.EmployeeID} reached age limit but stays in the club.");
                    // Do NOT remove, just log message
                }
            }
        }

        public void ShowMembers()
        {
            Console.WriteLine($"Club: {ClubName}, Members Count: {Members.Count}");
            foreach (var emp in Members)
            {
                Console.WriteLine($" - Employee ID: {emp.EmployeeID}, Age: {DateTime.Now.Year - emp.BirthDate.Year}, VacationStock: {emp.VacationStock}");
            }
        }
    }
}
