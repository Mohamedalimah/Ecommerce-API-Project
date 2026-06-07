using ECommerceAPI.DAL.Repositories.Interfaces;

namespace ECommerceAPI.DAL.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    ICartRepository Carts { get; }
    IOrderRepository Orders { get; }
    Task<int> SaveChangesAsync();
}
