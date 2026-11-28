namespace LinqEg_Day_6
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

        static void Main1()
        {
            AddRecs();
            //foreach (Employee item in lstEmp)
            //{
            //    Console.WriteLine(item.Name + " " + item.Basic);    
            //}

            /*
             * Datatypes of the Linquery
             * 1-lstEmp--->List od Employees
             * 2-emp ---->Employee
             * 3-emps --->IEnumarible of Employee
            */
            //IEnumerable<Employee> emps = from emp in lstEmp select emp;       //----->Same as 39 line number
            var emps = from emp in lstEmp select emp;  //Write an Linquery to select entire records from the List
            //in this step all the Employee properties is available in 'emps' and Datatype is Employee

            var emps1 = from emp in lstEmp select emp.Name;
            //in this step only one property is avilable in 'emps' which is emp.Name and dataType is String

            var emps2 = from emp in lstEmp select new { emp.EmpNo, emp.Name };
            //in this step more than one selected property is available and dataType is Anonymous

            //iterate or looping the emps
            foreach (string item in emps1)       
            {
                Console.WriteLine(item);
            }

        }

        static void Main()
        {
            AddRecs();
            //Using Where
            var emps = from emp in lstEmp
                       where emp.Basic > 10000
                       select emp;
            //in this 'emps' have the property of lstEmp which have Basic > 10000

            var emps1 = from emp in lstEmp
                        where emp.Basic > 10000 && emp.Basic < 12000
                        select emp.Name;
            //in this 'emps1' have only enp.Name property having Basic > 11000 and datatype is String
            //foreach(string item in emps1)
            //{
            //    Console.WriteLine(item);
            //}

            var emps2 = from emp in lstEmp
                        where emp.Basic > 11000 || emp.Name.StartsWith('V')
                        select new { emp.EmpNo, emp.Name };
            //in this 
            foreach(var item in emps2)
            {
                Console.WriteLine(item.EmpNo+" "+item.Name);
            }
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
