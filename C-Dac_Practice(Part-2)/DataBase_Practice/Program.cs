using System.Data;
using Microsoft.Data.SqlClient;
namespace DataBase_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Connect();
            //InsertDept();
            //Insert1();
            Employee obj = new Employee { EmpNo = 8, Name = "Alfred D'Mello", Basic = 40000, DeptNo = 10 };
            //Insert3(obj);
            //Insert4(obj);

            Employee obj1 = new Employee { EmpNo = 8, Name = "Sample'23", Basic = 25000, DeptNo = 40 };
            //UpdateData(obj1);
            //UpdateData1(obj);

            Employee obj2 = new Employee { EmpNo = 2 };
            //DeleteData(obj2);
            //DeleteData1(obj2);

            //ReadSingle();
            //ReadMultipleRecord();
            //NextDataReader();
            /*
            List<Employee> lst = GetAllEmployee();
            foreach(Employee emp1 in lst)
            {
                Console.WriteLine($"{emp1.EmpNo} {emp1.Name} {emp1.Basic} {emp1.DeptNo}");
            }
            */
            Employee emp = GetSingleEmployee();

            if (emp != null)
            {
                Console.WriteLine("EmpNo :" + emp.EmpNo);
                Console.WriteLine("Name :" + emp.Name);
                Console.WriteLine("Basic :" + emp.Basic);
                Console.WriteLine("DeptNo :" + emp.DeptNo);
            }
            else
            {
                Console.WriteLine("Employee not found");
            }
        }
        static void Connect()
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();
                Console.WriteLine("Connect Succesfully");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Connection Closed");
            }
        }

        static void Insert1()
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();    //-------------->Open the DataBase Connection

                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = cn;
                cmdInsert.CommandType = CommandType.Text;
                cmdInsert.CommandText = "insert into Employees values(1,'Parshu',50000,10)";

                int row = cmdInsert.ExecuteNonQuery();
                Console.WriteLine($"Data Inserted: {row} No. of Rows Affected");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Connection Closed");
            }
        }
        static void InsertDept()
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();

                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = cn;
                cmdInsert.CommandType = CommandType.Text;
                //cmdInsert.CommandText = "Insert into Departments values(10,'IT')";
                //cmdInsert.CommandText = "Insert into Departments values(20,'HR')";
                cmdInsert.CommandText = "Insert into Departments values(30,'Sales')";
                //cmdInsert.CommandText = "Insert into Departments values(40,'Market')";

                cmdInsert.ExecuteNonQuery();
                Console.WriteLine("Data Inserted...");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Connection Closed");
            }
        }

        static void Insert2(Employee e)
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();

                SqlCommand sql = new SqlCommand();
                sql.Connection = cn;
                sql.CommandType = CommandType.Text;
                //sql.CommandText = "insert into Employees values(4,'Abhay',35000,40)";
                sql.CommandText = $"insert into Employees values({e.EmpNo},'{e.Name}',{e.Basic},{e.DeptNo})";
                sql.ExecuteNonQuery();
                Console.WriteLine("Data Inserted...");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Connection CLosed");
            }
        }
        //Insert Data With Special Symbol but and take care about the SQLInjection
        static void Insert3(Employee obj)
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();

                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.Connection = cn;
                cmdInsert.CommandType = CommandType.Text;
                cmdInsert.CommandText = "insert into Employees values(@EmpNo,@Name,@Basic,@DeptNo)";

                cmdInsert.Parameters.AddWithValue("@EmpNo", obj.EmpNo);
                cmdInsert.Parameters.AddWithValue("@Name", obj.Name);
                cmdInsert.Parameters.AddWithValue("@Basic", obj.Basic);
                cmdInsert.Parameters.AddWithValue("@DeptNo", obj.DeptNo);


                cmdInsert.ExecuteNonQuery();
                Console.WriteLine("Inserted....");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Closed...");
            }
        }
        //Insert Data using 'Store Procedure'  --->Also Take Care of Special Symbol Data and SQLInjuction
        static void Insert4(Employee obj)
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();

                SqlCommand sql = new SqlCommand();
                sql.Connection = cn;
                sql.CommandType = CommandType.StoredProcedure;
                sql.CommandText = "InsertEmployee";           //------->InsertEmployee is the StoredProcedure

                sql.Parameters.AddWithValue("@EmpNo", obj.EmpNo);
                sql.Parameters.AddWithValue("@Name", obj.Name);
                sql.Parameters.AddWithValue("@Basic", obj.Basic);
                sql.Parameters.AddWithValue("@DeptNo", obj.DeptNo);

                sql.ExecuteNonQuery();
                Console.WriteLine("Inserted Data");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Closed");
            }
        }
        //Update the record with Object Parameter
        static void UpdateData(Employee obj)
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = $"Update Employees set Name = @Name,Basic = @Basic,DeptNo = @DeptNo where EmpNo = @EmpNo";

                cmd.Parameters.AddWithValue("@Name", obj.Name);
                cmd.Parameters.AddWithValue("@Basic", obj.Basic);
                cmd.Parameters.AddWithValue("@EmpNo", obj.EmpNo);
                cmd.Parameters.AddWithValue("@DeptNo", obj.DeptNo);

                cmd.ExecuteNonQuery();
                Console.WriteLine("Data Updated...");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Closed...");
            }
        }
        //Update Using Store Procedure
        static void UpdateData1(Employee obj)
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();

                SqlCommand cmdUpdate = new SqlCommand();
                cmdUpdate.Connection = cn;
                cmdUpdate.CommandType = CommandType.StoredProcedure;
                cmdUpdate.CommandText = "UpdateEmployee";

                cmdUpdate.Parameters.AddWithValue("@Name", obj.Name);
                cmdUpdate.Parameters.AddWithValue("@Basic", obj.Basic);
                cmdUpdate.Parameters.AddWithValue("@DeptNo", obj.DeptNo);
                cmdUpdate.Parameters.AddWithValue("@EmpNo", obj.EmpNo);

                cmdUpdate.ExecuteNonQuery();
                Console.WriteLine("Record Updated....");

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Closed....");
            }
        }

        static void DeleteData(Employee obj)
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

            try
            {
                cn.Open();

                SqlCommand cmdDelete = new SqlCommand();
                cmdDelete.Connection = cn;
                cmdDelete.CommandType = CommandType.Text;
                cmdDelete.CommandText = "delete from employees where EmpNo = @EmpNo";

                cmdDelete.Parameters.AddWithValue("@EmpNo", obj.EmpNo);

                cmdDelete.ExecuteNonQuery();
                Console.WriteLine("Deleted Record");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Closed...");
            }
        }
        //Delete Using StoreProcedure
        static void DeleteData1(Employee obj)
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";

            try
            {
                cn.Open();

                SqlCommand cmdDelete = new SqlCommand();
                cmdDelete.Connection = cn;
                cmdDelete.CommandType = CommandType.StoredProcedure;
                cmdDelete.CommandText = "DeleteEmployee";

                cmdDelete.Parameters.AddWithValue("@EmpNo", obj.EmpNo);

                cmdDelete.ExecuteNonQuery();
                Console.WriteLine("Recore deleted");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Closed...");
            }
        }

        static void ReadSingle()
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();

                SqlCommand readSingle = new SqlCommand();
                readSingle.Connection = cn;
                readSingle.CommandType = CommandType.Text;
                readSingle.CommandText = "Select Name from Employees where EmpNo = 5";

                var name = readSingle.ExecuteScalar(); //----------->is used to write Single Record of data
                                                       //----------->it read the only one value of the specfifed record
                                                       //---------->it query gives multiple record as output then it select very first record of rirst column which is 
                Console.WriteLine("Read data Successfully");
                Console.WriteLine(name);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Closed....");
            }
        }

        static void ReadMultipleRecord()
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();

                SqlCommand readMulti = new SqlCommand();
                readMulti.Connection = cn;
                readMulti.CommandType = CommandType.Text;
                readMulti.CommandText = "Select * from Employees ";

                SqlDataReader rec = readMulti.ExecuteReader();
                while (rec.Read())
                {
                    Console.WriteLine(rec["Name"]);
                }
                rec.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
                Console.WriteLine("Closed....");
            }
        }

        static void NextDataReader()
        {
            SqlConnection cn = new SqlConnection();
            cn.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                cn.Open();

                SqlCommand nextReader = new SqlCommand();
                nextReader.Connection = cn;
                nextReader.CommandType = CommandType.Text;
                nextReader.CommandText = "select * from Employees; select * from Departments";

                SqlDataReader nextR1 = nextReader.ExecuteReader();

                while (nextR1.Read())
                {
                    Console.WriteLine("Name is :" + nextR1["Name"]);
                }

                Console.WriteLine("--------NextRes-----------");
                nextR1.NextResult();
                while (nextR1.Read())
                {
                    Console.WriteLine("Dept Name: " + nextR1["DeptName"]);
                }
                nextR1.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                cn.Close();
            }
        }

        static List<Employee> GetAllEmployee()
        {
            List<Employee> lstEmp = new List<Employee>();
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                con.Open();

                SqlCommand readList = new SqlCommand();
                readList.Connection = con;
                readList.CommandType = CommandType.Text;
                readList.CommandText = "Select * from Employees";

                SqlDataReader data = readList.ExecuteReader();
                while (data.Read())
                {
                    Employee emp = new Employee()
                    {
                        EmpNo = Convert.ToInt32(data["EmpNo"]),
                        Name = data["Name"].ToString(),
                        Basic = Convert.ToDecimal(data["Basic"]),
                        DeptNo = Convert.ToInt32(data["DeptNo"])
                    };
                    lstEmp.Add(emp);
                }
                data.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                con.Close();
                Console.WriteLine("Closed....");
            }
            return lstEmp;
        }

        static Employee GetSingleEmployee()
        {
            Employee emp = null; ;
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=(localdb)\\ProjectModels;Initial Catalog=HydNov26;Integrated Security=True";

            try
            {
                con.Open();

                SqlCommand single = new SqlCommand();
                single.Connection = con;
                single.CommandType = CommandType.Text;
                single.CommandText = "Select * From Employees where EmpNo = 8";

                SqlDataReader dr = single.ExecuteReader();
                if (dr.Read())
                {
                    emp = new Employee
                    {
                        EmpNo = Convert.ToInt32(dr["EmpNo"]),
                        Name = dr["Name"].ToString(),
                        Basic = Convert.ToDecimal(dr["Basic"]),
                        DeptNo = Convert.ToInt32(dr["DeptNo"])
                    };
                }

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                con.Close();
                Console.WriteLine("Closed....");
            }
            return emp;
        }
    }
    public class Employee
    {
        public int EmpNo { get; set; }
        public string? Name { get; set; }
        public decimal Basic { get; set; }
        public int DeptNo { get; set; }
    }
}
