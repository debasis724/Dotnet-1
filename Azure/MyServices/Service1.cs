using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace MyServices
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in both code and config file together.
    public class Service1 : IService1
    {
        public List<Country> GetCountry()
        {
            List<Country> LC = new List<Country>();
            string conStr = "server = ASCINLAP61596\\SQLEXPRESS; Database = Country; Trusted_Connection = True; TrustServerCertificate = True;";
            SqlConnection con = new SqlConnection(conStr);
            SqlCommand cmd = new SqlCommand("select * from Country", con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Country c = new Country();
                c.Id = int.Parse(dr[0].ToString());
                c.Name = dr[1].ToString();
                LC.Add(c);
            }
            dr.Close();
            con.Close();
            return LC;
        }

        public string GetData(int value)
        {
            return string.Format("You entered: {0}", value);
        }

        public string GetResult(Student s)
        {
            double avg = (s.Marks1 + s.Marks2 + s.Marks3) / 3;
            if( avg > 35)
            {
                return "Pass";
            }
            else
            {
                return "Fail";
            }
        }
    }
}
