using WWI.WebAPI.Models;

namespace WWI.WebAPI.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<(List<Order> Orders, int TotalCount)> SearchCustomerOrdersAsync(
            int customerId, string? search, DateOnly? fromDate, DateOnly? toDate, int page, int pageSize);

        Task<bool> CustomerHasOrdersAsync(int customerId);

        Task<Order?> GetCustomerOrderWithDetailsAsync(int orderId, int customerId);
    }
}
