using PulseHrms.Models;
using PulseHrms.Services.Interface;
using System.Data;
using System.Data.SqlClient;

namespace PulseHrms.Services
{
    public class EmployeeTicketService : IEmployeeTicketService
    {
        IConfiguration configuration;

        public EmployeeTicketService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        DataTable Run(string q)
        {
            DataTable dt = new DataTable();
            new SqlDataAdapter(q, configuration.GetConnectionString("DbConnection")).Fill(dt);
            return dt;
        }
        public List<TicketAttachmentModel> Attachments(int userId)
        {
            List<TicketAttachmentModel> list = new List<TicketAttachmentModel>();
            string q = $"execute SP_GetEmployeeTicketAttachments {userId}";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new TicketAttachmentModel()
                {
                    TicketId = int.Parse(r["TicketId"].ToString()!),
                    FileName = r["FileName"].ToString()!,
                    FilePath = r["FilePath"].ToString()!
                });
            }
            return list;

        }

        public void ChangeStatus(int ticketId, int userId, string command)
        {
            command = command.Replace("'", "''");
            string q = $"execute SP_ChangeTicketStatus {ticketId}, {userId}, N'{command}'";
            Run(q);
        }

        public List<EmployeeTicketModel> FetchMine(int userId)
        {
            List<EmployeeTicketModel> list = new List<EmployeeTicketModel>();
            string q = $"execute SP_GetEmployeeTickets {userId}";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new EmployeeTicketModel()
                {
                    TicketId = int.Parse(r["TicketId"].ToString()!),
                    Subject = r["Subject"].ToString()!,
                    TicketDescription = r["TicketDescription"].ToString(),
                    Priority = r["Priority"].ToString()!,
                    Status = r["Status"].ToString()!,
                    AssignedBy = int.Parse(r["AssignedBy"].ToString()!),
                    AssignedTo = int.Parse(r["AssignedTo"].ToString()!),
                    AssignedByName = r["AssignedByName"].ToString(),
                    AssignedToName = r["AssignedToName"].ToString(),
                    CreatedAt = Convert.ToDateTime(r["CreatedAt"]),
                    AssignedDate = r["AssignedDate"] as DateTime?,
                    StartedDate = r["StartedDate"] as DateTime?,
                    ResolvedDate = r["ResolvedDate"] as DateTime?,
                    ClosedDate = r["ClosedDate"] as DateTime?
                });
            }
            return list;

        }

        public List<TicketHistoryModel> History(int userId)
        {
            List<TicketHistoryModel> list = new List<TicketHistoryModel>();
            string q = $"execute SP_GetEmployeeTicketHistory {userId}";

            foreach (DataRow r in Run(q).Rows)
            {
                list.Add(new TicketHistoryModel()
                {
                    TicketId = int.Parse(r["TicketId"].ToString()!),
                    EntryType = r["EntryType"].ToString()!,
                    Message = r["ReplyMessage"].ToString()!,
                    Notes = r["Notes"].ToString(),
                    EmployeeName = r["EmployeeName"].ToString(),
                    EntryDate = Convert.ToDateTime(r["RepliedAt"])
                });
            }
            return list;
        }

        public void Raise(TicketModel t, int userId, string fileName, string filePath)
        {
            string subject = t.Subject.Replace("'", "''");
            string description = (t.TicketDescription ?? "").Replace("'", "''");
            string priority = t.Priority.Replace("'", "''");
            fileName = fileName.Replace("'", "''");

            string q = $"execute SP_RaiseTicket N'{subject}', N'{description}', N'{priority}', {userId}, {t.AssignedTo}, N'{fileName}', N'{filePath}'";
            Run(q);
        }

        public void Resolve(int ticketId, int userId, string solution, string notes)
        {
            solution = solution.Replace("'", "''");
            notes = notes.Replace("'", "''");
            string q = $"execute SP_ResolveTicket {ticketId}, {userId}, N'{solution}', N'{notes}'";
            Run(q);
        }
    }
}
