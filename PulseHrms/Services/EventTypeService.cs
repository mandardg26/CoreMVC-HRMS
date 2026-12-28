using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Data;
using System.Data.SqlClient;

namespace PulseHrms.Services
{
    public class EventTypeService : IEventTypeService
    {

        IConfiguration configuration;

        public EventTypeService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        DataTable Run(string q)
        {
            DataTable dt = new DataTable();
            new SqlDataAdapter(q, configuration.GetConnectionString("DbConnection")).Fill(dt);
            return dt;
        }

        public List<EventTypeRow> GetAll()
        {
            List<EventTypeRow> list = new List<EventTypeRow>();
            string q = "execute sp_fetchEventtype";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new EventTypeRow()
                {
                    Id = int.Parse(r["Id"].ToString()!),
                    Name = r["Name"].ToString()!,
                    Color = r["Color"].ToString()!
                });
            }

            return list;
        }

        public bool Add(string name, string color)
        {
            name = name.Replace("'", "''");
            color = color.Replace("'", "''");
            string q = $"execute sp_insertEventtype N'{name}', '{color}'";
            string msg = Run(q).Rows[0][0].ToString()!;
            return msg == "1";
        }

        public bool Delete(int id)
        {
            string q = $"execute sp_deleteEventtype {id}";
            string msg = Run(q).Rows[0][0].ToString()!;
            return msg == "1";
        }
    }
}
