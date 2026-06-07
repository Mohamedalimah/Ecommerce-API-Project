using Microsoft.EntityFrameworkCore;
using ECommerceAPI.DAL.Context;
using ECommerceAPI.DAL.Entities;
using ECommerceAPI.DAL.Repositories.Interfaces;

namespace ECommerceAPI.DAL.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Product?> GetProductWithCategoryAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public IQueryable<Product> GetProductsQueryable()
    {
        return _dbSet.Include(p => p.Category).AsQueryable();
    }
}
