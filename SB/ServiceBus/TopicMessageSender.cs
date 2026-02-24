using System.Text.Json;
using Azure.Messaging.ServiceBus;

namespace ServiceBus;

public class TopicMessageSender<T> : IAsyncDisposable
{
    private readonly ServiceBusClient _client;
    private readonly ServiceBusSender _sender;

    public TopicMessageSender(string connectionString, string topicName)
    {
        _client = new ServiceBusClient(connectionString);
        _sender = _client.CreateSender(topicName);
    }

    /// <summary>
    /// Sends a single message to the topic.
    /// </summary>
    public async Task SendMessageAsync(T payload, string? subject = null, string? contentType = "application/json", IDictionary<string, object>? applicationProperties = null)
    {
        var json = JsonSerializer.Serialize(payload);
        var message = new ServiceBusMessage(json)
        {
            ContentType = contentType,
            Subject = subject,
            MessageId = Guid.NewGuid().ToString()
        };

        if (applicationProperties is not null)
        {
            foreach (var prop in applicationProperties)
            {
                message.ApplicationProperties.Add(prop.Key, prop.Value);
            }
        }

        await _sender.SendMessageAsync(message);
        Console.WriteLine($"Sent message [{message.MessageId}]: {json}");
    }

    /// <summary>
    /// Sends a batch of messages to the topic.
    /// </summary>
    public async Task SendBatchAsync(IEnumerable<T> payloads, string? subject = null, string? contentType = "application/json")
    {
        using ServiceBusMessageBatch batch = await _sender.CreateMessageBatchAsync();

        foreach (var payload in payloads)
        {
            var json = JsonSerializer.Serialize(payload);
            var message = new ServiceBusMessage(json)
            {
                ContentType = contentType,
                Subject = subject,
                MessageId = Guid.NewGuid().ToString()
            };

            if (!batch.TryAddMessage(message))
            {
                throw new InvalidOperationException($"Message is too large for the batch: {json}");
            }
        }

        await _sender.SendMessagesAsync(batch);
        Console.WriteLine($"Sent batch of {batch.Count} messages");
    }

    public async ValueTask DisposeAsync()
    {
        await _sender.DisposeAsync();
        await _client.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
