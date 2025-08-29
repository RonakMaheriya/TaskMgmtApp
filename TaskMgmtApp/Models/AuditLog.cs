namespace TaskMgmtApp.Models
{
    public class AuditLog
    {
        //public int Id { get; set; }
        //public string EntityName { get; set; } = null!;
        //public string EntityId { get; set; } = null!;
        //public string Action { get; set; } = null!; // Created/Updated/Deleted
        //public string? PerformedBy { get; set; }
        //public DateTime PerformedAt { get; set; }
        //public string? Changes { get; set; } // optional JSON/text of changes

        public int Id { get; set; }
        public string Action { get; set; } = null!;
        public int TaskItemId { get; set; }
        public string UserId { get; set; } = null!;
        public DateTime Timestamp { get; set; }
    }
}
