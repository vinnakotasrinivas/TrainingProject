using System.Text.Json;
using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>
/// Attributes are metadata. The body is the payload.
/// Receive omits attributes unless the request asks for them.
/// </summary>
static class Lesson06MessageAttributes
{
    const string Queue = "lab-orders";

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 06 — Message attributes");
        await Lab.RequireEmulatorAsync();
        var url = await Lab.RecreateQueueAsync(Queue);
        var body = JsonSerializer.Serialize(new { orderId = "A-100", item = "keyboard" });

        Lab.Step("Send a body plus attributes");
        await Lab.Client.SendMessageAsync(new SendMessageRequest
        {
            QueueUrl = url,
            MessageBody = body,
            MessageAttributes = new Dictionary<string, MessageAttributeValue>
            {
                ["eventType"] = new() { DataType = "String", StringValue = "OrderPlaced" },
                ["amount"] = new() { DataType = "Number", StringValue = "79.99" }
            }
        });

        Lab.Step("Receive without asking for attributes");
        var plain = (await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 1,
            VisibilityTimeout = 2
        })).Messages![0];
        Console.WriteLine($"body:       {plain.Body}");
        Console.WriteLine($"attributes: {plain.MessageAttributes?.Count ?? 0}");

        Lab.Step("Wait for visibility to expire, then ask for every attribute");
        await Task.Delay(TimeSpan.FromSeconds(3));
        var rich = (await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 1,
            MessageAttributeNames = ["All"]
        })).Messages![0];
        foreach (var pair in rich.MessageAttributes)
            Console.WriteLine($"  {pair.Key}: {pair.Value.StringValue} ({pair.Value.DataType})");

        await Lab.Client.DeleteMessageAsync(new DeleteMessageRequest
        {
            QueueUrl = url,
            ReceiptHandle = rich.ReceiptHandle
        });
        Console.WriteLine("\nUse attributes for routing. Keep the business document in the body.");

        await Lab.CleanupAsync(url);
    }
}
