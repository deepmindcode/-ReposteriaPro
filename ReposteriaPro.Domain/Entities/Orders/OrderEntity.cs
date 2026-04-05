using ReposteriaPro.Domain.Enums;

namespace ReposteriaPro.Domain.Entities.Orders;

public class OrderEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ClientId { get; set; }
    public Guid? QuoteId { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime DeliveryDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
