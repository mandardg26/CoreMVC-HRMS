using System.Data.SqlClient;
using PulseHrms.Services.Interface;
using PulseHrms.Models;

namespace PulseHrms.Services
{
    public class EmployeeDocNameService : IEmployeeDocName
    {
        SqlConnection conn;

        IConfiguration config;

        public EmployeeDocNameService(IConfiguration configuration)
        {
            config = configuration;
            string constr = config.GetConnectionString("DbConnection");
            conn = new SqlConnection(constr);
        }

        public bool AddEmployeeDocName(EmployeeDocName e)
        {
            conn.Open();
            string q = "exec sp_EmployeeDocNames @Action='INSERT', @DocName=@DocName";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@DocName", e.DocName);

            int row = cmd.ExecuteNonQuery();

            conn.Close();

            return row > 0;


        }

        public List<EmployeeDocName> GetEmployeeDocNames()
        {
            conn.Open();
            List<EmployeeDocName> list = new List<EmployeeDocName> ();

            string q = "exec sp_EmployeeDocNames @Action='SELECT'";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int Id = Convert.ToInt32(rdr["Id"]);
                string DocName = rdr["DocName"].ToString();

                EmployeeDocName e = new EmployeeDocName()
                {
                    Id = Id,
                    DocName = DocName
                };

                list.Add(e);
            }
            conn.Close();
            return list;
        }

        public EmployeeDocName GetEmployeeDocNameById(int id)
        {
            conn.Open();

            string q = "exec sp_EmployeeDocNames @Action='GETBYID' , @Id=@Id";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@Id", id);

            SqlDataReader rdr = cmd.ExecuteReader();

            EmployeeDocName e = null;

            if (rdr.Read())
            {
                e = new EmployeeDocName()
                {
                    Id = Convert.ToInt32(rdr["Id"]),
                    DocName = rdr["Docname"].ToString()
                };



            }
            conn.Close();
            return e;
        }

        public bool UpdateEmployeeDocName(EmployeeDocName e)
        {
            conn.Open();

            string q = "exec sp_EmployeeDocNames @Action='UPDATE' , @Id=@Id, @DocName=@DocName";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("Id", e.Id);
            cmd.Parameters.AddWithValue("DocName", e.DocName);

            int row = cmd.ExecuteNonQuery();
            conn.Close();

            return row > 0;

        }

        public bool DeleteEmployeeDocName(int id)
        {
            conn.Open();

            string q = "exec sp_EmployeeDocNames @Action='DELETE', @Id=@Id";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("Id", id);

            int row = cmd.ExecuteNonQuery();

            conn.Close();

            return row > 0;
        }

       
    }
}
