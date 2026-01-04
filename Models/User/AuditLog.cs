namespace DomiCommerce.API.Models
{
    public class AuditLog
    {
        public Guid AuditLogId { get; set; }

        public string ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public string Action { get; set; }

        public string EntityName { get; set; }
        public Guid EntityId { get; set; }

        public string? Changes { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}