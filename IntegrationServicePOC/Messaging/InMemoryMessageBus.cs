using System.Collections.Concurrent;

namespace IntegrationServicePOC.Messaging
{
    public interface IMessageBus
    {
        Task PublishAsync<T>(T message) where T : class;
        void Subscribe<T>(Func<T, Task> handler) where T : class;
    }

    public class InMemoryMessageBus : IMessageBus
    {
        private readonly ConcurrentDictionary<Type, List<Func<object, Task>>> handlers = new();
        private readonly ILogger<InMemoryMessageBus> logger;

        public InMemoryMessageBus(ILogger<InMemoryMessageBus> logger)
        {
            logger = logger;
        }

        public async Task PublishAsync<T>(T message) where T : class
        {
            var messageType = typeof(T);
            logger.LogInformation("Publishing message of type {MessageType}", messageType.Name);

            if (handlers.TryGetValue(messageType, out var handlers))
            {
                var tasks = handlers.Select(handler =>
                {
                    try
                    {
                        return handler(message);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error handling message of type {MessageType}", messageType.Name);
                        return Task.CompletedTask;
                    }
                });

                await Task.WhenAll(tasks);
                logger.LogInformation("Successfully published message of type {MessageType} to {HandlerCount} handlers",
                    messageType.Name, handlers.Count);
            }
            else
            {
                logger.LogWarning("No handlers found for message type {MessageType}", messageType.Name);
            }
        }

        public void Subscribe<T>(Func<T, Task> handler) where T : class
        {
            var messageType = typeof(T);
            logger.LogInformation("Subscribing handler for message type {MessageType}", messageType.Name);

            handlers.AddOrUpdate(
                messageType,
                new List<Func<object, Task>> { msg => handler((T)msg) },
                (key, existing) =>
                {
                    existing.Add(msg => handler((T)msg));
                    return existing;
                });
        }
    }
}

