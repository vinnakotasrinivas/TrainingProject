using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>
/// After receive, the message is hidden until the visibility timeout ends
/// or the consumer deletes it. A crash before delete causes a retry.
/// </summary>
static class Lesson04VisibilityTimeout
{
    const string Queue = "lab-orders";
    const int TimeoutSeconds = 5;

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 04 — Visibility timeout");
        await Lab.RequireEmulatorAsync();
        var url = await Lab.RecreateQueueAsync(Queue);

        await Lab.Client.SendMessageAsync(new SendMessageRequest
        {
            QueueUrl = url,
            MessageBody = "payment for order A-100"
        });

        Lab.Step($"First receive. The message is hidden for {TimeoutSeconds} seconds");
        var first = (await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 1,
            VisibilityTimeout = TimeoutSeconds,
            MessageSystemAttributeNames = ["ApproximateReceiveCount"]
        })).Messages![0];
        Console.WriteLine($"body:          {first.Body}");
        Console.WriteLine($"receive count: {first.Attributes["ApproximateReceiveCount"]}");

        Lab.Step("Second receive immediately — another worker would see nothing");
        var second = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 1
        });
        Console.WriteLine($"messages visible right now: {(second.Messages ?? []).Count}");

        Lab.Step("Extend the lock with ChangeMessageVisibility, then let it expire");
        await Lab.Client.ChangeMessageVisibilityAsync(new ChangeMessageVisibilityRequest
        {
            QueueUrl = url,
            ReceiptHandle = first.ReceiptHandle,
            VisibilityTimeout = TimeoutSeconds
        });
        Console.WriteLine($"Lock refreshed for another {TimeoutSeconds} seconds. Waiting...");
        await Task.Delay(TimeSpan.FromSeconds(TimeoutSeconds + 1));

        Lab.Step("Timeout expired and nobody deleted the message, so SQS delivers it again");
        var third = (await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = url,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 1,
            VisibilityTimeout = 30,
            MessageSystemAttributeNames = ["ApproximateReceiveCount"]
        })).Messages![0];
        Console.WriteLine($"body:          {third.Body}");
        Console.WriteLine($"receive count: {third.Attributes["ApproximateReceiveCount"]}");
        Console.WriteLine("The receipt handle is new. Always delete with the latest handle.");
        await Lab.Client.DeleteMessageAsync(new DeleteMessageRequest
        {
            QueueUrl = url,
            ReceiptHandle = third.ReceiptHandle
        });
        Console.WriteLine("deleted on the retry");

        await Lab.CleanupAsync(url);
    }
}
