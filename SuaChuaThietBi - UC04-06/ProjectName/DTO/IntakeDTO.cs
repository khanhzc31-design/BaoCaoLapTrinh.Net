namespace ProjectName.DTO
{
    public class IntakeDTO
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int DeviceId { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string InitialCondition { get; set; }
        public string Status { get; set; }
    }
}
