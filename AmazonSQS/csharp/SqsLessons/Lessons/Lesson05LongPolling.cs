using System.Diagnostics;
using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>
/// WaitTimeSeconds = 0 returns immediately.
/// WaitTimeSeconds from 1 to 20 stays open until a message arrives.
/// </summary>
static class Lesson05LongPolling
{
    const string Queue = "lab-orders";

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 05 — Short poll vs long poll");
        await Lab.RequireEmulatorAsync();
        var url = await Lab.RecreateQueueAsync(Queue);

        Lab.Step("Short poll on an empty queue");
        var started = Stopwatch.StartNew();
        var shortPoll = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 0
        });
        Console.WriteLine($"returned in {started.Elapsed.TotalSeconds:0.00}s with {(shortPoll.Messages ?? []).Count} messages");

        Lab.Step("Long poll, and a producer sends a message 3 seconds later");
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(3));
            await Lab.Client.SendMessageAsync(new SendMessageRequest
            {
                QueueUrl = url,
                MessageBody = "packed and ready"
            });
            Console.WriteLine("producer: sent 'packed and ready'");
        });

        started.Restart();
        var longPoll = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 15
        });
        var messages = longPoll.Messages ?? [];
        Console.WriteLine($"returned in {started.Elapsed.TotalSeconds:0.00}s with {messages.Count} message(s)");
        if (messages.Count > 0)
        {
            Console.WriteLine($"body: {messages[0].Body}");
            await Lab.Client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = url,
                ReceiptHandle = messages[0].ReceiptHandle
            });
        }

        Console.WriteLine();
        Console.WriteLine("The long poll did not sit for the full 15 seconds. It returned as soon as the message arrived.");

        await Lab.CleanupAsync(url);
    }
}
