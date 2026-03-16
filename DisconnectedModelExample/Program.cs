using System;
using System.Data.SqlClient;
using System.Data;

namespace DisconnectedModelExample
{
    class Program
    {
        static void Main()
        {
            /* create objects in single line is good way */
            /*because it reduces the no of lines of code*/
            SqlConnection cn = new SqlConnection();
            SqlCommand cmd = new SqlCommand();
            SqlDataAdapter adp = new SqlDataAdapter();
            DataSet ds = new DataSet();//Tempory memory location

            /* call properties */
            cn.ConnectionString = "Data Source=DESKTOP-O0R2CLM\\SQLEXPRESS;User ID=Bala0209Hari;Password=Haribabu*999; initial catalog=dev";
            cmd.CommandText = "select * from Employee";
            cmd.Connection = cn;
            adp.SelectCommand = cmd;

            /* call methods */
            adp.Fill(ds);
            DataTable dt = ds.Tables[0];
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow drow = dt.Rows[i];

                object obj1, obj2, obj3;
                obj1 = drow["EmpID"];
                obj2 = drow["FirstName"];

                int eid;
                string ename;

                eid = Convert.ToInt32(obj1);
                ename = Convert.ToString(obj2);

                Console.WriteLine(eid + ", " + ename );
            }

            foreach (DataRow drow1 in dt.Rows)
            {
                Console.WriteLine(drow1["firstname"] + ", " + drow1["Empid"] );

            }

            Console.ReadKey();
        }
    }
}

