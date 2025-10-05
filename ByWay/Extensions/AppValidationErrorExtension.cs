using ByWay.APIs.ErrorHandling;
using Microsoft.AspNetCore.Mvc;

namespace ByWay.APIs.Extensions
{
    public static class AppValidationErrorExtension
    {
        public static IServiceCollection AddValidationErrorServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(m => m.Value.Errors.Count() > 0)
                                                .SelectMany(m => m.Value.Errors)
                                                .Select(e => e.ErrorMessage)
                                                .ToList();

                    var apiValidationError = new ApiValidationErrorResponse()
                    {
                        Errors = errors
                    };

                    return new BadRequestObjectResult(apiValidationError);

                };
            });

            return services;
        }

    }
}
