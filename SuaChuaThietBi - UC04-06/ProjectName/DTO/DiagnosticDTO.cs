namespace ProjectName.DTO
{
    public class DiagnosticDTO
    {
        public int Id { get; set; }
        public int IntakeId { get; set; }
        public int? TechnicianId { get; set; }
        public string FaultDescription { get; set; }
        public string Cause { get; set; }
        public string ProposedSolution { get; set; }
        public DateTime DiagnosticDate { get; set; }
    }
}
