using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RabbitCareService.BL.Interfaces;
using RabbitCareService.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace RabbitCareService.BL
{
     public static class DependencyInjection

    {
        public static IServiceCollection
     AddBusinessLayerServices(this IServiceCollection services)
        {
            // Register your business layer services here e.g., services, mappers, etc.
            services
                .AddSingleton<ICustomerService, CustomerService>();
            return services;
            services.AddScoped<IRabbitService, RabbitService>();

        }
    }
}
