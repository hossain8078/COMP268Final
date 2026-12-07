namespace WWI.WebAPI.Data.DTOs
{
    /// <summary>
    /// Full details and delivery status of one order (US2).
    /// Maps from Sales.Orders, Sales.OrderLines and Sales.Invoices.
    /// </summary>
    public class OrderDetailsDTO
    {
        public int OrderId { get; set; }
        public DateOnly OrderDate { get; set; }
        public DateOnly ExpectedDeliveryDate { get; set; }
        public string? CustomerPurchaseOrderNumber { get; set; }

        /// <summary>Received, Packed, Invoiced or Delivered (US2, AC2 to AC5).</summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>Customer-friendly text for the status, e.g. "Packed and ready for dispatch".</summary>
        public string StatusMessage { get; set; } = string.Empty;

        /// <summary>The four tracker steps and whether each is complete (US2, AC6).</summary>
        public List<OrderStatusStepDTO> Steps { get; set; } = new List<OrderStatusStepDTO>();

        /// <summary>True when not delivered and the expected delivery date has passed (US2, AC7).</summary>
        public bool IsDelayed { get; set; }

        public DateTime? PickingCompletedWhen { get; set; }
        public DateOnly? InvoiceDate { get; set; }
        public DateTime? ConfirmedDeliveryTime { get; set; }
        public string? ConfirmedReceivedBy { get; set; }

        public List<OrderLineDTO> Lines { get; set; } = new List<OrderLineDTO>();
        public decimal OrderTotal { get; set; }
    }

    /// <summary>
    /// One step of the four-step delivery tracker.
    /// </summary>
    public class OrderStatusStepDTO
    {
        public string Name { get; set; } = string.Empty;
        public bool IsComplete { get; set; }
    }
}
