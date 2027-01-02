using System.Data.SqlClient;
using PulseHrms.Models;
using PulseHrms.Services.Interface;

namespace PulseHrms.Services
{
    public class EmployeeDocumentService : IEmployeeDocument
    {
        SqlConnection conn;

        IConfiguration config;

        public EmployeeDocumentService(IConfiguration configuration)
        {
            config = configuration;
            string constr = config.GetConnectionString("DbConnection");
            conn = new SqlConnection(constr);
        }

        public void UploadEmployeeDocument(EmployeeDocument d)
        {
            conn.Open();

            string q = "exec sp_FileUploads @Action='INSERT', @FileName=@FileName, @FilePath=@FilePath, @UserId=@UserId";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@FileName", d.FileName);
            cmd.Parameters.AddWithValue("@FilePath", d.FilePath);
            cmd.Parameters.AddWithValue("@UserId", d.UserId);

            cmd.ExecuteNonQuery();

            conn.Close();

        }

        public List<EmployeeDocument> GetEmployeeDocuments(int userId)
        {
            conn.Open();

            List<EmployeeDocument> list = new List<EmployeeDocument>();

            string q = "exec sp_FileUploads @Action= 'SELECT', @UserId=@UserId";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@UserId", userId);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int Id = Convert.ToInt32(rdr["Id"]);
                string FileName = rdr["FileName"].ToString();
                string FilePath = rdr["FilePath"].ToString();
                int UserId = Convert.ToInt32(rdr["UserId"]);

                EmployeeDocument d = new EmployeeDocument()
                {
                    Id = Id,
                    FileName = FileName,
                    FilePath = FilePath,
                    UserId = UserId
                };

                list.Add(d);
            }
            conn.Close();
            return list;
        }

        public EmployeeDocument GetEmployeeDocumentById(int id, int userId)
        {
            conn.Open();

            string q = "exec sp_FileUploads @Action='VIEW',@id=@id, @UserId=@UserId";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("UserId", userId);

            EmployeeDocument d = null;

            SqlDataReader rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {
                int Id = Convert.ToInt32(rdr["Id"]);
                string FileName = rdr["FileName"].ToString();
                string FilePath = rdr["FilePath"].ToString();
                int UserId = Convert.ToInt32(rdr["UserId"]);

                 d = new EmployeeDocument()
                {
                    Id = Id,
                    FileName = FileName,
                    FilePath = FilePath,
                    UserId = UserId
                };
            }
            conn.Close();
            return d;
        } 

        public void DeleteEmployeeDocument(int id, int userId)
        {
            conn.Open();

            string q = "exec sp_FileUploads @Action='DELETE', @id=@id, @UserId=@UserId";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@UserId", userId);

            cmd.ExecuteNonQuery();

            conn.Close();

         
        }
    }
}
