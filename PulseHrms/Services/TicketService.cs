using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Data;
using System.Data.SqlClient;

namespace PulseHrms.Services
{
    public class TicketService: ITicketService
    {
        IConfiguration configuration;

        public TicketService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        DataTable Run(string q)
        {
            DataTable dt = new DataTable();
            new SqlDataAdapter(q, configuration.GetConnectionString("DbConnection")).Fill(dt);
            return dt;
        }

        public List<TicketModel> FetchAll()
        {
            List<TicketModel> list = new List<TicketModel>();
            string q = "execute SP_GetTickets";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new TicketModel()
                {
                    TicketId = int.Parse(r["TicketId"].ToString()!),
                    TicketTitle = r["TicketTitle"].ToString()!,
                    EventCategory = r["EventCategory"].ToString()!,
                    Subject = r["Subject"].ToString()!,
                    TicketDescription = r["TicketDescription"].ToString(),
                    Priority = r["Priority"].ToString()!,
                    Status = r["Status"].ToString()!,
                    CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                    AssignedByName = r["AssignedByName"].ToString(),
                    AssignedToName = r["AssignedToName"].ToString(),
                    CommentsCount = int.Parse(r["CommentsCount"].ToString()!)
                });
            }

            return list;
        }

        public List<TicketOption> Options(string proc)
        {
            List<TicketOption> list = new List<TicketOption>();
            string q = $"execute {proc}";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new TicketOption()
                {
                    Id = int.Parse(r["Id"].ToString()!),
                    Name = r["Name"].ToString()!,
                    TicketCount = int.Parse(r["TicketCount"].ToString()!)
                });
            }

            return list;
        }

        public List<TicketReplyModel> Replies(int ticketId)
        {
            List<TicketReplyModel> list = new List<TicketReplyModel>();
            string q = $"execute SP_GetTicketReplies {ticketId}";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new TicketReplyModel()
                {
                    ReplyMessage = r["ReplyMessage"].ToString()!,
                    RepliedByName = r["RepliedByName"].ToString(),
                    RepliedAt = Convert.ToDateTime(r["RepliedAt"])
                });
            }

            return list;
        }

        public void AddTicket(TicketModel t, int userId)
        {
            string title = t.TicketTitle.Replace("'", "''");
            string category = t.EventCategory.Replace("'", "''");
            string subject = t.Subject.Replace("'", "''");
            string description = (t.TicketDescription ?? "").Replace("'", "''");
            string priority = t.Priority.Replace("'", "''");
            string status = t.Status.Replace("'", "''");

            string q = $"execute SP_AddTicket N'{title}', N'{category}', N'{subject}', {userId}, {t.AssignedTo}, N'{description}', N'{priority}', N'{status}'";
            Run(q);
        }

        public bool AddCategory(string name)
        {
            name = name.Replace("'", "''");
            string q = $"execute SP_AddCategory N'{name}'";
            string msg = Run(q).Rows[0][0].ToString()!;
            return msg == "1";
        }

        public void AddReply(int ticketId, string message, int userId)
        {
            message = message.Replace("'", "''");
            string q = $"execute SP_AddTicketReply {ticketId}, N'{message}', {userId}";
            Run(q);
        }

    }
}
