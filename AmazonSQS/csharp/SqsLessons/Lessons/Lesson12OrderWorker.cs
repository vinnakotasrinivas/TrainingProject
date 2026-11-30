using System.Text.Json;
using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>
/// A producer submits orders. The worker deletes a message only after the work succeeds.
/// One bad order is left undeleted so it returns on the next receive.
/// </summary>
static class Lesson12OrderWorker
{
    const string Queue = "lab-order-pipeline";

    sealed record Order(string OrderId, string Item, bool Ok);

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 12 — Order pipeline");
        await Lab.RequireEmulatorAsync();
        var url = await Lab.RecreateQueueAsync(Queue, new Dictionary<string, string>
        {
            ["VisibilityTimeout"] = "2"
        });

        Order[] orders =
        [
            new("A-100", "keyboard", true),
            new("A-101", "mouse", true),
            new("A-102", "cable", false),
            new("A-103", "monitor", true)
        ];

        Lab.Step("Producer submits 4 orders");
        foreach (var order in orders)
        {
            await Lab.Client.SendMessageAsync(new SendMessageRequest
            {
                QueueUrl = url,
                MessageBody = JsonSerializer.Serialize(order, JsonOptions)
            });
            Console.WriteLine($"  queued {order.OrderId}");
        }

        Lab.Step("Worker drains the queue");
        var done = new List<string>();
        var retried = new List<string>();
        var idlePolls = 0;

        while (idlePolls < 2)
        {
            var response = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
            {
                QueueUrl = url,
                MaxNumberOfMessages = 1,
                WaitTimeSeconds = 2,
                VisibilityTimeout = 2
            });
            var messages = response.Messages ?? [];
            if (messages.Count == 0)
            {
                idlePolls++;
                continue;
            }

            idlePolls = 0;
            var message = messages[0];
            var order = JsonSerializer.Deserialize<Order>(message.Body, JsonOptions)!;
            if (!order.Ok && !retried.Contains(order.OrderId))
            {
                Console.WriteLine($"  {order.OrderId} failed. Leaving it for a retry.");
                retried.Add(order.OrderId);
                continue;
            }

            Console.WriteLine($"  {order.OrderId} shipped ({order.Item})");
            await Lab.Client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = url,
                ReceiptHandle = message.ReceiptHandle
            });
            done.Add(order.OrderId);
        }

        Console.WriteLine($"\nshipped: {string.Join(", ", done)}");
        Console.WriteLine($"needed a retry: {string.Join(", ", retried)}");
        Console.WriteLine("The failed order was delivered twice because the first attempt did not delete it.");

        await Lab.CleanupAsync(url);
    }

    static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
}
