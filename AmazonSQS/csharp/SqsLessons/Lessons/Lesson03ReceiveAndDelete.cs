using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>
/// Receive hides a message. Delete removes it.
/// The receipt handle is the token for delete. It is not the MessageId.
/// </summary>
static class Lesson03ReceiveAndDelete
{
    const string Queue = "lab-orders";

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 03 — Receive, then delete");
        await Lab.RequireEmulatorAsync();
        var url = await Lab.RecreateQueueAsync(Queue);

        Lab.Step("Producer sends two orders");
        foreach (var orderId in new[] { "A-100", "A-101" })
        {
            await Lab.Client.SendMessageAsync(new SendMessageRequest
            {
                QueueUrl = url,
                MessageBody = $"order {orderId}"
            });
        }

        Lab.Step("Consumer receives up to 10 messages");
        var received = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 10,
            WaitTimeSeconds = 1,
            VisibilityTimeout = 30
        });
        var messages = received.Messages ?? [];
        Console.WriteLine($"Received {messages.Count} message(s)");

        foreach (var message in messages)
        {
            var receipt = message.ReceiptHandle;
            Console.WriteLine($"  body:    {message.Body}");
            Console.WriteLine($"  id:      {message.MessageId}");
            Console.WriteLine($"  receipt: {receipt[..Math.Min(24, receipt.Length)]}...");
            await Lab.Client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = url,
                ReceiptHandle = receipt
            });
            Console.WriteLine("  deleted");
        }

        Lab.Step("Receive again — the queue should be empty");
        var again = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 10,
            WaitTimeSeconds = 1
        });
        Console.WriteLine($"Received {(again.Messages ?? []).Count} message(s)");
        Console.WriteLine("Delete is what finishes the job. Receive alone only hides the message.");

        await Lab.CleanupAsync(url);
    }
}
