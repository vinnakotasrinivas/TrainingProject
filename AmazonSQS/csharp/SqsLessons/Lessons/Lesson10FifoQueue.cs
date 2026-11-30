using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>
/// FIFO queues keep order inside a message group and drop duplicates.
/// The queue name must end in .fifo. MessageGroupId is required.
/// </summary>
static class Lesson10FifoQueue
{
    const string Queue = "lab-orders.fifo";

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 10 — FIFO order and deduplication");
        await Lab.RequireEmulatorAsync();
        var url = await Lab.RecreateQueueAsync(Queue, new Dictionary<string, string>
        {
            ["FifoQueue"] = "true",
            ["ContentBasedDeduplication"] = "false"
        });

        Lab.Step("Send ordered events for two customers");
        var groups = new (string Group, string[] Steps)[]
        {
            ("customer-A", ["created", "paid", "shipped"]),
            ("customer-B", ["created", "cancelled"])
        };
        foreach (var (group, steps) in groups)
        {
            for (var index = 0; index < steps.Length; index++)
            {
                await Lab.Client.SendMessageAsync(new SendMessageRequest
                {
                    QueueUrl = url,
                    MessageBody = $"{group}:{steps[index]}",
                    MessageGroupId = group,
                    MessageDeduplicationId = $"{group}-{index + 1}"
                });
                Console.WriteLine($"  sent {group}:{steps[index]}");
            }
        }

        Lab.Step("Receive one at a time. Order holds inside each group");
        var seen = new Dictionary<string, List<string>>();
        while (true)
        {
            var response = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
            {
                QueueUrl = url,
                MaxNumberOfMessages = 1,
                WaitTimeSeconds = 1,
                VisibilityTimeout = 30,
                MessageSystemAttributeNames = ["MessageGroupId"]
            });
            var messages = response.Messages ?? [];
            if (messages.Count == 0)
                break;

            var message = messages[0];
            var group = message.Attributes["MessageGroupId"];
            if (!seen.TryGetValue(group, out var bodies))
            {
                bodies = [];
                seen[group] = bodies;
            }
            bodies.Add(message.Body);
            Console.WriteLine($"  {group} -> {message.Body}");
            await Lab.Client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = url,
                ReceiptHandle = message.ReceiptHandle
            });
        }

        foreach (var (group, bodies) in seen)
            Console.WriteLine($"{group} order: {string.Join(", ", bodies)}");

        Lab.Step("Send the same deduplication id twice");
        var first = await Lab.Client.SendMessageAsync(new SendMessageRequest
        {
            QueueUrl = url,
            MessageBody = "customer-A:paid",
            MessageGroupId = "customer-A",
            MessageDeduplicationId = "payment-100"
        });
        var second = await Lab.Client.SendMessageAsync(new SendMessageRequest
        {
            QueueUrl = url,
            MessageBody = "customer-A:paid",
            MessageGroupId = "customer-A",
            MessageDeduplicationId = "payment-100"
        });
        Console.WriteLine($"first MessageId:    {first.MessageId}");
        Console.WriteLine($"second MessageId:   {second.MessageId}");

        var received = (await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 10,
            WaitTimeSeconds = 1
        })).Messages ?? [];
        Console.WriteLine($"messages actually queued: {received.Count}");
        Console.WriteLine("The second send was accepted, and the queue still holds one copy.");
        foreach (var message in received)
        {
            await Lab.Client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = url,
                ReceiptHandle = message.ReceiptHandle
            });
        }

        Console.WriteLine("\nFIFO is for ordered work such as one customer's order events.");
        Console.WriteLine("Standard queues are for independent work at higher throughput.");

        await Lab.CleanupAsync(url);
    }
}
