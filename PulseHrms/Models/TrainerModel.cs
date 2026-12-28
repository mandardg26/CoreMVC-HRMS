namespace PulseHrms.Models
{
    public class TrainerModel
    {
        public int TrainerId { get; set; }
        public string FirstName { get; set; } = "";
        public string? LastName { get; set; }
        public string? Role { get; set; }
        public string Email { get; set; } = "";
        public string? Phone { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; } = "Active";
        public string? ProfilePicture { get; set; }

        public string FullName => (FirstName + " " + LastName).Trim();
    }
}
