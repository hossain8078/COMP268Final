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
    }
}
