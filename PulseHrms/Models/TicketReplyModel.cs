namespace PulseHrms.Models
{
    public class TicketReplyModel
    {
        public string ReplyMessage { get; set; } = "";
        public string? RepliedByName { get; set; }
        public DateTime RepliedAt { get; set; }
    }
}
