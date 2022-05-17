
using Microsoft.Extensions.DependencyInjection;
using Model.Data;
using Model.Mapping;
using Model.Services;


namespace Model.Extensions;

public static class ModelServices
{
        public static IServiceCollection AddMauiPModelServices(IServiceCollection services)
        {
            // DB
            services.AddDbContext<ExplorerContext>();
            services.AddAutoMapper(typeof(MappingProfile).Assembly);
            
            services.AddScoped<IPairServices, PairServices>();


            services.AddHttpClient();
            return services;
        }
        
        
}