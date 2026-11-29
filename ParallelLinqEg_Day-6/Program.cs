using System.Diagnostics;

namespace ParallelLinqEg_Day_6
{
    internal class Program
    {
        static List<Employee> lstEmp = new List<Employee>();
        static List<Department> lstDept = new List<Department>();
        public static void AddRecs()
        {
            lstDept.Add(new Department { DeptNo = 10, DeptName = "SALES" });
            lstDept.Add(new Department { DeptNo = 20, DeptName = "MKTG" });
            lstDept.Add(new Department { DeptNo = 30, DeptName = "IT" });
            lstDept.Add(new Department { DeptNo = 40, DeptName = "HR" });

            lstEmp.Add(new Employee { EmpNo = 1, Name = "Vikram", Basic = 10000, DeptNo = 10, Gender = "M" });
            lstEmp.Add(new Employee { EmpNo = 2, Name = "Vishal", Basic = 11000, DeptNo = 10, Gender = "M" });
            lstEmp.Add(new Employee { EmpNo = 3, Name = "Abhijit", Basic = 12000, DeptNo = 20, Gender = "M" });
            lstEmp.Add(new Employee { EmpNo = 4, Name = "Mona", Basic = 11000, DeptNo = 20, Gender = "F" });
            lstEmp.Add(new Employee { EmpNo = 5, Name = "Shweta", Basic = 12000, DeptNo = 20, Gender = "F" });
            lstEmp.Add(new Employee { EmpNo = 6, Name = "Sanjay", Basic = 11000, DeptNo = 30, Gender = "M" });
            lstEmp.Add(new Employee { EmpNo = 7, Name = "Arpan", Basic = 10000, DeptNo = 30, Gender = "M" });
            lstEmp.Add(new Employee { EmpNo = 8, Name = "Shraddha", Basic = 11000, DeptNo = 40, Gender = "F" });
        }

        //This is the parallel Linq Program
        /*
        Parallel LINQ (PLINQ) is an extension of LINQ that allows you to execute query 
        operations on multiple threads simultaneously, using multiple CPU cores where possible. 
        */

        public static void Main()
        {
            AddRecs();
            AddRecs2();
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            //var emps = lstEmp.Select(emp => new { Name = LongRunningFunc(emp.Name), emp.EmpNo });
            var emps = lstEmp.AsParallel().WithDegreeOfParallelism(2).Select(emp => new { Name = LongRunningFunc(emp.Name), emp.EmpNo });

            var emps1 = lstEmp.AsParallel().Select(emp => new { Name = LongRunningFunc(emp.Name), emp.EmpNo });
            var emps2 = lstEmp.AsParallel().AsOrdered().Select(emp => new { Name = LongRunningFunc(emp.Name), emp.EmpNo });
            var emps3 = lstEmp.AsParallel().AsOrdered().WithDegreeOfParallelism(4).Select(emp => new { Name = LongRunningFunc(emp.Name), emp.EmpNo });
            foreach(var item in emps3)
            {
                Console.WriteLine(item.Name+"->"+item.EmpNo);
            }

            stopWatch.Stop();
            Console.WriteLine("Elapsed Time is {0} ms", stopWatch.ElapsedMilliseconds);

        }
        public static string LongRunningFunc(string s)
        {
            System.Threading.Thread.Sleep(10);
            return s.ToUpper();
        }
        public static void AddRecs2()
        {
            for (int i = 0; i < 200; i++)
            {
                lstEmp.Add(new Employee { EmpNo = i + 1, Name = "Vikram" + (i + 1), Basic = 10000, DeptNo = 10, Gender = "M" });
            }
        }

        static void Main12(string[] args)
        {
            AddRecs();

            Stopwatch stopWatch = new Stopwatch();

            stopWatch.Start();

            //var emps = lstEmp.Select(emp => new { emp.Name, emp.EmpNo });
            var emps = lstEmp.AsParallel().WithDegreeOfParallelism(4).Select(emp => emp.Name);
            var emps1 = lstEmp.AsParallel().Select(emp => new { emp.Name, emp.EmpNo });

            foreach(var emp in emps)
            {
                Console.WriteLine(emp);
            }
            stopWatch.Stop();
            Console.WriteLine("Elapsed Time is {0} ms", stopWatch.ElapsedMilliseconds);
        }
    }
    public class Employee
    {
        public int EmpNo { get; set; }
        public string? Name { get; set; }
        public decimal Basic { get; set; }
        public int DeptNo { get; set; }
        public string? Gender { get; set; }
    }
    public class Department
    {
        public int DeptNo { get; set; }
        public string? DeptName { get; set; }
    }

}
