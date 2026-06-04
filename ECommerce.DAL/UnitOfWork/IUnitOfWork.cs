using ECommerce.DAL.Data;
using ECommerce.DAL.Interfaces.Reposetories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DAL.UnitOfWork
{
    public interface IUnitOfWork:IDisposable
    {
        IProductRepo Products { get; }
        ICategoryRepo Categories { get; }
        ICartRepo Carts { get; }
        IOrderRepo Orders { get; }

        Task<int> SaveChangesAsync();
    }
}
