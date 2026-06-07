using ECommerceAPI.DAL.Entities;
using ECommerceAPI.DAL.Repositories.Interfaces;

namespace ECommerceAPI.DAL.Repositories.Interfaces;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId);
    Task<Order?> GetOrderWithDetailsAsync(int orderId, string userId);
}
