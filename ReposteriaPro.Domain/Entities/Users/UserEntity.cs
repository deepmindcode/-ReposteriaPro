using ReposteriaPro.Domain.Enums;

namespace ReposteriaPro.Domain.Entities.Users;

public class UserEntity
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public Guid? TenantId { get; set; }
    public Guid? LeaderId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}