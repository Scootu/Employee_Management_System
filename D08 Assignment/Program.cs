


using D08_Assignment;

class Program
{
    static void Main()
    {
        Employee emp1 = new Employee
        {
            EmployeeID = 101,
            BirthDate = new DateTime(1960, 5, 1), // Age > 60
            VacationStock = 5
        };

        Employee emp2 = new Employee
        {
            EmployeeID = 102,
            BirthDate = new DateTime(1995, 7, 10),
            VacationStock = 2
        };
        #region Department
        Department itDept = new Department { DeptID = 1, DeptName = "IT" };

        itDept.AddStaff(emp1);
        itDept.AddStaff(emp2);

        Console.WriteLine("Initial staff:");
        itDept.ShowStaff();

        // Case 1: emp2 requests vacation more than stock -> removed
        Console.WriteLine("\nemp2 requesting 5-day vacation...");
        emp2.RequestVacation(DateTime.Now, DateTime.Now.AddDays(5));

        // Case 2: End of year -> emp1 too old -> removed
        Console.WriteLine("\nRunning EndOfYearOperation...");
        emp1.EndOfYearOperation();

        Console.WriteLine("\nFinal staff:");
        itDept.ShowStaff();
        #endregion

        #region Club
        Club sportsClub = new Club { ClubID = 1, ClubName = "Sports Club" };


        sportsClub.AddMember(emp1);
        sportsClub.AddMember(emp2);

        Console.WriteLine("Initial Club Members:");
        sportsClub.ShowMembers();

        // Case 1: emp2 requests too many vacation days
        Console.WriteLine("\nemp2 requesting 5 days...");
        emp2.RequestVacation(DateTime.Now, DateTime.Now.AddDays(5));

        // Case 2: End of year operation → emp1 age > 60, but stays in club
        Console.WriteLine("\nRunning EndOfYearOperation...");
        emp1.EndOfYearOperation();

        Console.WriteLine("\nFinal Club Members:");
        sportsClub.ShowMembers();

        #endregion

        #region Sales & board Members 
        Department salesDept = new Department { DeptID = 10, DeptName = "Sales" };
        Club vipClub = new Club { ClubID = 1, ClubName = "VIP Club" };

        SalesPerson sp = new SalesPerson
        {
            EmployeeID = 301,
            BirthDate = new DateTime(1990, 1, 1),
            AchievedTarget = 50
        };

        BoardMember bm = new BoardMember
        {
            EmployeeID = 401,
            BirthDate = new DateTime(1940, 1, 1) // >60, but no retirement
        };

        salesDept.AddStaff(sp);
        salesDept.AddStaff(bm);

        vipClub.AddMember(sp);
        vipClub.AddMember(bm);

        Console.WriteLine("\n=== Initial State ===");
        salesDept.ShowStaff();
        vipClub.ShowMembers();

        // Case 1: SalesPerson fails target
        Console.WriteLine("\nSalesPerson checking target (quota = 100)...");
        sp.CheckTarget(100);

        // Case 2: Board Member tries vacation
        Console.WriteLine("\nBoard Member requesting vacation...");
        bm.RequestVacation(DateTime.Now, DateTime.Now.AddDays(15));

        // Case 3: End of year (Board member ignored, but SalesPerson would normally be checked)
        Console.WriteLine("\nEnd of year operation...");
        sp.EndOfYearOperation();
        bm.EndOfYearOperation();

        // Case 4: Board Member resigns
        Console.WriteLine("\nBoard Member resigning...");
        bm.Resign();

        Console.WriteLine("\n=== Final State ===");
        salesDept.ShowStaff();
        vipClub.ShowMembers();
        #endregion
    }
}