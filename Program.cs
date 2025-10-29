namespace EmployeeManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Manager manager = new Manager(1, "Alice", 80000, 15000);
            Developer developer = new Developer(2, "Bob", 70000,8000);

            Console.WriteLine("Manager details");
            manager.DisplayDetails();
            Console.WriteLine();

            Console.WriteLine("Developer details");
            developer.DisplayDetails();
            Console.WriteLine();
        }
    }
}
