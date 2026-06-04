using ECommerce.DAL.Data;
using ECommerce.DAL.Interfaces.Reposetories;
using ECommerce.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        private IProductRepo? _products;
        private ICategoryRepo? _categories;
        private ICartRepo? _carts;
        private IOrderRepo? _orders;

        public UnitOfWork(ApplicationDbContext context) => _context = context;

        public IProductRepo Products => _products ??= new ProductRepository(_context);
        public ICategoryRepo Categories => _categories ??= new CategoryRepository(_context);
        public ICartRepo Carts => _carts ??= new CartRepository(_context);
        public IOrderRepo Orders => _orders ??= new OrderRepository(_context);

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }
}
