using System;

namespace OperatorsAssignment
{
    // Define the Employee class
    public class Employee
    {
        // Auto-implemented properties for Employee details
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Overload the "==" operator to compare Employees by their Id
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // If both are null, return true
            if (ReferenceEquals(emp1, null) && ReferenceEquals(emp2, null))
                return true;

            // If one is null and the other is not, return false
            if (ReferenceEquals(emp1, null) || ReferenceEquals(emp2, null))
                return false;

            // Compare Employee Ids
            return emp1.Id == emp2.Id;
        }

        // Overload the "!=" operator (must be paired with "==")
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            return !(emp1 == emp2);
        }

        // Override Equals() to maintain consistency with "=="
        public override bool Equals(object obj)
        {
            if (obj is Employee emp)
                return this.Id == emp.Id;

            return false;
        }

        // Override GetHashCode() whenever Equals is overridden
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate first Employee object and assign values
            Employee employee1 = new Employee() { Id = 101, FirstName = "Alice", LastName = "Johnson" };

            // Instantiate second Employee object and assign values
            Employee employee2 = new Employee() { Id = 101, FirstName = "Bob", LastName = "Smith" };

            // Compare the two Employee objects using overloaded "=="
            Console.WriteLine("Are employee1 and employee2 equal? " + (employee1 == employee2));

            // Compare the two Employee objects using overloaded "!="
            Console.WriteLine("Are employee1 and employee2 not equal? " + (employee1 != employee2));

            // Keep the console window open
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
