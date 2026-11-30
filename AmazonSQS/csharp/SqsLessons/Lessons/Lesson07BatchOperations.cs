using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>Batch APIs send, receive, or delete up to 10 messages per call.</summary>
static class Lesson07BatchOperations
{
    const string Queue = "lab-orders";

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 07 — Batch send, receive, and delete");
        await Lab.RequireEmulatorAsync();
        var url = await Lab.RecreateQueueAsync(Queue);

        Lab.Step("Send 4 messages in one SendMessageBatch call");
        var sent = await Lab.Client.SendMessageBatchAsync(new SendMessageBatchRequest
        {
            QueueUrl = url,
            Entries = Enumerable.Range(0, 4).Select(index => new SendMessageBatchRequestEntry
            {
                Id = $"order-{index}",
                MessageBody = $"order A-10{index}"
            }).ToList()
        });
        Console.WriteLine($"successful: {sent.Successful?.Count ?? 0}");
        Console.WriteLine($"failed:     {sent.Failed?.Count ?? 0}");
        foreach (var item in sent.Successful ?? [])
            Console.WriteLine($"  id={item.Id} messageId={item.MessageId}");

        Lab.Step("Receive them in one call");
        var messages = (await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 10,
            WaitTimeSeconds = 1
        })).Messages ?? [];
        Console.WriteLine($"received {messages.Count}");

        Lab.Step("Delete them in one DeleteMessageBatch call");
        var deleted = await Lab.Client.DeleteMessageBatchAsync(new DeleteMessageBatchRequest
        {
            QueueUrl = url,
            Entries = messages.Select((message, index) => new DeleteMessageBatchRequestEntry
            {
                Id = $"del-{index}",
                ReceiptHandle = message.ReceiptHandle
            }).ToList()
        });
        Console.WriteLine($"deleted: {deleted.Successful?.Count ?? 0}");
        Console.WriteLine($"failed:  {deleted.Failed?.Count ?? 0}");
        Console.WriteLine("On real AWS, one batch call is cheaper than 10 single calls.");

        await Lab.CleanupAsync(url);
    }
}
