using MassTransit;

namespace ProgressService.Messaging
{
    public static class MessagingExtensions
    {
        public static IServiceCollection AddMessaging(this IServiceCollection services , IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                x.RegisterConsumers();
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(
                        configuration["RabbitMq:Host"] ?? "localhost",
                        configuration["RabbitMq:VHost"] ?? "Elevate", h =>
                        {
                            h.Username(configuration["RabbitMq:Username"] ?? "guest");
                            h.Password(configuration["RabbitMq:Password"] ?? "guest");
                        });

                    // Global retry for every receive endpoint
                    cfg.UseMessageRetry(r =>
                    {
                        r.Intervals(500, 1000, 2000);
                        r.Ignore<ArgumentException>(); // invalid events go straight to _error
                    });

                    // Configure the receive endpoints for the consumers :
                    cfg.ConfigureReceiveEndpoints(context);
                });
            });
            return services;
        }
    }
}
