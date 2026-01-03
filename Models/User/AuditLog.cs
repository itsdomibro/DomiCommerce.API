namespace DomiCommerce.API.Models.User
{
    public class AuditLog
    {
        public Guid LogId { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public string Action { get; set; }

        public string EntityName { get; set; }
        public Guid EntityId { get; set; }

        public string? Changes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}