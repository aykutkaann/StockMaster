using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using StockMaster.Application.Behaviours;
using System.Reflection;

namespace StockMaster.Application
{
    public static class ServiceRegistration
    {

        public static void AddApplication(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddAutoMapper(assembly);
            services.AddValidatorsFromAssembly(assembly);

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);

                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            });
        }
    }
}