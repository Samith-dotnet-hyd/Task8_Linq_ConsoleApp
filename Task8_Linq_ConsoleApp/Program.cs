using System;
using System.Collections.Generic;
using System.Linq;

namespace Task8_Linq_ConsoleApp
{
    internal class Program
    {
        public class Employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Department { get; set; }
            public decimal Salary { get; set; }
            public int DepartmentId { get; set; }
        }

        public class Department
        {
            public int DepartmentId { get; set; }
            public string DepartmentName { get; set; }
        }

        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "Samith", Department = "HR", Salary = 60000, DepartmentId = 1 },
                new Employee { Id = 2, Name = "Pavan", Department = "IT", Salary = 80000, DepartmentId = 2 },
                new Employee { Id = 3, Name = "Akhil", Department = "Finance", Salary = 75000, DepartmentId = 3 },
                new Employee { Id = 4, Name = "Jayanth", Department = "IT", Salary = 90000, DepartmentId = 2 },
                new Employee { Id = 5, Name = "Dhanunjai", Department = "HR", Salary = 62000, DepartmentId = 1 }
            };

            List<Department> departments = new List<Department>
            {
                new Department { DepartmentId = 1, DepartmentName = "HR" },
                new Department { DepartmentId = 2, DepartmentName = "IT" },
                new Department { DepartmentId = 3, DepartmentName = "Finance" }
            };

            //  Employees with salary > 80000
            Console.WriteLine("\nEmployees with salary > 80000:");
            var itEmployees = employees.Where(e => e.Salary > 80000).ToList();
            foreach (var e in itEmployees)
                Console.WriteLine($"{e.Name} - {e.Salary}");

            //  Display only employee names and salaries
            Console.WriteLine("\nEmployee Names and Salaries:");
            var employeeNamesAndSalaries = employees.Select(e => new { e.Name, e.Salary }).ToList();
            foreach (var e in employeeNamesAndSalaries)
                Console.WriteLine($"{e.Name} - {e.Salary}");

            //  Sort employees by name (ascending)
            Console.WriteLine("\nEmployees sorted by Name:");
            var sortedByName = employees.OrderBy(e => e.Name).ToList();
            foreach (var e in sortedByName)
                Console.WriteLine($"{e.Name} - {e.Department} - {e.Salary}");

            //  Sort employees by salary (descending)
            Console.WriteLine("\nEmployees sorted by Salary (Descending):");
            var sortedEmployees = employees.OrderByDescending(e => e.Salary).ToList();
            foreach (var e in sortedEmployees)
                Console.WriteLine($"{e.Name} - {e.Salary}");

            //  Group employees by their department
            Console.WriteLine("\nEmployees grouped by Department:");
            var groupedByDepartment = employees.GroupBy(e => e.Department).ToList();
            foreach (var group in groupedByDepartment)
            {
                Console.WriteLine($"\nDepartment: {group.Key}");
                foreach (var emp in group)
                    Console.WriteLine($"   {emp.Name} - {emp.Salary}");
            }

            // Inner join between employees and departments
            Console.WriteLine("\nEmployee with Department Name (Inner Join):");
            var employeeDepartment = employees.Join(departments,
                e => e.DepartmentId,
                d => d.DepartmentId,
                (e, d) => new { e.Name, d.DepartmentName }).ToList();
            foreach (var ed in employeeDepartment)
                Console.WriteLine($"{ed.Name} - {ed.DepartmentName}");

            //  Group Join (Department with its Employees)
            Console.WriteLine("\nDepartment with Employees (Group Join):");
            var departmentEmployees = departments.GroupJoin(employees,
                d => d.DepartmentId,
                e => e.DepartmentId,
                (d, emp) => new { d.DepartmentName, Employees = emp.Select(e => e.Name).ToList() }).ToList();
            foreach (var de in departmentEmployees)
                Console.WriteLine($"{de.DepartmentName}: {string.Join(", ", de.Employees)}");

            //  Display distinct employee names
            Console.WriteLine("\nDistinct Employee Names:");
            var distinctEmployeeNames = employees.Select(e => e.Name).Distinct().ToList();
            Console.WriteLine(string.Join(", ", distinctEmployeeNames));

            //  Pagination — display second page (page size = 2)
            Console.WriteLine("\nPaged Employees (Page 2, Size 2):");
            var pagedEmployees = employees.Skip(2).Take(2).ToList();
            foreach (var e in pagedEmployees)
                Console.WriteLine($"{e.Name} - {e.Salary}");

            Console.WriteLine("\n--- End of Output ---");
            Console.ReadLine();
        }
    }
}
