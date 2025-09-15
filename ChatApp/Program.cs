using ChatApp.Service;
using ChatApp.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Сервисы
builder.Services.AddOpenApi();

// База данных (MSSQL пример, для теста можно UseSqlite)
builder.Services.AddDbContext<ChatContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure()
    ));

// SocketHandler
builder.Services.AddScoped<SocketHandler>();

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseWebSockets();

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/ws"))
    {
        Console.WriteLine("Incoming WS request: " + context.Request.Path);

        if (context.WebSockets.IsWebSocketRequest)
        {
            var handler = context.RequestServices.GetRequiredService<SocketHandler>();

            // Парсим roomId вручную из пути: /ws/{roomId}
            var segments = context.Request.Path.Value!.Split("/");
            if (segments.Length < 3 || !int.TryParse(segments[2], out var roomId))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Invalid roomId");
                return;
            }

            var socket = await context.WebSockets.AcceptWebSocketAsync();
            await handler.Handle(socket, roomId);
        }
        else
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("Not a WebSocket request");
        }
    }
    else
    {
        await next();
    }
});

app.Run();