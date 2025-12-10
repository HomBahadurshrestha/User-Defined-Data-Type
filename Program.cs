using System;
namespace UserDefinedTypesDemo
{
    // --- Enumeration Example ---
    // Enum to represent days of the week
    enum DayOfWeek
    {
        Sunday,
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday
    }

    // --- Structure Example ---
    // Struct to represent an Employee information
    struct Employee
    {
        public int Id;
        public string Name;
        public double Salary;
        public DayOfWeek WorkStartDay;

        // Constructor for struct
        public Employee(int id, string name, double salary, DayOfWeek day)
        {
            Id = id;
            Name = name;
            Salary = salary;
            WorkStartDay = day;
        }

        // Method inside struct
        public void DisplayInfo()
        {
            Console.WriteLine("----- Employee Details -----");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Salary: {Salary}");
            Console.WriteLine($"Work Start Day: {WorkStartDay}");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            // Create an employee object using struct
            Employee emp1 = new Employee(101, "Ram Sharma", 50000.75, DayOfWeek.Monday);

            // Display employee details
            emp1.DisplayInfo();

            // Enum demo - printing a specific value
            DayOfWeek today = DayOfWeek.Friday;
            Console.WriteLine($"\nToday is: {today}");

            // Enum demo - converting enum to int
            int dayNumber = (int)today;
            Console.WriteLine($"Day number (0 = Sunday): {dayNumber}");
        }
    }
}
