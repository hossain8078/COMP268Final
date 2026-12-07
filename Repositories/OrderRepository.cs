using Microsoft.EntityFrameworkCore;
using WWI.WebAPI.Data;
using WWI.WebAPI.Models;
using WWI.WebAPI.Repositories.Interfaces;

namespace WWI.WebAPI.Repositories
{
    /// <summary>
    /// Data access for customer orders.
    ///     Uses the Entities: Order (Sales.Orders), OrderLine (Sales.OrderLines), Invoice (Sales.Invoices)
    /// Returns entities only; mapping to DTOs happens in the OrderService.
    /// </summary>
    public class OrderRepository : IOrderRepository
    {
        private readonly WideWorldContext _context;
        private readonly ILogger<OrderRepository> _logger;

        public OrderRepository(WideWorldContext context, ILogger<OrderRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Returns one page of a customer's orders, newest first, and the total number of matches.
        /// search matches the order number or the customer PO number exactly (US1, AC3).
        /// fromDate and toDate are inclusive (US1, AC4).
        /// </summary>
        public async Task<(List<Order> Orders, int TotalCount)> SearchCustomerOrdersAsync(
            int customerId, string? search, DateOnly? fromDate, DateOnly? toDate, int page, int pageSize)
        {
            // AC1: only this customer's orders
            IQueryable<Order> query = _context.Orders
                .AsNoTracking()
                .Where(o => o.CustomerId == customerId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();
                if (int.TryParse(term, out int orderNumber))
                {
                    query = query.Where(o => o.OrderId == orderNumber || o.CustomerPurchaseOrderNumber == term);
                }
                else
                {
                    query = query.Where(o => o.CustomerPurchaseOrderNumber == term);
                }
            }

            if (fromDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= toDate.Value);
            }

            int totalCount = await query.CountAsync();

            // AC2: newest first; OrderId breaks ties so paging is stable
            List<Order> orders = await query
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.OrderId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            _logger.LogInformation("Customer {CustomerId}: {Count} of {Total} orders returned for page {Page}",
                customerId, orders.Count, totalCount, page);

            return (orders, totalCount);
        }

        /// <summary>
        /// True when the customer has at least one order (used for US1, AC7).
        /// </summary>
        public async Task<bool> CustomerHasOrdersAsync(int customerId)
        {
            return await _context.Orders.AnyAsync(o => o.CustomerId == customerId);
        }

        /// <summary>
        /// Returns an order with its lines and invoices, only if it belongs to the customer (US2, AC8).
        /// </summary>
        public async Task<Order?> GetCustomerOrderWithDetailsAsync(int orderId, int customerId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderLines)
                .Include(o => o.Invoices)
                .FirstOrDefaultAsync(o => o.OrderId == orderId && o.CustomerId == customerId);
        }
    }
}
