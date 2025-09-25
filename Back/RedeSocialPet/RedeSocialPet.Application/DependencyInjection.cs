using Microsoft.Extensions.DependencyInjection;
using RedeSocialPet.Application.Handlers;

namespace RedeSocialPet.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Registra os handlers do MediatR
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(AssemblyMarker).Assembly));

            return services;
        }
    }
}






//using Microsoft.Extensions.DependencyInjection;
//using RedeSocialPet.Domain.Repositories;
//using RedeSocialPet.Infraestrutura.Repositories;

//namespace RedeSocialPet.Application
//{
//    public static class DependencyInjection
//    {
//        public static IServiceCollection AddApplication(this IServiceCollection services)
//        {
//            services.AddScoped<IUnitOfWork, UnitOfWork>();
//            services.AddScoped<IPostRepository, PostRepository>(); // ✅ Adicione isso
//            services.AddScoped<IPetRepository, PetRepository>(); // se tiver
//            services.AddScoped<IReadOnlyPostRepository, ReadOnlyPostRepository>();
//            // Aqui você registra os serviços da camada Application
//            return services;
//        }
//    }
//}
