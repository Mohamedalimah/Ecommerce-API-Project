using Microsoft.EntityFrameworkCore;
using ECommerceAPI.DAL.Context;
using ECommerceAPI.DAL.Entities;
using ECommerceAPI.DAL.Repositories.Interfaces;

namespace ECommerceAPI.DAL.Repositories;

public class CartRepository : GenericRepository<Cart>, ICartRepository
{
    public CartRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Cart?> GetCartByUserIdAsync(string userId)
    {
        return await _dbSet
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }

    public async Task<Cart> GetOrCreateCartAsync(string userId)
    {
        var cart = await GetCartByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _dbSet.AddAsync(cart);
            await _context.SaveChangesAsync();
            // Reload with includes
            cart = await GetCartByUserIdAsync(userId);
        }
        return cart!;
    }
}
