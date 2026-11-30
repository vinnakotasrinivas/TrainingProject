using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>DelaySeconds keeps a new message invisible before the first receive.</summary>
static class Lesson08DelaySeconds
{
    const string Queue = "lab-orders";
    const int DelaySeconds = 5;

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 08 — Delayed messages");
        await Lab.RequireEmulatorAsync();
        var url = await Lab.RecreateQueueAsync(Queue);

        Lab.Step($"Send a message that cannot be received for {DelaySeconds} seconds");
        await Lab.Client.SendMessageAsync(new SendMessageRequest
        {
            QueueUrl = url,
            MessageBody = "send the shipping email",
            DelaySeconds = DelaySeconds
        });

        Lab.Step("Receive immediately");
        var early = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 1
        });
        Console.WriteLine($"messages available now: {(early.Messages ?? []).Count}");

        Lab.Step($"Wait {DelaySeconds} seconds and receive again");
        await Task.Delay(TimeSpan.FromSeconds(DelaySeconds));
        var late = (await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 1
        })).Messages ?? [];
        Console.WriteLine($"messages available after the delay: {late.Count}");
        if (late.Count > 0)
        {
            Console.WriteLine($"body: {late[0].Body}");
            await Lab.Client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = url,
                ReceiptHandle = late[0].ReceiptHandle
            });
        }

        Console.WriteLine("\nDelay hides a message before the first receive.");
        Console.WriteLine("Visibility timeout hides it after a receive.");

        await Lab.CleanupAsync(url);
    }
}
