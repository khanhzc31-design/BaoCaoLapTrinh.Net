namespace ProjectName.DTO
{
    public class RepairDTO
    {
        public int Id { get; set; }
        public int IntakeId { get; set; }
        public int? TechnicianId { get; set; }
        public string RepairDescription { get; set; }
        public decimal LaborCost { get; set; }
        public decimal PartCost { get; set; }
        public string Status { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
