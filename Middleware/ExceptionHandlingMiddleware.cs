using ChapterApi.Exceptions;
using Microsoft.Data.SqlClient;

namespace ChapterApi.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ApiException ex)
        {
            logger.LogWarning("Erro de API {StatusCode}: {Message}", ex.StatusCode, ex.Message);
            await WriteErrorAsync(context, ex.StatusCode, ex.Message);
        }
        catch (SqlException ex)
        {
            logger.LogError(ex, "Erro ao acessar o SQL Server.");
            await WriteErrorAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Não foi possível acessar o banco de dados. Confira a conexão com o SQL Server.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro não tratado na API.");
            await WriteErrorAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Ocorreu um erro interno. Consulte o log da aplicação.");
        }
    }

    private static async Task WriteErrorAsync(HttpContext context, int statusCode, string detail)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(new
        {
            type = "about:blank",
            title = statusCode switch
            {
                400 => "Requisição inválida",
                401 => "Não autenticado",
                404 => "Recurso não encontrado",
                409 => "Conflito",
                _ => "Erro interno do servidor"
            },
            status = statusCode,
            detail,
            traceId = context.TraceIdentifier
        });
    }
}
