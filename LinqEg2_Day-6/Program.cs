namespace LinqEg2_Day_6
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

        public static Employee SelectEmp(Employee e)
        {
            return e;
        }          //-------------->This function is need for 'emps' 
        static void Main1(string[] args)
        {
            AddRecs();
            //var emps = from emp in lstEmp
            //           select emp;

            //Instead of Writeing the Whole Queary we simply Use the 'Select'delegate FUNC which can accept the anonynous type of parameter
            var emps = lstEmp.Select(SelectEmp);       //we created the function name SelectEmp and it return Emplopyee type 
                                                       //and the method is passed as reference to 'Select' func
            
            var emps1 = lstEmp.Select(delegate (Employee emp) { return emp; });
            //Insted of creating the saperate function we can create here the delegate function 

            var emps2 = lstEmp.Select(emp => emp);
            //Insted of creating the delegate we can also write the lambda function which can take the emp as parameter and return emp
            foreach(var item in emps2)
            {
                Console.WriteLine(item.Name);
            }

            var emps3 = lstEmp.Select(emp => emp.Name);     //selecting only Name(String) property from emp

            var emps4 = lstEmp.Select(emp => new { emp.Name, emp.Basic,emp.Gender });
            //Selecting the specific 3 proprty insted of whole object or One Property
        }
        public static Employee IsBasicGreaterThan(Employee e)
        {
            return e;
        }
        //Using Where Condition
        public static void Main2()
        {
            AddRecs();
            //var emps = from emp in lstEmp
            //           where emp.Basic > 10000
            //           select emp;

            var emps = lstEmp.Select(IsBasicGreaterThan);  //Create an saperate function and the pass it to 'Select' func
            var emps1 = lstEmp.Where(emp => emp.Basic > 10000);
            //insted of createing saperate function 'Where' is available which can take anonymous type as input and return 'Boolean' as output
            //then it select the query which ca return only 'true' properties
            foreach(var item in emps1)
            {
                Console.WriteLine(item.EmpNo);
            }

            var emps2 = lstEmp.Where(emp => emp.Basic > 10000).Select(emp => emp);
            //'Select' clause use the result of 'Where' clause hence
            //----------->Always follow the order of Where -> Select;
            //emps2 is correct way to write the query

            //var emp3 = lstEmp.Select(emp => emp.Name).Where(emp => emp.Basic > 10000);  //error
            //if we write 'Select' clause first then 'Where' clause only restrict on the result of Select Clause

            //var emps4 = lstEmp.Select(emp => emp.Basic).Where(emp => emp.Basic > 10000);//error
            var emps5 = lstEmp.Select(emp => emp.Basic).Where(emp => emp > 10000);
        }
        //Using Orderby 
        public static void Main3()
        {
            AddRecs();
            var emps = lstEmp.OrderBy(emp => emp.Name);
            //Ascending order
            //foreach(var item in emps)
            //{
            //    Console.WriteLine(item.Name);
            //}
            var emps1 = lstEmp.OrderByDescending(emp => emp.Name).Select(emp => emp.Basic + " " + emp.Name);

            var emps2 = lstEmp.OrderBy(emp => emp.Basic).ThenByDescending(emp => emp.Name);
            foreach(var item in emps2)
            {
                Console.WriteLine(item.Basic+" "+item.Name);
            }
        }
        //Using Join
        public static void Main4()
        {
            AddRecs();

            //var emps = from emp in lstEmp
            //           join dept in lstDept
            //           on emp.DeptNo equals dept.DeptNo
            //           select new { emp, dept };

            var emps = lstEmp.Join(lstDept, emp => emp.DeptNo, dept => dept.DeptNo, 
                                  (emp, dept) => new { emp, dept });

            foreach(var item in emps)
            {
                Console.WriteLine(item.dept.DeptName+" "+item.emp.DeptNo);
            }

            var emps1 = lstEmp.Join(lstDept, emp => emp.DeptNo, dept => dept.DeptNo, 
                                   (emp, dept) => new { emp.Name, dept.DeptName });
        }

        //To select Single record from Collection --->Using Single & SingleOrDefault Keyword
        public static void Main5()
        {
            AddRecs();
            /* -----------> For Single <-----------------
             -Single return first matching record if found but record is not found then it raise an error
             - if the condition match more than one record then it gives an error
            */
            var emp = lstEmp.Single(e => e.EmpNo == 1);  //run if Record Found
            //var emp1 = lstEmp.Single(e => e.EmpNo == 10); //error if Record is not Found
            //var emp2 = lstEmp.Single(e => e.Basic > 10000);

            Console.WriteLine(emp.Name);

            /*
             ---------->For SingleOrDefault <-----------------
                -it Works in all of following condition it return 'null' if record id not found 
                -match multiple record it gives an error
            */
            var emp3 = lstEmp.SingleOrDefault(e => e.EmpNo == 1);    //return matches record
            var emp4 = lstEmp.SingleOrDefault(e => e.EmpNo == 10)!;   //null  --record not found
            //var emp5 = lstEmp.SingleOrDefault(e => e.Basic > 10000);  --error dur to matching multiple records

            Console.WriteLine("Emp3: "+emp3.Name);
            Console.WriteLine("Emp4: "+emp4.Name);
        }
        //deffered execution
        public static void Main6()
        {
            //In deferred execution, the LINQ query does not execute when you create it.
            //It executes later, when you actually access or iterate over its results.            
            //it is by default deferred execution in Linquery
                        AddRecs();
            var emps = from emp in lstEmp
                       select emp;          //here if it is execute when you create it the record is available in lstEmp is 8

            var eamps1 = lstEmp.Select(emp => emp);

            Console.WriteLine();
            lstEmp.RemoveAt(0);       //remove the one record

            foreach(var item in emps)       //but it available only 7 record 
            {                               //Because it execute when access or iterate over records (called Defferd Execution)
                Console.WriteLine(item.EmpNo);
            }
            Console.ReadLine();
            lstEmp.Add(new Employee { EmpNo = 9, Name = "New Rec", Basic = 15000, DeptNo = 5, Gender = "M" });

            foreach(var item in emps)   //latest updated record 8 return
            {
                Console.WriteLine(item.EmpNo);
            }

        }
        // immediate Execution
        public static void Main7()
        {
            AddRecs();
            //In deferred execution, the LINQ query does not execute when you create it.
            //It executes later, when you actually access or iterate over its results.AddRecs();

            var emps = lstEmp.Select(emp => emp);
            //Console.WriteLine("1:"+emps.GetType);
            //to make it immediate execution convert it into any collection
            emps = emps.ToList();
            //Console.WriteLine("2:"+emps.GetType);

            lstEmp.RemoveAt(0);
            
            lstEmp.Add(new Employee { EmpNo = 9, Name = "New", Basic = 11000, DeptNo = 40, Gender = "F" });
            foreach(var item in emps)
            {
                Console.WriteLine(item.EmpNo);
            }

        }

        //Single Group
        public static void Main8()
        {
            AddRecs();
            var emps = from emp in lstEmp
                       group emp by emp.DeptNo;
            foreach(var item in emps)
            {
                Console.WriteLine("Group :"+item.Key);
                foreach(var e in item)
                {
                    Console.WriteLine(e.DeptNo);
                }
                Console.WriteLine();
            }
        }

        //Grouping with name
        public static void Main9()
        {
            AddRecs();

            var emps = from emp in lstEmp
                       group emp by emp.DeptNo into group1
                       select group1;

            foreach(var item in emps)
            {
                Console.WriteLine(item.Key);
                foreach(var e in item)
                {
                    Console.WriteLine(e.EmpNo);
                }
                Console.WriteLine();
            }
        }
        //Grouping with properties
        public static void Main()
        {
            AddRecs();

            var emps = from emp in lstEmp
                       group emp by emp.DeptNo into group1
                       select new { group1, Count = group1.Count(), Max = group1.Max(x => x.Basic), Min = group1.Min(x => x.Basic) };
            foreach(var item in emps)
            {
                Console.WriteLine("Group Name: "+item.group1.Key);
                Console.WriteLine("No of Records : "+item.Count);
                Console.WriteLine("Min Sal in Group: "+item.Min);
                Console.WriteLine("Max Sal in Group: " + item.Max);

                foreach(var e in item.group1)
                {
                    Console.WriteLine(e);
                }
                Console.WriteLine();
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
