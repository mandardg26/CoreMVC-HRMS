using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Data.SqlClient;

namespace PulseHrms.Services
{
    public class AdminDocumentService :IAdminDocument
    {
        SqlConnection conn;

        IConfiguration config;
        public AdminDocumentService(IConfiguration configuration)
        {
            config = configuration;

            string constr = config.GetConnectionString("DbConnection");

            conn = new SqlConnection(constr);
        }

        public bool UploadAdminDocument(AdminDocument d)
        {
            conn.Open();

            string q = "exec InsertAdminDocument @Email=@Email, @DocName=@DocName, @DocFile=@DocFile";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@Email", d.Email);
            cmd.Parameters.AddWithValue("@DocName", d.DocName);
            cmd.Parameters.AddWithValue("@DocFile", d.DocFile);

            int row = cmd.ExecuteNonQuery();

            conn.Close();

            return row > 0;
        }


        public List<string> GetEmployeeEmails()
        {
            conn.Open();

            List<string> emails = new List<string>();
            string q = "exec sp_GetEmployeeEmails";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                string email = rdr["Email"].ToString();

                emails.Add(email);
            }

            conn.Close();
            return emails;
        }

        public List<AdminDocument> GetAdminDocuments()
        {
            conn.Open();

            List<AdminDocument> list = new List<AdminDocument>();

            string q = "exec sp_AdminDocument @Action='SELECT'";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int AdminDocId = Convert.ToInt32(rdr["AdminDocId"]);
                string Email = rdr["Email"].ToString();
                string DocName = rdr["DocName"].ToString();
                string DocFile = rdr["DocFile"].ToString();

                AdminDocument d = new AdminDocument()
                {
                    AdminDocId= AdminDocId,
                    Email = Email,
                    DocName = DocName,
                    DocFile = DocFile
                };

                list.Add(d);
            };

            conn.Close();
            return list;


        }

        public AdminDocument GetAdminDocumentById(int id)
        {
            conn.Open();

            string q = "exec sp_AdminDocument @Action='GETBYID', @AdminDocId=@AdminDocId";
            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@AdminDocId", id);

            SqlDataReader rdr = cmd.ExecuteReader();

            AdminDocument d = null;
            if (rdr.Read())
            {
                d = new AdminDocument()
                {
                    AdminDocId = Convert.ToInt32(rdr["AdminDocId"]),
                    Email = rdr["Email"].ToString(),
                    DocName = rdr["DocName"].ToString(),
                    DocFile = rdr["DocFile"].ToString()
                };


            }
            conn.Close() ;
            return d;
        }

        public bool DeleteAdminDocument(int id)
        {
            conn.Open();

            string q = "exec sp_AdminDocument @Action='DELETE',@AdminDocId=@AdminDocId";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@AdminDocId", id);

            int row = cmd.ExecuteNonQuery();

            conn.Close();

            return row > 0;

        }

        public List<AdminDocument> GetReceivedDocuments(int userId)
        {
            conn.Open();

            List<AdminDocument> list = new List<AdminDocument>();

            string q = "exec sp_AdminDocument @Action='RECEIVED', @UserId=@UserId";

            SqlCommand cmd = new SqlCommand(q, conn);

            cmd.Parameters.AddWithValue("@UserId", userId);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int AdminDocId = Convert.ToInt32(rdr["AdminDocId"]);
                string Email = rdr["Email"].ToString();
                string DocName = rdr["DocName"].ToString();
                string DocFile = rdr["DocFile"].ToString();

                AdminDocument d = new AdminDocument()
                {
                    AdminDocId = AdminDocId,
                    Email = Email,
                    DocName = DocName,
                    DocFile = DocFile
                };

                list.Add(d);
            }

            conn.Close();
            return list;
        }


    }
}
