using ServiceBus;

// Connection string for the Service Bus Emulator
const string connectionString = "Endpoint=sb://localhost;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;";
const string topicName = "topic.1";

// Example: send a typed order message
var order = new Order("ORD-001", "Widget", 3, 29.99m);

await using var sender = new TopicMessageSender<Order>(connectionString, topicName);

try
{
    // Send a single message
    await sender.SendMessageAsync(order, subject: "new-order");
}
catch (Exception ex)
{
    Console.WriteLine($"Error sending messages: {ex.Message}");
}

// Sample record to demonstrate generic usage
public record Order(string OrderId, string Product, int Quantity, decimal Price);
