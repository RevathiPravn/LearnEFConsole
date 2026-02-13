using LearnEFConsole.Data;
using LearnEFConsole.Model;
class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n===== Employee Management =====");
            Console.WriteLine("1. Add Employee");
            Console.WriteLine("2. View Employees");
            Console.WriteLine("3. Update Employee");
            Console.WriteLine("4. Delete Employee");
            Console.WriteLine("5. Practice");
            Console.WriteLine("6. Exit");

            Console.Write("Select Option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddEmployee();
                    break;

                case "2":
                    ViewEmployees();
                    break;

                case "3":
                    UpdateEmployee();
                    break;

                case "4":
                    DeleteEmployee();
                    break;

                case "5":
                    CommonPractice();
                    break;
                case "6":
                    return;
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
        static void AddEmployee()
        {
            using var context = new AppDbContext();

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Salary: ");
            int salary = int.Parse(Console.ReadLine());

            var emp = new Employee
            {
                Name = name,
                Salary = salary
            };

            context.Employees.Add(emp);
            context.SaveChanges();

            Console.WriteLine("Employee Added!");
        }
        static void ViewEmployees()
        {
            using (var context = new AppDbContext()) {
                var employees = context.Employees.ToList();
                Console.WriteLine("List of Employees");
                foreach (var emp in employees)
                {
                    Console.WriteLine($"Id:{emp.Id} , Name : {emp.Name} , Salary : {emp.Salary},Department : {emp.Department} ");
                }
            }
        }
        static void UpdateEmployee()
        {
            using (var context = new AppDbContext()) {
               /* var emp = context.Employees.Where(e => e.Id == 3).FirstOrDefault();
                    emp.Department = "Developer";
                    context.SaveChanges();*/
                
                
              if (emp.Salary != null)
                {
                    emp.Salary=400000;
                    context.SaveChanges();
                }
            }


        }
        static void DeleteEmployee()
        {
            using (var context = new AppDbContext()) {
                var emp = context.Employees.FirstOrDefault(e => e.Id == 2);
                context.Employees.Remove(emp);
                context.SaveChanges();
                Console.WriteLine("Deleted successfully");

            }
        }
        static void CommonPractice()
        {
            //Gets employees with salary > 30000
            /*  using (var context = new AppDbContext())
              {
                  var emp = context.Employees.Where(e => e.Salary > 873899);
                  foreach (var em in emp)
                  {
                      Console.WriteLine($"Id:{em.Id} , Name : {em.Name} , Salary : {em.Salary} ");
                  }
              }*/
            //Order by name
            /* using (var context = new AppDbContext())
             {
                 var emp = context.Employees.OrderBy(e => e.Name).ToList();
                 foreach (var em in emp)
                 {
                     Console.WriteLine($"Id:{em.Id} , Name : {em.Name} , Salary : {em.Salary} ");
                 }

             }*/
            //Select only Name and Salary
            /* using (var context = new AppDbContext())
             {
                 var emp = context.Employees.Select(e => new { e.Name, e.Salary }).ToList();
                 foreach (var em in emp)
                 {
                     Console.WriteLine($" Name : {em.Name} , Salary : {em.Salary} ");
                 }
             }
             */
            using (var context = new AppDbContext())
            {
                var top2emp = context.Employees.OrderByDescending(e => e.Salary)
                    .Select(e => new { e.Name, e.Salary })
                    .Skip(2)
                    .Take(2)
                    .ToList();

                foreach (var em in top2emp)
                {
                    Console.WriteLine($" Name : {em.Name} , Salary : {em.Salary} ");
                }
            }
        }
    }
}