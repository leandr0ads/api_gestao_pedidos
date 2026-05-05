using System.Net;
using System.Text.Json;
using ApiGestaoPedidos.Application.Comum;

namespace ApiGestaoPedidos.Api.Middlewares;

public class TratamentoErrosMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TratamentoErrosMiddleware> _logger;

    public TratamentoErrosMiddleware(
        RequestDelegate next,
        ILogger<TratamentoErrosMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ArgumentException exception)
        {
            await EscreverErroAsync(
                context,
                HttpStatusCode.BadRequest,
                "Erro de validação",
                exception.Message);
        }
        catch (RecursoNaoEncontradoException exception)
        {
            await EscreverErroAsync(
                context,
                HttpStatusCode.NotFound,
                "Recurso não encontrado",
                exception.Message);
        }
        catch (RegraDeNegocioException exception)
        {
            await EscreverErroAsync(
                context,
                HttpStatusCode.BadRequest,
                "Regra de negócio violada",
                exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            await EscreverErroAsync(
                context,
                HttpStatusCode.BadRequest,
                "Regra de negócio violada",
                exception.Message);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Erro inesperado na aplicação.");

            await EscreverErroAsync(
                context,
                HttpStatusCode.InternalServerError,
                "Erro interno",
                "Ocorreu um erro inesperado. Tente novamente mais tarde.");
        }
    }

    private static async Task EscreverErroAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string titulo,
        string detalhe)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var resposta = new
        {
            status = (int)statusCode,
            titulo,
            detalhe,
            rastreamentoId = context.TraceIdentifier
        };

        var json = JsonSerializer.Serialize(
            resposta,
            new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

        await context.Response.WriteAsync(json);
    }
}