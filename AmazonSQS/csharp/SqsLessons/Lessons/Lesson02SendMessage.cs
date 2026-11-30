using System.Text.Json;
using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>A producer sends a message body and gets back a MessageId.</summary>
static class Lesson02SendMessage
{
    const string Queue = "lab-orders";

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 02 — Send a message");
        await Lab.RequireEmulatorAsync();
        var url = await Lab.RecreateQueueAsync(Queue);

        var body = JsonSerializer.Serialize(new { orderId = "A-100", item = "keyboard", qty = 1 });

        Lab.Step("Send one message");
        var response = await Lab.Client.SendMessageAsync(new SendMessageRequest
        {
            QueueUrl = url,
            MessageBody = body
        });

        Console.WriteLine($"MessageId: {response.MessageId}");
        Console.WriteLine($"MD5 of body: {response.MD5OfMessageBody}");
        Console.WriteLine("Body you sent:");
        Console.WriteLine($"  {body}");

        var depth = (await Lab.Client.GetQueueAttributesAsync(new GetQueueAttributesRequest
        {
            QueueUrl = url,
            AttributeNames = ["ApproximateNumberOfMessages"]
        })).Attributes["ApproximateNumberOfMessages"];
        Console.WriteLine($"\nMessages waiting in the queue: {depth}");
        Console.WriteLine("The message stays there until a consumer receives it and deletes it.");

        await Lab.CleanupAsync(url);
    }
}
