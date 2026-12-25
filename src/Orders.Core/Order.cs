namespace Orders.Core;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string CustomerName { get; set; } = "";
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TRY";
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public bool CanTransitionTo(OrderStatus next) => (Status, next) switch
{
    (OrderStatus.Pending, OrderStatus.Processing) => true,
    (OrderStatus.Processing, OrderStatus.Paid) => true,
    (OrderStatus.Processing, OrderStatus.Failed) => true,
    _ => false
};
}

public enum OrderStatus
{
    Pending,
    Processing,
    Paid,
    Failed
}