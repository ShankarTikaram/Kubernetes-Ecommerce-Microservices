namespace Contracts;

public record OrderCreated(Guid OrderId, string Customer, DateTime CreatedAt);
