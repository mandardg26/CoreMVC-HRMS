namespace PulseHrms.Models
{
    public class TrainingModel
    {
        public int TrainingId { get; set; }
        public int TrainerId { get; set; }
        public int TrainingTypeId { get; set; }
        public int UserId { get; set; }
        public decimal TrainingCost { get; set; }
        public string? Description { get; set; }
        public string Status { get; set; } = "Active";
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today;

      
        public string? TrainerName { get; set; }
        public string? TrainingTypeName { get; set; }
        public string? EmployeeName { get; set; }
        public string? TrainerPicture { get; set; }
        public string? EmployeePicture { get; set; }
    }
}
