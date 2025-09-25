using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D08_Assignment
{
    public class Department
    {
        public int DeptID { get; set; }
        public string DeptName { get; set; }

        private List<Employee> Staff = new List<Employee>();

        public void AddStaff(Employee e)
        {
            if (e != null)
            {
                Staff.Add(e);

                // Subscribe to the EmployeeLayOff event
                e.EmployeeLayOff += RemoveStaff;
            }
        }

        // Event handler that removes employee from Staff list
        public void RemoveStaff(object sender, EmployeeLayOffEventArgs e)
        {
            if (sender is Employee emp)
            {
                Console.WriteLine($"[Department: {DeptName}] Employee {emp.EmployeeID} removed. Cause: {e.Cause}");

                Staff.Remove(emp);
            }
        }

        public void ShowStaff()
        {
            Console.WriteLine($"Department: {DeptName}, Staff Count: {Staff.Count}");
            foreach (var emp in Staff)
            {
                Console.WriteLine($" - Employee ID: {emp.EmployeeID}, Age: {DateTime.Now.Year - emp.BirthDate.Year}, VacationStock: {emp.VacationStock}");
            }
        }
    }
}
