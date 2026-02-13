using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RabbitCareService.DL.Interfaces;
using RabbitCareService.DL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace RabbitCareService.DL
{
    public static class DependencyInjection
    {
        public static IServiceCollection
       AddDataLayerServices(
       this IServiceCollection services)
        {
            // Register your data layer services here
            // e.g., repositories, DbContext, etc.

            services.AddSingleton<ICustomerStaticRepository, CustomerStaticRepository>();


            return services;
        }
    }
}
