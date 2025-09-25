# Employee Management System (C# OOP with Events)

## 📌 Overview
This project demonstrates an **Employee Management System** in C# using **Object-Oriented Programming (OOP)** principles and **events/delegates**.  
It models a company environment with different employee types, departments, and clubs, and applies business rules for layoffs, retirement, and resignations.  

---

## 🏢 Main Concepts

- **Employee Base Class**  
  - Defines common properties (`EmployeeID`, `BirthDate`, `VacationStock`).  
  - Raises an event `EmployeeLayOff` whenever an employee must leave the company.  

- **LayOff Rules**  
  Employees may be removed (laid off) in the following cases:
  1. Vacation stock goes below 0.  
  2. Age > 60 (retirement).  
  3. Sales target not achieved (for Sales employees).  
  4. Voluntary resignation (for Board members).  

- **Event Handling**  
  - `Department` objects subscribe to the employee’s layoff event and remove staff members automatically.  
  - `Club` objects also subscribe, but with different rules (e.g., board members remain club members forever).  

---

## 👩‍💻 Employee Types

- **Normal Employee**
  - Fired if vacation stock < 0.  
  - Fired if age > 60.  

- **SalesPerson**
  - Has no vacation stock (not fired due to vacation).  
  - Fired if sales target is not achieved.  

- **BoardMember**
  - No retirement age (age > 60 allowed).  
  - No vacation stock (vacation requests always accepted).  
  - Fired only when resigning.  
  - Remains forever in company clubs (even if resigned).  

---

## 🏛 Company Structures

- **Department**
  - Maintains a list of employees.  
  - Removes employees if layoff occurs (any cause).  

- **Club**
  - Maintains a list of members.  
  - Removes members only if vacation stock < 0.  
  - Keeps members even if age > 60 or resignation occurs (for board members).  

---

## ⚙️ Example Flow (`Program.cs`)

1. Create a department (`Sales`) and a club (`VIP Club`).  
2. Add a `SalesPerson` and a `BoardMember`.  
3. Run different scenarios:
   - Salesperson fails to achieve target → removed from department and club.  
   - BoardMember requests vacation → accepted (no stock).  
   - End-of-year operation → BoardMember stays (no retirement).  
   - BoardMember resigns → removed from department, but **remains in the club**.  

---

## 📜 Sample Output
```
Output : 
Initial staff:
Department: IT, Staff Count: 2
 - Employee ID: 101, Age: 65, VacationStock: 5
 - Employee ID: 102, Age: 30, VacationStock: 2

emp2 requesting 5-day vacation...
[Department: IT] Employee 102 removed. Cause: VacationStockEnd

Running EndOfYearOperation...
[Department: IT] Employee 101 removed. Cause: AgeLimitExceeded

Final staff:
Department: IT, Staff Count: 0
Initial Club Members:
Club: Sports Club, Members Count: 2
 - Employee ID: 101, Age: 65, VacationStock: 5
 - Employee ID: 102, Age: 30, VacationStock: 2

emp2 requesting 5 days...
[Department: IT] Employee 102 removed. Cause: VacationStockEnd
[Club: Sports Club] Employee 102 removed. Cause: VacationStockEnd

Running EndOfYearOperation...
[Department: IT] Employee 101 removed. Cause: AgeLimitExceeded
[Club: Sports Club] Employee 101 reached age limit but stays in the club.

Final Club Members:
Club: Sports Club, Members Count: 1
 - Employee ID: 101, Age: 65, VacationStock: 5

=== Initial State ===
Department: Sales, Staff Count: 2
 - Employee ID: 301, Age: 35, VacationStock: 0
 - Employee ID: 401, Age: 85, VacationStock: 0
Club: VIP Club, Members Count: 2
 - Employee ID: 301, Age: 35, VacationStock: 0
 - Employee ID: 401, Age: 85, VacationStock: 0

SalesPerson checking target (quota = 100)...
[Department: Sales] Employee 301 removed. Cause: SalesTargetNotAchieved

Board Member requesting vacation...
[BoardMember 401] Vacation request accepted (not a full-time employee).

End of year operation...
[BoardMember 401] End of year check skipped (no retirement).

Board Member resigning...
[Department: Sales] Employee 401 removed. Cause: Resignation

=== Final State ===
Department: Sales, Staff Count: 0
Club: VIP Club, Members Count: 2
 - Employee ID: 301, Age: 35, VacationStock: 0
 - Employee ID: 401, Age: 85, VacationStock: 0
 
```
---

## 🎯 Key Learning Points
- Usage of **events and delegates** for handling employee layoffs.  
- Application of **inheritance and polymorphism** for different employee types.  
- Separation of business logic between **departments** and **clubs**.  
- Demonstrates **real-world OOP modeling** in C#. 