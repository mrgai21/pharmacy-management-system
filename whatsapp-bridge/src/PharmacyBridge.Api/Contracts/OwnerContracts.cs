using System.ComponentModel.DataAnnotations;

namespace PharmacyBridge.Contracts;

/// <summary>Sets or rotates the owner's login. Called by the pharmacy system with the API key.</summary>
public sealed class OwnerPasswordRequest
{
    [Required]
    [MinLength(3)]
    [MaxLength(80)]
    public string UserName { get; set; } = "owner";

    [Required]
    [MinLength(10)]
    [MaxLength(200)]
    public string Password { get; set; } = string.Empty;
}
