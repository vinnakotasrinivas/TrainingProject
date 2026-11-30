using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>
/// Several workers call ReceiveMessage on one standard queue.
/// Each in-flight message goes to one worker.
/// </summary>
static class Lesson11CompetingConsumers
{
    const string Queue = "lab-jobs";

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 11 — Competing consumers");
        await Lab.RequireEmulatorAsync();
        var url = await Lab.RecreateQueueAsync(Queue);

        Lab.Step("Enqueue 6 independent jobs");
        for (var number = 1; number <= 6; number++)
        {
            await Lab.Client.SendMessageAsync(new SendMessageRequest
            {
                QueueUrl = url,
                MessageBody = $"job-{number}"
            });
        }

        Lab.Step("Start two workers against one queue");
        var results = await Task.WhenAll(WorkerAsync(url, "worker-1"), WorkerAsync(url, "worker-2"));

        Console.WriteLine("\nWork split:");
        foreach (var (name, jobs) in new[] { "worker-1", "worker-2" }.Zip(results))
            Console.WriteLine($"  {name}: {(jobs.Count == 0 ? "none" : string.Join(", ", jobs))}");
        Console.WriteLine($"total processed: {results.Sum(jobs => jobs.Count)}");

        await Lab.CleanupAsync(url);
    }

    static async Task<List<string>> WorkerAsync(string url, string name)
    {
        var handled = new List<string>();
        while (true)
        {
            var response = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
            {
                QueueUrl = url,
                MaxNumberOfMessages = 1,
                WaitTimeSeconds = 1,
                VisibilityTimeout = 30
            });
            var messages = response.Messages ?? [];
            if (messages.Count == 0)
                return handled;

            var message = messages[0];
            handled.Add(message.Body);
            Console.WriteLine($"  {name} processed {message.Body}");
            await Lab.Client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = url,
                ReceiptHandle = message.ReceiptHandle
            });
        }
    }
}
