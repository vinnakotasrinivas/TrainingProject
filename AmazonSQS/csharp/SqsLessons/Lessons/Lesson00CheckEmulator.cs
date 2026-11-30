using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>Confirm the emulator is up before the SQS lessons.</summary>
static class Lesson00CheckEmulator
{
    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 00 — Emulator check");
        await Lab.RequireEmulatorAsync();

        var queues = (await Lab.Client.ListQueuesAsync(new ListQueuesRequest())).QueueUrls ?? [];
        Console.WriteLine($"Connected to {Lab.Endpoint}");
        Console.WriteLine($"Queues currently in the emulator: {queues.Count}");
        foreach (var url in queues)
            Console.WriteLine($"  {url}");
        Console.WriteLine("\nNext: dotnet run --project csharp\\SqsLessons -- 01");
    }
}
