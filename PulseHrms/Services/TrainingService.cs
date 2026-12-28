using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace PulseHrms.Services
{
    public class TrainingService : ITrainingService
    {
        IConfiguration configuration;

        public TrainingService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        DataTable Run(string q)
        {
            DataTable dt = new DataTable();
            new SqlDataAdapter(q, configuration.GetConnectionString("DbConnection")).Fill(dt);
            return dt;
        }

        public List<TrainingModel> FetchAll()
        {
            List<TrainingModel> list = new List<TrainingModel>();
            string q = "execute sp_FetchTraining";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new TrainingModel()
                {
                    TrainingId = int.Parse(r["TrainingId"].ToString()!),
                    TrainerId = int.Parse(r["TrainerId"].ToString()!),
                    TrainingTypeId = int.Parse(r["TrainingTypeId"].ToString()!),
                    UserId = int.Parse(r["UserId"].ToString()!),
                    TrainingCost = Convert.ToDecimal(r["TrainingCost"]),
                    Description = r["Description"].ToString(),
                    Status = r["Status"].ToString()!,
                    StartDate = Convert.ToDateTime(r["StartDate"]),
                    EndDate = Convert.ToDateTime(r["EndDate"]),
                    TrainerName = r["TrainerName"].ToString(),
                    TrainingTypeName = r["TrainingTypeName"].ToString(),
                    EmployeeName = r["EmployeeName"].ToString(),
                    TrainerPicture = r["TrainerPicture"].ToString(),
                    EmployeePicture = r["EmployeePicture"].ToString()
                });
            }

            return list;
        }

        public bool Save(TrainingModel t, string user)
        {
            string cost = t.TrainingCost.ToString(CultureInfo.InvariantCulture);
            string description = (t.Description ?? "").Replace("'", "''");
            string status = t.Status.Replace("'", "''");
            string startDate = t.StartDate.ToString("yyyyMMdd");
            string endDate = t.EndDate.ToString("yyyyMMdd");
            user = user.Replace("'", "''");
            string q;

            if (t.TrainingId == 0)
            {
                q = $"execute sp_saveTraining {t.TrainerId}, {t.TrainingTypeId}, {t.UserId}, {cost}, N'{description}', N'{status}', '{startDate}', '{endDate}', N'{user}'";
            }
            else
            {
                q = $"execute sp_updateTraining {t.TrainingId}, {t.TrainerId}, {t.TrainingTypeId}, {t.UserId}, {cost}, N'{description}', N'{status}', '{startDate}', '{endDate}', N'{user}'";
            }

            string msg = Run(q).Rows[0][0].ToString()!;
            return msg == "1";
        }

        public bool Delete(int id)
        {
            string q = $"execute sp_deleteTraining {id}";
            string msg = Run(q).Rows[0][0].ToString()!;
            return msg == "1";
        }

        public List<LookupItem> Lookup(string proc)
        {
            List<LookupItem> list = new List<LookupItem>();
            string q = $"execute {proc}";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new LookupItem()
                {
                    Id = int.Parse(r["Id"].ToString()!),
                    Name = r["Name"].ToString()!
                });
            }

            return list;
        }
    }
}
