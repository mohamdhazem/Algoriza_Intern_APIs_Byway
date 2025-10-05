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

            })
            .AddEntityFrameworkStores<ApplicationContext>();

            services.AddDbContext<ApplicationContext>(opt =>
            {
                opt.UseSqlServer("Data Source=DESKTOP-OAELT5J;Initial Catalog=ByWay.APIs;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");
            });

            return services;
        }

    }
}
