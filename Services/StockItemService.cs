using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;

namespace WWI.WebAPI.Services
{
    //This services invoices the StockItem Repository which represents an item of stock, details like SKU, name, unit price, packaging, supplier, etc. 
    public class StockItemService : IStockItemService
    {
        private readonly IStockItemRepository _stockItemRepo;

        // FIX (Alamgir): logger type was ILogger<SupplierService>; it must match this class
        private readonly ILogger<StockItemService> _logger;

        public StockItemService(IStockItemRepository repo, ILogger<StockItemService> logger)
        {
            _stockItemRepo = repo;
            _logger = logger;

        }
    }
}
