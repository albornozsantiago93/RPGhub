namespace RPGHub.Common
{
    public class GetGameSessionModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public string Status { get; set; }
    }
}
