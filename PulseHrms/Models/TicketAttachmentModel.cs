namespace PulseHrms.Models
{
    public class TicketAttachmentModel
    {
        public int TicketId { get; set; }
        public string FileName { get; set; } = "";
        public string FilePath { get; set; } = "";
    }
}
