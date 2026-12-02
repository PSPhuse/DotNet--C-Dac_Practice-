using Microsoft.Data.SqlClient;
using System.Data;

namespace ReadAllData_Day_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<Employee> lst = GetAllEmployees();
            //foreach(Employee item in lst)
            //{
            //    Console.WriteLine(item.EmpNo+" => "+item.Name);
            //}

            Employee obj1 = GetSingle(10);
            Console.WriteLine(obj1);

        }
        static List<Employee> GetAllEmployees()
        {
            List<Employee> lstEmp = new List<Employee>();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                con.Open();

                SqlCommand cmdReadAll = new SqlCommand();
                cmdReadAll.Connection = con;
                cmdReadAll.CommandType = CommandType.Text;
                cmdReadAll.CommandText = "Select * from Employees";

                SqlDataReader data = cmdReadAll.ExecuteReader();
                //----------->ExecuteReader()    ------>return all the data of table Type of ------>SqlDataReader
                while (data.Read())              //------->.Read() -->Return true when it read the row to table
                {

                    Employee obj = new Employee { EmpNo = Convert.ToInt32(data["EmpNo"]), Name = Convert.ToString(data["Name"]), Basic = Convert.ToDecimal(data["Basic"]), DeptNo = Convert.ToInt32(data["DeptNo"]) };
                    lstEmp.Add(obj);
                }
                data.Close();      //------------->Always need to Relese the lock of database
                                   //----------->SqlDataReader Lock the database and do not get entry to any task while performing the operation
                                   //-------->So when the data reading is completed then imediately relese the lock (Close the Connection)

                
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                con.Close();
                Console.WriteLine("Connection Closed...");
            }
            return lstEmp;
        }

        static Employee GetSingle(int EmpNo)
        {
            Employee? obj = null;
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                con.Open();

                SqlCommand cmdReadAll = new SqlCommand();
                cmdReadAll.Connection = con;
                cmdReadAll.CommandType = CommandType.Text;
                cmdReadAll.CommandText = "Select * from Employees where EmpNo = @EmpNo";

                cmdReadAll.Parameters.AddWithValue("@EmpNo", EmpNo);

                SqlDataReader data = cmdReadAll.ExecuteReader();
                //----------->ExecuteReader()    ------>return all the data of table Type of ------>SqlDataReader
                if(data.Read())
                {
                    obj = new Employee { EmpNo = Convert.ToInt32(data["EmpNo"]), Name = Convert.ToString(data["Name"]), Basic = Convert.ToDecimal(data["Basic"]), DeptNo = Convert.ToInt32(data["DeptNo"]) };

                }

                data.Close();      //------------->Always need to Relese the lock of database
                                   //----------->SqlDataReader Lock the database and do not get entry to any task while performing the operation
                                   //-------->So when the data reading is completed then imediately relese the lock (Close the Connection)


            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                con.Close();
                Console.WriteLine("Connection Closed...");
            }
            return obj!;
        }

        //to shared the connection of multiple data records


        //------------->

    }
    public class Employee
    {
        public int EmpNo { get; set;  }
        public string? Name { get;set; }
        public decimal Basic { get; set; }
        public int DeptNo { get; set; }

        public override string? ToString()
        {
            return $"EmpNo:{EmpNo}\nName:{Name}\nBasic:{Basic}\nDeptNo:{DeptNo}";
        }
    }
}
