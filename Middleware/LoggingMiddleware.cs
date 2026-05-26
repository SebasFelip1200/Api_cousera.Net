using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;

    public LoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine($"Petición: {context.Request.Method} {context.Request.Path}");

        await _next(context);

        Console.WriteLine($"Respuesta: {context.Response.StatusCode}");
    }
}