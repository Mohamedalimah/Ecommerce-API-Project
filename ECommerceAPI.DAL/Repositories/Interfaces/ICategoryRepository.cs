using ECommerceAPI.DAL.Entities;
using ECommerceAPI.DAL.Repositories.Interfaces;

namespace ECommerceAPI.DAL.Repositories.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<Category?> GetCategoryWithProductsAsync(int id);
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
}
