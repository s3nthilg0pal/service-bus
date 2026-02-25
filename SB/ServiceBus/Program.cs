using ServiceBus;

// Connection string for the Service Bus Emulator
const string connectionString = "Endpoint=sb://localhost;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;";
const string topicName = "topic.1";

// Example: send a typed order message
var order = new Order("ORD-001", "Widget", 3, 29.99m);
var (topic, entityType) = GetAttribute(typeof(Order));


await using var sender = new TopicMessageSender<Order>(connectionString, topic);

try
{
    // Send a single message
    await sender.SendMessageAsync(order, subject: "new-order");
}
catch (Exception ex)
{
    Console.WriteLine($"Error sending messages: {ex.Message}");
}

public static (string Topic, string EntityType) GetAttribute(Type t)
    {
        // Get instance of the attribute.
        ServiceBusMessageAttribute MyAttribute =
            (ServiceBusMessageAttribute) Attribute.GetCustomAttribute(t, typeof (ServiceBusMessageAttribute));

        if (MyAttribute == null)
        {
            Console.WriteLine("The attribute was not found.");
        }
        else
        {
            // Get the Topic value.
            Console.WriteLine($"The Topic Attribute is: {MyAttribute.Topic}.");
            // Get the EntityType value.
            Console.WriteLine($"The EntityType Attribute is: {MyAttribute.EntityType}.");
        }
    }

// Sample record to demonstrate generic usage
[ServiceBusMessage("topic.1", "Order")]
public record Order(string OrderId, string Product, int Quantity, decimal Price);

[System.AttributeUsage(System.AttributeTargets.Class |
                       System.AttributeTargets.Struct)
]
public class ServiceBusMessageAttribute : System.Attribute
{
    private string Topic;
    public string EntityType;

    public ServiceBusMessageAttribute(string topic, string entityType)
    {
        Topic = topic;
        EntityType = entityType;
    }
}
