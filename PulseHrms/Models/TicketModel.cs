namespace PulseHrms.Models
{
    public class TicketModel
    {
        public int TicketId { get; set; }
        public string TicketTitle { get; set; } = "";
        public string EventCategory { get; set; } = "";
        public string Subject { get; set; } = "";
        public string? TicketDescription { get; set; }
        public int AssignedTo { get; set; }
        public string Priority { get; set; } = "Low";
        public string Status { get; set; } = "Open";
        public DateTime CreatedAt { get; set; }

       
        public string? AssignedByName { get; set; }
        public string? AssignedToName { get; set; }
        public int CommentsCount { get; set; }
        public int AssignedBy { get; set; }

    }
}
