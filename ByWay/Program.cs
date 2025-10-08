
using ByWay.APIs.Extensions;
using ByWay.APIs.Helpers;
using ByWay.APIs.Middlewares;
using ByWay.Core.Entities.Identity;
using ByWay.Repository;
using ByWay.Repository.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace ByWay
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            #region Logging
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File(Path.Combine(AppContext.BaseDirectory, "Logs", "app.log"), rollingInterval: RollingInterval.Day)
                .CreateLogger();
            #endregion

            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseSerilog();

            // Add services to the container.

            builder.Services.AddControllers();

            builder.Services.AddServices(builder.Configuration);

            // Cors Origin
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReactApp",
                    policy => policy.AllowAnyOrigin()
                                    .AllowAnyHeader()
                                    .AllowAnyMethod());
            });

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                // Seed Roles and Admin
                await SeedRoles.InitializeAsync(services);

                var context = services.GetRequiredService<ApplicationContext>();

                // Seed JSON data
                await context.Database.MigrateAsync();
                await AppContextSeed.SeedAsync(context);
            }

            app.UseCors("AllowReactApp");

            app.UseMiddleware<ExceptionMiddleware>();

            // Configure the HTTP request pipeline.
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseStaticFiles();

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
