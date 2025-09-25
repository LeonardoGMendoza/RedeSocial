using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RedeSocialPet.Domain.Repositories;
using RedeSocialPet.Infraestrutura.Data;
using RedeSocialPet.Infraestrutura.Repositories;

namespace RedeSocialPet.Infraestrutura
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Registra o DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Registra os repositórios
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<IPetRepository, PetRepository>();
            services.AddScoped<IReadOnlyPostRepository, ReadOnlyPostRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}