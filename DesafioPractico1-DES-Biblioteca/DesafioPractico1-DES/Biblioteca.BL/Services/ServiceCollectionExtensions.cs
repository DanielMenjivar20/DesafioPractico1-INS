using System;
using Microsoft.Extensions.DependencyInjection;
using Biblioteca.BL.AutoMapper;
using Biblioteca.BL.Interfaces;

namespace Biblioteca.BL.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServiceConnector(this IServiceCollection services)
        {
            services.AddAutoMapper(_ => { }, typeof(AutoMapperProfile));
            services.AddTransient<IAutorService, AutorService>();

            // Llamamos al conector de la DAL especificando la ruta completa para evitar el choque de nombres
            Biblioteca.DAL.Services.ServiceCollectionExtensions.AddRepositoryConnector(services);

            return services;
        }
    }
}
