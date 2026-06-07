using ECommerceAPI.DAL.Context;
using ECommerceAPI.DAL.Repositories;
using ECommerceAPI.DAL.Repositories.Interfaces;

namespace ECommerceAPI.DAL.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IProductRepository? _products;
    private ICategoryRepository? _categories;
    private ICartRepository? _carts;
    private IOrderRepository? _orders;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IProductRepository Products
        => _products ??= new ProductRepository(_context);

    public ICategoryRepository Categories
        => _categories ??= new CategoryRepository(_context);

    public ICartRepository Carts
        => _carts ??= new CartRepository(_context);

    public IOrderRepository Orders
        => _orders ??= new OrderRepository(_context);

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
