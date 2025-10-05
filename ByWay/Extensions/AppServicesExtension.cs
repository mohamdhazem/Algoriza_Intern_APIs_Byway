using ByWay.APIs.ErrorHandling;
using ByWay.APIs.Helpers;
using ByWay.Core;
using ByWay.Core.Contracts;
using ByWay.Core.Entities.Identity;
using ByWay.Core.Services.Contracts;
using ByWay.Repository;
using ByWay.Service;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ByWay.APIs.Extensions
{
    public static class AppServicesExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services,IConfiguration configuration)
        {
            // Swagger 
            services.AddSwaggerServices();

            // DbContext & Identity
            services.AddContextServices(configuration);

            // Authentication 
            services.AddAuthServices(configuration);

            // Validation Error
            services.AddValidationErrorServices(configuration);

            // DI Services
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IUploadImageService, UploadImageService>();

            services.AddAutoMapper(cfg => 
            {
                cfg.AddProfile<MappingProfiles>(); 
            }, typeof(MappingProfiles));

            services.AddMemoryCache();

            services.AddScoped<ICacheService, MemoryCacheService>();

            services.AddScoped<IEmailService, EmailService>();

            return services;
        }

    }
}
