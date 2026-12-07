namespace WWI.WebAPI.Data.DTOs
{
    /// <summary>
    /// One item on an order (US2, AC1). Maps from Sales.OrderLines.
    /// </summary>
    public class OrderLineDTO
    {
        public int StockItemId { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
