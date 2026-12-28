namespace PulseHrms.Models
{
    public class TicketHistoryModel
    {
        public int TicketId { get; set; }
        public string EntryType { get; set; } = "";
        public string Message { get; set; } = "";
        public string? Notes { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime EntryDate { get; set; }
    }
}
