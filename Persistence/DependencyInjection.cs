using Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Repositories;

namespace Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("SQLite bağlantı adresi bulunamadı.");

            //SQLite bağlantısı
            services.AddDbContext<Database.Context.AppDbContext>(options =>
            {
                options.UseSqlite(connectionString);
            });

            //Generic Repository
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            //Unit of Work
            services.AddScoped<UnitOfWorks.IUnitOfWork, UnitOfWorks.UnitOfWork>();

            return services;
        }
    }
}
