using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Structured logging
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console());

// Services
builder.Services.AddControllers();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Endpoints
app.MapControllers();
app.MapHealthChecks("/health/live");
app.MapHealthChecks("/health/ready");

app.Run();
