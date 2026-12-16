using Contracts;
using MassTransit;
using Serilog;

Host.CreateDefaultBuilder(args)
    .UseSerilog((ctx, lc) => lc
        .ReadFrom.Configuration(ctx.Configuration)
        .WriteTo.Console())
    .ConfigureServices((ctx, services) =>
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<OrderCreatedConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                var host = ctx.Configuration["RABBITMQ_HOST"] ?? "rabbitmq";
                cfg.Host(host, "/", h =>
                {
                    h.Username(ctx.Configuration["RABBITMQ_USERNAME"]
                        ?? throw new InvalidOperationException("Set RABBITMQ_USERNAME."));
                    h.Password(ctx.Configuration["RABBITMQ_PASSWORD"]
                        ?? throw new InvalidOperationException("Set RABBITMQ_PASSWORD."));
                });

                cfg.ConfigureEndpoints(context);
            });
        });
    })
    .Build()
    .Run();

public class OrderCreatedConsumer : IConsumer<OrderCreated>
{
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<OrderCreated> context)
    {
        _logger.LogInformation(
            "OrderCreated received for OrderId={OrderId}",
            context.Message.OrderId);

        return Task.CompletedTask;
    }
}
