using PulseHrms.Services.Interface;
using System.Data.SqlClient;
using PulseHrms.Models;
using System.Reflection.Metadata;

namespace PulseHrms.Services
{
    public class AdminDocNameService : IAdminDocName
    {
        SqlConnection conn;

        IConfiguration config;

        public AdminDocNameService(IConfiguration configuration)
        {
            config = configuration;

            string constr = config.GetConnectionString("DbConnection");

            conn = new SqlConnection(constr);

        }

        public bool AddAdminDocName(AdminDocName d)
        {
            conn.Open();

            string q = "exec sp_AdminDocNames @Action='INSERT' , @DocName=@Name";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@Name", d.DocName);

            int rows= cmd.ExecuteNonQuery();

            conn.Close();

            return rows > 0;
        }

        public List<AdminDocName> GetAdminDocNames()
        {
            conn.Open();

            List<AdminDocName> list = new List<AdminDocName>();

            string q = "exec sp_AdminDocNames @Action='SELECT'";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int Id = Convert.ToInt32(rdr["Id"]);
                string DocName = rdr["DocName"].ToString();

                AdminDocName d = new AdminDocName()
                {
                    Id = Id,
                    DocName = DocName
                };

                list.Add(d);
            }
            conn.Close();
            return list;
        }

        public AdminDocName GetAdminDocNameById(int id)
        {
            conn.Open();

            string q = "exec sp_AdminDocNames @Action='GETBYID',@Id=@Id";
            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("Id", id);
            SqlDataReader rdr = cmd.ExecuteReader();

            AdminDocName d = null;

            if (rdr.Read())
            {
                 d = new AdminDocName()
                {
                    Id = Convert.ToInt32(rdr["Id"]),
                    DocName = rdr["Docname"].ToString()
                };

                

            }
            return d;
        }


        public bool UpdateAdminDocName(AdminDocName d)
        {
            conn.Open();

            string q = "exec sp_AdminDocNames @Action='UPDATE',@DocName=@Name, @Id=@Id";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@Id", d.Id);
            cmd.Parameters.AddWithValue("@Name", d.DocName);

            int rows = cmd.ExecuteNonQuery();

            conn.Close();

            return rows > 0;
        }


        public bool DeleteAdminDocName(int id)
        {
            conn.Open();
            string q = "exec sp_AdminDocNames @Action= 'DELETE', @Id=@Id";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@Id", id);

            int row = cmd.ExecuteNonQuery();
            conn.Close();
            return row > 0;
        }


    }


}
