using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Data;
using System.Data.SqlClient;

namespace PulseHrms.Services
{
    public class EventService : IEventService
    {
        IConfiguration configuration;

        public EventService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        DataTable Run(string q)
        {
            DataTable dt = new DataTable();
            new SqlDataAdapter(q, configuration.GetConnectionString("DbConnection")).Fill(dt);
            return dt;
        }

        public bool AddEvent(string title, DateTime eventDate, int eventTypeId)
        {
            title = title.Replace("'", "''");
            string q = $"execute sp_saveEvent N'{title}', '{eventDate:yyyyMMdd}', {eventTypeId}";
            Run(q);
            return true;
        }

        public void DeleteEvent(int id)
        {
            string q = $"execute sp_deleteEvent {id}";
            Run(q);
        }

        public List<EventListRow> FetchEventList()
        {
            List<EventListRow> list = new List<EventListRow>();
            string q = "execute sp_FetchEventList";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new EventListRow()
                {
                    Id = int.Parse(r["Id"].ToString()!),
                    Title = r["Title"].ToString()!,
                    Status = r["Status"].ToString()!,
                    EventDate = Convert.ToDateTime(r["EventDate"])
                });
            }

            return list;
        }

        public List<EventItem> FetchEvents()
        {
            List<EventItem> list = new List<EventItem>();
            string q = "execute sp_FetchEvent";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new EventItem()
                {
                    Title = r["Title"].ToString()!,
                    Date = Convert.ToDateTime(r["EventDate"]),
                    Type = r["EventTypeName"].ToString()!,
                    Color = r["Color"].ToString()!
                });
            }

            return list;
        }

        public List<EventTypeItem> FetchEventTypes()
        {
            List<EventTypeItem> list = new List<EventTypeItem>();
            string q = "execute sp_fetchEventtype";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new EventTypeItem()
                {
                    Id = int.Parse(r["Id"].ToString()!),
                    Name = r["Name"].ToString()!
                });
            }

            return list;
        }

    }
}
