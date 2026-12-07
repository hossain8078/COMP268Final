using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WWI.WebAPI.Data.DTOs;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Controllers
{
    /// <summary>
    /// Customer Order Portal endpoints.
    /// There is no sign-in yet, so customerId stands in for the signed-in customer.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IOrderService service, ILogger<OrdersController> logger)
        {
            _orderService = service;
            _logger = logger;
        }

        /// <summary>
        /// US1: Lists a customer's orders, newest first, 20 per page.
        /// </summary>
        /// <param name="customerId">The signed-in customer (e.g. 1).</param>
        /// <param name="search">Exact order number or customer PO number.</param>
        /// <param name="fromDate">Earliest order date, inclusive (yyyy-MM-dd).</param>
        /// <param name="toDate">Latest order date, inclusive (yyyy-MM-dd).</param>
        /// <param name="page">Page number, starting at 1.</param>
        /// GET: api/orders?customerId=1&amp;search=&amp;fromDate=2016-01-01&amp;toDate=2016-05-31&amp;page=1
        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDTO<OrderSummaryDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResultDTO<OrderSummaryDTO>>> GetOrders(
            [FromQuery] int customerId,
            [FromQuery] string? search,
            [FromQuery] DateOnly? fromDate,
            [FromQuery] DateOnly? toDate,
            [FromQuery] int page = 1)
        {
            if (customerId <= 0)
            {
                return BadRequest("A valid customerId is required.");
            }

            // US1, AC4
            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
            {
                return BadRequest("Start date must be before end date");
            }

            PagedResultDTO<OrderSummaryDTO> result =
                await _orderService.GetCustomerOrdersAsync(customerId, search, fromDate, toDate, page);
            return Ok(result);
        }

        /// <summary>
        /// US2: Returns one order's details and delivery status.
        /// Returns 404 when the order belongs to another customer, so nothing is shown (AC8).
        /// </summary>
        /// GET: api/orders/73595?customerId=1
        [HttpGet("{orderId:int}")]
        [ProducesResponseType(typeof(OrderDetailsDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<OrderDetailsDTO>> GetOrderDetails(int orderId, [FromQuery] int customerId)
        {
            if (customerId <= 0)
            {
                return BadRequest("A valid customerId is required.");
            }

            OrderDetailsDTO? details = await _orderService.GetCustomerOrderDetailsAsync(orderId, customerId);
            if (details == null)
            {
                return NotFound("Order not found");
            }

            return Ok(details);
        }
    }
}
