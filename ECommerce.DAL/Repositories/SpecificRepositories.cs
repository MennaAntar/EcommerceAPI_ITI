using ECommerce.Common.Helpers;
using ECommerce.DAL.Data.Models;
using ECommerce.DAL.Interfaces.Reposetories;
using ECommerce.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DAL.Repositories;
public class ProductRepository : GenericRepository<Product>, IProductRepo
{
    public ProductRepository(ApplicationDbContext context) : base(context) { }

    public async Task<PagedResult<Product>> GetProductsAsync(int? categoryId, string? name, int pageNumber, int pageSize)
    {
        var query = _dbSet.Include(p => p.Category).AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(p => p.Name.ToLower().Contains(name.ToLower()));

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return PagedResult<Product>.Create(items, totalCount, pageNumber, pageSize);
    }

    public async Task<Product?> GetProductWithCategoryAsync(int id)
        => await _dbSet.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
}

public class CategoryRepository : GenericRepository<Category>, ICategoryRepo
{
    public CategoryRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Category?> GetCategoryWithProductsAsync(int id)
        => await _dbSet.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
}

public class CartRepository : GenericRepository<Cart>, ICartRepo
{
    public CartRepository(ApplicationDbContext context) : base(context) { }

    public async Task<Cart?> GetCartWithItemsAsync(string userId)
        => await _dbSet
            .Include(c => c.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

    public async Task<CartItem?> GetCartItemAsync(int cartId, int productId)
        => await _context.CartItems
            .FirstOrDefaultAsync(i => i.CartId == cartId && i.ProductId == productId);
}

public class OrderRepository : GenericRepository<Order>, IOrderRepo
{
    public OrderRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId)
        => await _dbSet
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

    public async Task<Order?> GetOrderWithItemsAsync(int orderId, string userId)
        => await _dbSet
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);
}
