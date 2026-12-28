using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Data;
using System.Data.SqlClient;

namespace PulseHrms.Services
{
    public class TrainingTypeService : ITrainingTypeService
    {
        IConfiguration configuration;

        public TrainingTypeService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        DataTable Run(string q)
        {
            DataTable dt = new DataTable();
            new SqlDataAdapter(q, configuration.GetConnectionString("DbConnection")).Fill(dt);
            return dt;
        }

        public List<TrainingTypeModel> FetchAll()
        {
            List<TrainingTypeModel> list = new List<TrainingTypeModel>();
            string q = "execute sp_FetchTrainingType";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new TrainingTypeModel()
                {
                    TrainingTypeId = int.Parse(r["TrainingTypeId"].ToString()!),
                    TrainingTypeName = r["TrainingTypeName"].ToString()!,
                    Description = r["Description"].ToString(),
                    Status = r["Status"].ToString()!
                });
            }

            return list;
        }

        public bool Save(TrainingTypeModel t)
        {
            string name = t.TrainingTypeName.Replace("'", "''");
            string description = (t.Description ?? "").Replace("'", "''");
            string status = t.Status.Replace("'", "''");
            string q;

            if (t.TrainingTypeId == 0)
            {
                q = $"execute sp_SaveTrainingType N'{name}', N'{description}', N'{status}'";
            }
            else
            {
                q = $"execute sp_UpdateTrainingType {t.TrainingTypeId}, N'{name}', N'{description}', N'{status}'";
            }

            string msg = Run(q).Rows[0][0].ToString()!;
            return msg == "1";
        }

        public bool Delete(int id)
        {
            string q = $"execute sp_DeleteTrainingType {id}";
            string msg = Run(q).Rows[0][0].ToString()!;
            return msg == "1";
        }
    }
}
