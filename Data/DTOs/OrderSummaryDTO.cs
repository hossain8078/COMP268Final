namespace WWI.WebAPI.Data.DTOs
{
    /// <summary>
    /// One row in the customer's order list (US1, AC2).
    /// Maps from Sales.Orders.
    /// </summary>
    public class OrderSummaryDTO
    {
        public int OrderId { get; set; }
        public DateOnly OrderDate { get; set; }
        public string? CustomerPurchaseOrderNumber { get; set; }
        public DateOnly ExpectedDeliveryDate { get; set; }
    }
}
