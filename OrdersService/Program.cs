using MassTransit;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console());

builder.Services.AddControllers();
builder.Services.AddHealthChecks();

builder.Services.AddHttpClient("inventory", client =>
{
    var baseUrl = builder.Configuration["INVENTORY_URL"] ?? "http://inventory";
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        var host = builder.Configuration["RABBITMQ_HOST"] ?? "rabbitmq";
        cfg.Host(host, "/", h =>
        {
            h.Username(builder.Configuration["RABBITMQ_USERNAME"]
                ?? throw new InvalidOperationException("Set RABBITMQ_USERNAME."));
            h.Password(builder.Configuration["RABBITMQ_PASSWORD"]
                ?? throw new InvalidOperationException("Set RABBITMQ_PASSWORD."));
        });
    });
});



var app = builder.Build();

app.MapControllers();
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

app.Run();
