using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services
{
    /// <summary>
    /// Business logic for the Customer Order Portal.
    /// Calls the OrderRepository and maps Order entities to DTOs.
    /// </summary>
    public class OrderService : IOrderService
    {
        public const int PageSize = 20; // US1, AC6

        private readonly IOrderRepository _orderRepo;
        private readonly IStockItemRepository _stockItemRepo;
        private readonly ILogger<OrderService> _logger;

        // FIX (startup): _stockItemRepo was declared but never assigned. It is now injected through the constructor.
        public OrderService(IOrderRepository repo, IStockItemRepository stockItemRepo, ILogger<OrderService> logger)
        {
            _orderRepo = repo;
            _stockItemRepo = stockItemRepo;
            _logger = logger;
        }

        /// <summary>
        /// US1: one page of the customer's orders, with a message when the page is empty.
        /// </summary>
        public async Task<PagedResultDTO<OrderSummaryDTO>> GetCustomerOrdersAsync(
            int customerId, string? search, DateOnly? fromDate, DateOnly? toDate, int page)
        {
            if (page < 1)
            {
                page = 1;
            }

            var (orders, totalCount) = await _orderRepo.SearchCustomerOrdersAsync(
                customerId, search, fromDate, toDate, page, PageSize);

            var result = new PagedResultDTO<OrderSummaryDTO>
            {
                Items = orders.Select(MapToSummary).ToList(),
                Page = page,
                PageSize = PageSize,
                TotalCount = totalCount
            };

            if (totalCount == 0)
            {
                // AC7 when the customer has never ordered, otherwise AC5
                bool hasOrders = await _orderRepo.CustomerHasOrdersAsync(customerId);
                result.Message = hasOrders ? "No matching orders found" : "You have no orders yet";
            }

            return result;
        }

        /// <summary>
        /// US2: order details and delivery status. Returns null when the order does not exist
        /// or belongs to another customer (AC8), so the controller can return 404.
        /// </summary>
        public async Task<OrderDetailsDTO?> GetCustomerOrderDetailsAsync(int orderId, int customerId)
        {
            Order? order = await _orderRepo.GetCustomerOrderWithDetailsAsync(orderId, customerId);
            if (order == null)
            {
                _logger.LogWarning("Order {OrderId} not found for customer {CustomerId}", orderId, customerId);
                return null;
            }

            return MapToDetails(order, DateOnly.FromDateTime(DateTime.Today));
        }

        private static OrderSummaryDTO MapToSummary(Order order)
        {
            return new OrderSummaryDTO
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                CustomerPurchaseOrderNumber = order.CustomerPurchaseOrderNumber,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate
            };
        }

        /// <summary>
        /// Maps an order to its details DTO and works out the delivery status:
        ///   Received  - no picking time and no invoice (AC2)
        ///   Packed    - PickingCompletedWhen is set, no invoice (AC3)
        ///   Invoiced  - an invoice exists without ConfirmedDeliveryTime (AC4)
        ///   Delivered - the invoice has ConfirmedDeliveryTime (AC5)
        /// </summary>
        private static OrderDetailsDTO MapToDetails(Order order, DateOnly today)
        {
            // Credit notes reverse an invoice, so only a real invoice counts as dispatch
            Invoice? invoice = order.Invoices
                .Where(i => !i.IsCreditNote)
                .OrderBy(i => i.InvoiceDate)
                .FirstOrDefault();

            bool isPacked = order.PickingCompletedWhen.HasValue;
            bool isInvoiced = invoice != null;
            bool isDelivered = invoice?.ConfirmedDeliveryTime != null;

            string status;
            string statusMessage;
            if (isDelivered)
            {
                status = "Delivered";
                statusMessage = "Delivered";
            }
            else if (isInvoiced)
            {
                status = "Invoiced";
                statusMessage = "Invoiced, awaiting delivery confirmation";
            }
            else if (isPacked)
            {
                status = "Packed";
                statusMessage = "Packed and ready for dispatch";
            }
            else
            {
                status = "Received";
                statusMessage = "Order received";
            }

            List<OrderLineDTO> lines = order.OrderLines
                .OrderBy(l => l.OrderLineId)
                .Select(l => new OrderLineDTO
                {
                    StockItemId = l.StockItemId,
                    Description = l.Description,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice ?? 0m,
                    LineTotal = l.Quantity * (l.UnitPrice ?? 0m)
                })
                .ToList();

            return new OrderDetailsDTO
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                CustomerPurchaseOrderNumber = order.CustomerPurchaseOrderNumber,
                Status = status,
                StatusMessage = statusMessage,
                Steps = new List<OrderStatusStepDTO>
                {
                    new OrderStatusStepDTO { Name = "Received", IsComplete = true },
                    new OrderStatusStepDTO { Name = "Packed", IsComplete = isPacked || isInvoiced },
                    new OrderStatusStepDTO { Name = "Invoiced", IsComplete = isInvoiced },
                    new OrderStatusStepDTO { Name = "Delivered", IsComplete = isDelivered }
                },
                IsDelayed = !isDelivered && order.ExpectedDeliveryDate < today, // AC7
                PickingCompletedWhen = order.PickingCompletedWhen,
                InvoiceDate = invoice?.InvoiceDate,
                ConfirmedDeliveryTime = invoice?.ConfirmedDeliveryTime,
                ConfirmedReceivedBy = invoice?.ConfirmedReceivedBy,
                Lines = lines,
                OrderTotal = lines.Sum(l => l.LineTotal)
            };
        }
    }
}
