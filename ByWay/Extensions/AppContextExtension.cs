using ByWay.Core.Entities.Identity;
using ByWay.Repository.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ByWay.APIs.Extensions
{
    public static class AppContextExtension
    {
        public static IServiceCollection AddContextServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddIdentity<AppUser, IdentityRole>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 1;
            })
            .AddEntityFrameworkStores<ApplicationContext>();

            services.AddDbContext<ApplicationContext>(opt =>
            {
                // Local
                //opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

                // Deployment
                opt.UseSqlServer(configuration["ConnectionStrings:DeploymentConnection"]);
            });

            return services;
        }

    }
}
