namespace PulseHrms.Models
{
    public class EmployeeTicketModel : TicketModel
    {
        public DateTime? AssignedDate { get; set; }
        public DateTime? StartedDate { get; set; }
        public DateTime? ResolvedDate { get; set; }
        public DateTime? ClosedDate { get; set; }
    }
}
