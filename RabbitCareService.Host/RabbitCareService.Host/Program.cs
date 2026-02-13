using Microsoft.OpenApi.Models;
using RabbitCareService.DL;
using RabbitCareService.BL;
using Serilog;
using FluentValidation.AspNetCore;
using FluentValidation;
using System;
using Microsoft.Extensions.DependencyInjection;

namespace RabbitCareService.Host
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

             builder.Services
                 .AddDataLayerServices()
                 .AddBusinessLayerServices();


            builder.Services.AddControllers();

            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddValidatorsFromAssemblyContaining<Program>();

            builder.Services.AddSingleton<AutoMapper.IConfigurationProvider>(sp =>
            {
                var expr = new AutoMapper.MapperConfigurationExpression();
                expr.AddProfile(new RabbitCareService.Host.CustomerMappingProfile());

                return new AutoMapper.MapperConfiguration(expr, new Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory());
            });

            builder.Services.AddSingleton<AutoMapper.IMapper>(sp =>
            {
                var config = sp.GetRequiredService<AutoMapper.IConfigurationProvider>();
                return new AutoMapper.Mapper(config, sp.GetService);
            });



            builder.Services.AddHealthChecks()
    .AddMongoDb(sp =>
    {
        var connectionString = builder.Configuration["MongoDb:ConnectionString"]!;
        return new MongoDB.Driver.MongoClient(connectionString);
    }, name: "mongodb");




            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "RabbitCareService", Version = "v1" });
            });

            var app = builder.Build();
            // Configure the HTTP request pipeline.

            //app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            app.MapHealthChecks("/health");
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "RabbitCareService v1");
            });


            app.Run();
        }
    }
}
