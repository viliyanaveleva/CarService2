using CarService2.BL;
using CarService2.DL;
using Microsoft.OpenApi.Models;
using Serilog;
using FluentValidation.AspNetCore;
using FluentValidation;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace CarService2.Host
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

            builder.Host.UseSerilog();

            // Add services to the container.
            builder.Services
                .AddDataLayerServices()
                .AddBusinessLayerServices();

            builder.Services.AddControllers();

            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<Program>();

            builder.Services.AddSingleton<AutoMapper.IConfigurationProvider>(sp =>
            {
                var expr = new AutoMapper.MapperConfigurationExpression();
                expr.AddProfile(new CarService2.Host.CustomerMappingProfile());

                // тук се създава конфигурацията от expression (това е конструкторът с 2 аргумента)
                return new AutoMapper.MapperConfiguration(expr, new Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory());
            });

            builder.Services.AddSingleton<AutoMapper.IMapper>(sp =>
            {
                var config = sp.GetRequiredService<AutoMapper.IConfigurationProvider>();
                return new AutoMapper.Mapper(config, sp.GetService);
            });



            builder.Services.AddHealthChecks();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Car Service 2", Version = "v1" });
            });

            var app = builder.Build();
            // Configure the HTTP request pipeline.

            //app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            app.MapHealthChecks("/health");

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Car Service 2 V1");

            });

            app.UseSwagger();

            app.Run();
        }
    }
}
