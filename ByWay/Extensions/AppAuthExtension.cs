using System.Text;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace ByWay.APIs.Extensions
{
    public static class AppAuthExtension
    {
        public static IServiceCollection AddAuthServices(this IServiceCollection services, IConfiguration configuration) 
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

            })
                    .AddJwtBearer(options =>
                    {
                        options.TokenValidationParameters = new TokenValidationParameters()
                        {
                            ValidateIssuer = true,
                            ValidIssuer = configuration["Jwt:issuerIp"],

                            ValidateAudience = true,
                            ValidAudience = configuration["Jwt:audianceIp"],

                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:SecretKey"])),
                            ClockSkew = TimeSpan.FromDays(double.Parse(configuration["Jwt:Expireassion"]))
                        };
                    })
                    .AddGoogle(googleOptions =>
                    {
                        googleOptions.ClientId = configuration["Authentication:Google:ClientId"];
                        googleOptions.ClientSecret = configuration["Authentication:Google:ClientSecret"];
                        googleOptions.CallbackPath = "/signin-google"; 
                    })
                    .AddMicrosoftAccount(microsoftOptions =>
                    {
                        microsoftOptions.ClientId = configuration["Authentication:Microsoft:ClientId"];
                        microsoftOptions.ClientSecret = configuration["Authentication:Microsoft:ClientSecret"];
                        microsoftOptions.CallbackPath = "/signin-microsoft";
                    });

            return services;
        }
    }
}
