using ECommerce.DAL.Data;
using ECommerce.DAL.Interfaces.Reposetories;
using ECommerce.DAL.Repositories;
using ECommerce.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DAL
{
    public static class DALServiceExtension
    {
        public static void AddDALServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<IProductRepo, Repositories.ProductRepository>();
            services.AddScoped<ICategoryRepo, Repositories.CategoryRepository>();
            services.AddScoped<IUnitOfWork, ECommerce.DAL.UnitOfWork.UnitOfWork>();
        }
    }
}
