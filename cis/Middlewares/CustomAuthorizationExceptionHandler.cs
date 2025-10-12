using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace cis.Middlewares;

public class CustomAuthorizationExceptionHandler
{
    private readonly RequestDelegate _next;

    public CustomAuthorizationExceptionHandler(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        await _next(context); 
        
        if (!context.Response.HasStarted)
        {
            if (context.Response.StatusCode == StatusCodes.Status401Unauthorized)
            {
                context.Response.ContentType = "application/problem+json";
                var problemDetails = new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc7807",
                    Title = "Não Autenticado",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = "Você precisa estar autenticado para acessar este recurso. Forneça um token JWT válido."
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails));
            }
            else if (context.Response.StatusCode == StatusCodes.Status403Forbidden)
            {
                context.Response.ContentType = "application/problem+json";
                var problemDetails = new ProblemDetails
                {
                    Type = "https://tools.ietf.org/html/rfc7807",
                    Title = "Acesso Negado",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = "Você não possui permissão para acessar este recurso com suas credenciais atuais."
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails));
            }
        }
    }
}