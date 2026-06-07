using ECommerceAPI.DAL.Entities;
using ECommerceAPI.DAL.Repositories.Interfaces;

namespace ECommerceAPI.DAL.Repositories.Interfaces;

public interface ICartRepository : IGenericRepository<Cart>
{
    Task<Cart?> GetCartByUserIdAsync(string userId);
    Task<Cart> GetOrCreateCartAsync(string userId);
}
