using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>
/// A queue is the named buffer producers and consumers share.
/// The queue URL is the address every later call uses.
/// </summary>
static class Lesson01CreateQueue
{
    const string Queue = "lab-orders";

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 01 — Create a queue and read its settings");
        await Lab.RequireEmulatorAsync();

        Lab.Step("Create a standard queue with a 45-second visibility timeout");
        var url = await Lab.RecreateQueueAsync(Queue, new Dictionary<string, string>
        {
            ["VisibilityTimeout"] = "45"
        });

        Lab.Step("Read the settings SQS stored on the queue");
        string[] names =
        [
            "VisibilityTimeout",
            "DelaySeconds",
            "MaximumMessageSize",
            "MessageRetentionPeriod",
            "ReceiveMessageWaitTimeSeconds",
            "ApproximateNumberOfMessages"
        ];
        var attrs = (await Lab.Client.GetQueueAttributesAsync(new GetQueueAttributesRequest
        {
            QueueUrl = url,
            AttributeNames = [.. names]
        })).Attributes;

        foreach (var name in names)
            Console.WriteLine($"  {name,-32} {attrs[name]}");

        Console.WriteLine("""

            Remember:
              VisibilityTimeout              seconds a received message stays hidden
              DelaySeconds                   seconds a new message waits before it can be received
              MessageRetentionPeriod         how long SQS keeps an unprocessed message
              ReceiveMessageWaitTimeSeconds  default long-poll wait for this queue
              The queue URL, not the queue name, is what send/receive/delete use
            """);

        await Lab.CleanupAsync(url);
    }
}
