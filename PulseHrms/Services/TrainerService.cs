using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Data;
using System.Data.SqlClient;

namespace PulseHrms.Services
{
    public class TrainerService : ITrainerService
    {
        IConfiguration configuration;

        public TrainerService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        DataTable Run(string q)
        {
            DataTable dt = new DataTable();
            new SqlDataAdapter(q, configuration.GetConnectionString("DbConnection")).Fill(dt);
            return dt;
        }

        public List<TrainerModel> FetchAll()
        {
            List<TrainerModel> list = new List<TrainerModel>();
            string q = "execute sp_FetchTrainer";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new TrainerModel()
                {
                    TrainerId = int.Parse(r["TrainerId"].ToString()!),
                    FirstName = r["FirstName"].ToString()!,
                    LastName = r["LastName"].ToString(),
                    Role = r["Role"].ToString(),
                    Email = r["Email"].ToString()!,
                    Phone = r["Phone"].ToString(),
                    Description = r["Description"].ToString(),
                    Status = r["Status"].ToString()!,
                    ProfilePicture = r["ProfilePicture"].ToString()
                });
            }

            return list;
        }

        public bool Save(TrainerModel t)
        {
            string firstName = t.FirstName.Replace("'", "''");
            string lastName = (t.LastName ?? "").Replace("'", "''");
            string role = (t.Role ?? "").Replace("'", "''");
            string email = t.Email.Replace("'", "''");
            string phone = (t.Phone ?? "").Replace("'", "''");
            string description = (t.Description ?? "").Replace("'", "''");
            string status = t.Status.Replace("'", "''");
            string picture = (t.ProfilePicture ?? "").Replace("'", "''");

            string q = $"execute sp_SaveTrainer N'{firstName}', N'{lastName}', N'{role}', N'{email}', N'{phone}', N'{description}', N'{status}', N'{picture}'";
            string msg = Run(q).Rows[0][0].ToString()!;
            return msg == "1";
        }

        public bool Update(TrainerModel t)
        {
            string firstName = t.FirstName.Replace("'", "''");
            string lastName = (t.LastName ?? "").Replace("'", "''");
            string role = (t.Role ?? "").Replace("'", "''");
            string email = t.Email.Replace("'", "''");
            string phone = (t.Phone ?? "").Replace("'", "''");
            string description = (t.Description ?? "").Replace("'", "''");
            string status = t.Status.Replace("'", "''");
            string picture = (t.ProfilePicture ?? "").Replace("'", "''");

            string q = $"execute sp_UpdateTrainer {t.TrainerId}, N'{firstName}', N'{lastName}', N'{role}', N'{email}', N'{phone}', N'{description}', N'{status}', N'{picture}'";
            string msg = Run(q).Rows[0][0].ToString()!;
            return msg == "1";
        }

        public bool Delete(int id)
        {
            string q = $"execute sp_DeleteTrainer {id}";
            string msg = Run(q).Rows[0][0].ToString()!;
            return msg == "1";
        }
    }
}
