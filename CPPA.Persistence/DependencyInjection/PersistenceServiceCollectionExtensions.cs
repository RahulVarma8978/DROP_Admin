using CPPA.Domain.Entities.Consumer;
using CPPA.Persistence.Contexts;
using CPPA.Persistence.Repositories;
using CPPA.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CPPA.Persistence.DependencyInjection
{
    public static class PersistenceServiceCollectionExtensions
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<CPPADbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IIncludeProvider<Consumer>, ConsumerIncludeProvider>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
