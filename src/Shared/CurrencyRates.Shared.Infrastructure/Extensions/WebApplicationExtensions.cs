using CurrencyRates.Shared.Infrastructure.Middleware;
using Microsoft.AspNetCore.Builder;

namespace CurrencyRates.Shared.Infrastructure.Extensions;

public static class WebApplicationExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionHandlingMiddleware>();
}
