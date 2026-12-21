using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Data.SqlClient;

namespace PulseHrms.Services
{
    public class Service : IserviceInterface
    {
        SqlConnection conn;

        IConfiguration config;

        public Service()
        {
        }

        public Service(IConfiguration configuration)
        {
            config = configuration;
           string  sql = config.GetConnectionString("DbConnection");

            conn = new SqlConnection(sql);

            conn.Open();

        }


        //public SqlConnection GetConnection()
        //{
        //    string sql = config.GetConnectionString("DbConnection");

        //    conn = new SqlConnection(sql);

        //    return conn;
        //}

        public UserModel UsLogin(UserModel u)
        {
            string q = $"exec SP_UserLoginProc '{u.Email}','{u.PasswordHash}' ";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                int id = int.Parse(r["UserId"].ToString());
                string Email = r["Email"].ToString();
                string role = r["RoleName"].ToString();

                var user = new UserModel()
                {
                    UserId = id,
                    Email = Email,
                    RoleName = role,
                };

                if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["RoleName"].Equals("Admin"))
                {
                    return user;
                }

                if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["RoleName"].Equals("Employee"))
                {
                    return user;
                }

                if (r["Email"].Equals(u.Email) && r["PasswordHash"].Equals(u.PasswordHash) && r["RoleName"].Equals("Manager"))
                {
                    return user;
                }
            }

            return null;
        }
    }   


 }

