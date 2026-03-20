//Copy data from "SqlServer" to "File"
using System;
using System.Data.SqlClient;
using System.Data;
using System.Diagnostics;
using System.IO;//File related classes comming from this system.Io namespaces

namespace SqlServerToFileExample
{
    class Program
    {
        static void Main()
        {
            //create directory if not exists
            if (Directory.Exists(@"D:\CSharp") == false)
            {
                Directory.CreateDirectory(@"D:\CSharp");
            }

            //create reference variables
            SqlConnection cn;
            SqlCommand cmd;
            SqlDataAdapter adp;
            DataSet ds;
            DataTable dt;
            DataRow drow;
            FileInfo finfo;
            FileStream fs;
            StreamWriter sw;

            //create objects
            cn = new SqlConnection();
            cmd = new SqlCommand();
            adp = new SqlDataAdapter();
            ds = new DataSet();
            finfo = new FileInfo(@"D:\CSharp\Employees.txt");

            //delete the file if already exists
            if (finfo.Exists == true)
                finfo.Delete();

            //create objects
            fs = new FileStream(@"D:\CSharp\Employees.txt", FileMode.Create, FileAccess.Write);
            sw = new StreamWriter(fs);

            //call properties
            cn.ConnectionString = "data source=DESKTOP-P2V677R; integrated security=yes; initial catalog=company";
            cmd.CommandText = "select * from Employees2";
            cmd.Connection = cn;
            adp.SelectCommand = cmd;

            //call methods
            adp.Fill(ds);

            //read data from dataset and assiging into datatable here
            dt = ds.Tables[0];//Tables[0] means reads the first table data in dataset.

            //read data from database record-by-record
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                //get values
                object obj1, obj2, obj3;
                drow = dt.Rows[i];
                obj1 = drow["EmpID"];
                obj2 = drow["EmpName"];
                obj3 = drow["Salary"];

                int eid = Convert.ToInt32(obj1);
                string ename = Convert.ToString(obj2);
                double sal = Convert.ToDouble(obj3);

                string msg = eid + "," + ename + "," + sal;

                //write data to the file
                sw.WriteLine(msg);
            }

            //close the file
            sw.Close();

            Console.WriteLine("Data has been written to the following file successfully.\nD:\\CSharp\\Employees.txt");

            //open the file in notepad
            Process.Start(@"C:\Windows\System32\notepad.exe", @"D:\CSharp\Employees.txt");

            Console.ReadKey();
        }
    }
}



