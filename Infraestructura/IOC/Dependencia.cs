using Aplicacion.Interfaces.Administracion;
using Aplicacion.Interfaces.Catalogos;
using Aplicacion.Services.Administracion;
using Aplicacion.Services.Catalogos;
using Aplicacion.AutoMapperConfig;
using Infraestructura.Repositorio.Administracion;
using Infraestructura.Repositorio.Catalogos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Infraestructura.IOC
{
    public static class Dependencia
    {
        public static void InyectarDependencias(this IServiceCollection services, IConfiguration configuration)
        {

            // Inyectar dependencias de repositorios
            services.AddScoped<IProductoRepository, ProductoRepository>();
            services.AddScoped<IStockProductoRepository, StockProductoRepository>();
            services.AddScoped<IExpedienteRepository, ExpedienteRepository>();
            services.AddScoped<IModalidadCompraRepository, ModalidadCompraRepository>();
            services.AddScoped<IApiRepository, ApiRepository>();
            services.AddScoped<IAccesoRepository, AccesoRepository>();

            // Inyectar dependencias de servicios
            services.AddScoped<ProductoService>();
            services.AddScoped<StockProductoService>();
            services.AddScoped<ExpedienteService>();
            services.AddScoped<ModalidadCompraService>();
            services.AddScoped<AccesoService>();
            services.AddScoped<IApiHttpService, ApiHttpService>();
            services.AddScoped<IAutenticacionApiService, AutenticacionApiService>();

            // Configurar HttpClient para el repositorio
            services.AddHttpClient("ApiClient", client =>
            {
                var baseUrl = configuration["ApiSettings:BaseUrl"];
                if (string.IsNullOrWhiteSpace(baseUrl))
                {
                    throw new InvalidOperationException("ApiSettings:baseUrl no está configurado.");
                }

                client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                // Agregar otros encabezados si es necesario
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                PooledConnectionLifetime = TimeSpan.FromMinutes(2),
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1)
            });

            //Inyectando Automapper 
            services.AddAutoMapper(typeof(AutoMapperProfile));
        }
    }
}
