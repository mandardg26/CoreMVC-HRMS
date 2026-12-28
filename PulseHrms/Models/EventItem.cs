namespace PulseHrms.Models
{
    public class EventItem
    {

        public string Title { get; set; } = "";
        public DateTime Date { get; set; }
        public string Type { get; set; } = "";
        public string Color { get; set; } = "";
    }

    public class EventTypeItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class EventTypeRow
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Color { get; set; } = "";
    }

    public class EventListRow
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime EventDate { get; set; }
    }

    public class AddEventRequest
    {
        public string Title { get; set; } = "";
        public string Date { get; set; } = "";
        public int TypeId { get; set; }
    }
}

