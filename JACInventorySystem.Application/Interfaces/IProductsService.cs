using JACInventorySystem.Application.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JACInventorySystem.Application.Interfaces
{
    public interface IProductsService
    {
        Task<IEnumerable<ProductInventoryDto>> GetAll();
        Task<ProductInventoryDto?> GetById(int id);
        Task<ProductInventoryDto?> Add(ProductInventoryDto productDto);
        Task<ProductInventoryDto?> Update(ProductInventoryDto productDto);
        Task<bool> Delete(int id);

        Task<bool> ReduceStock(int productId, int quantity);
        Task<bool> ValidateStock(int productId, int quantity);
        Task<OrderDto?> PlaceOrder(OrderDto orderDto);
        Task<IEnumerable<OrderDto>> GetOrders();

        Task<decimal> GetInventoryValueAsync();
        Task<int> GetStockAvailableAsync();
        Task<int> GetDaysSinceLastStockCheckAsync();
        Task<int> GetLowStockItemsAsync();
        Task<int> GetAllItemGroupsAsync();
        Task<int> GetAllItemsAsync();
        Task<(List<string> Names, List<int> Sales)> GetTopSellingItemsAsync(int take = 5);
        Task<(List<string> Names, List<int> Counts)> GetActiveItemsAsync(int take = 5);
        Task<int> GetOutOfStockProductsAsync();
        Task<int> GetOrdersTodayAsync();
        Task<decimal> GetSalesGrowthPercentAsync();
        Task<List<decimal>> GetMonthlySalesAsync(int months = 12);
    }
}