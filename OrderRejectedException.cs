namespace BookStoreApi.Data;

/// <summary>
/// Thrown when an order breaks a business rule (unknown book, not enough stock).
/// The transaction has already been rolled back when this is thrown.
/// </summary>
public class OrderRejectedException : Exception
{
    public OrderRejectedException(string message) : base(message) { }
}
