using ApiGestaoPedidos.Api.Middlewares;

namespace ApiGestaoPedidos.Api.Extensions;

public static class TratamentoErrosMiddlewareExtensions
{
    public static IApplicationBuilder UsarTratamentoErros(this IApplicationBuilder app)
    {
        app.UseMiddleware<TratamentoErrosMiddleware>();

        return app;
    }
}