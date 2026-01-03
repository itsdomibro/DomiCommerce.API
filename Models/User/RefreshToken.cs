using DomiCommerce.API.Models.User;

public class RefreshToken
{
    public Guid RefreshTokenId { get; set; }

    public string UserId { get; set; }
    public ApplicationUser User { get; set; }

    public string Token { get; set; }
    public DateTime ExpiresAt { get; set; }

    public string? CreatedByIp { get; set; }
    public DateTime CreatedAt { get; set; }

    public string? RevokedByIp { get; set; }
    public DateTime? RevokedAt { get; set; }

    public bool IsRevoked => RevokedAt != null;
}