using WWI.WebAPI.Data.DTOs;

namespace WWI.WebAPI.Services.Interfaces
{
    public interface IOrderService
    {
        Task<PagedResultDTO<OrderSummaryDTO>> GetCustomerOrdersAsync(
            int customerId, string? search, DateOnly? fromDate, DateOnly? toDate, int page);

        Task<OrderDetailsDTO?> GetCustomerOrderDetailsAsync(int orderId, int customerId);
    }
}
