namespace PharmacyBridge.Models;

/// <summary>The pharmacy owner's login on this service. One account; no other roles.</summary>
public class OwnerAccount
{
    public int Id { get; set; }

    public string UserName { get; set; } = string.Empty;

    /// <summary>PBKDF2 hash with its salt and iteration count, never the password itself.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAtUtc { get; set; }
}

/// <summary>A signed-in owner. The cookie carries a random token; only its hash is stored here.</summary>
public class OwnerSession
{
    public int Id { get; set; }

    public string TokenHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? RevokedAtUtc { get; set; }
}
