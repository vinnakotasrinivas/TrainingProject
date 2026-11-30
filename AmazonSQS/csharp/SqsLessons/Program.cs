using SqsLessons.Lessons;

var lessons = new Dictionary<string, Func<Task>>(StringComparer.OrdinalIgnoreCase)
{
    ["00"] = Lesson00CheckEmulator.RunAsync,
    ["01"] = Lesson01CreateQueue.RunAsync,
    ["02"] = Lesson02SendMessage.RunAsync,
    ["03"] = Lesson03ReceiveAndDelete.RunAsync,
    ["04"] = Lesson04VisibilityTimeout.RunAsync,
    ["05"] = Lesson05LongPolling.RunAsync,
    ["06"] = Lesson06MessageAttributes.RunAsync,
    ["07"] = Lesson07BatchOperations.RunAsync,
    ["08"] = Lesson08DelaySeconds.RunAsync,
    ["09"] = Lesson09DeadLetterQueue.RunAsync,
    ["10"] = Lesson10FifoQueue.RunAsync,
    ["11"] = Lesson11CompetingConsumers.RunAsync,
    ["12"] = Lesson12OrderWorker.RunAsync,
};

var key = args.Length == 0 ? "" : args[0].Split('_')[0].PadLeft(2, '0');
if (!lessons.TryGetValue(key, out var run))
{
    Console.WriteLine("Learn Amazon SQS in C# against the local emulator.");
    Console.WriteLine();
    Console.WriteLine("Usage:  dotnet run --project csharp\\SqsLessons -- <lesson>");
    Console.WriteLine();
    Console.WriteLine("  00  Emulator check");
    Console.WriteLine("  01  Create a queue");
    Console.WriteLine("  02  Send a message");
    Console.WriteLine("  03  Receive and delete");
    Console.WriteLine("  04  Visibility timeout");
    Console.WriteLine("  05  Long polling");
    Console.WriteLine("  06  Message attributes");
    Console.WriteLine("  07  Batch operations");
    Console.WriteLine("  08  Delay seconds");
    Console.WriteLine("  09  Dead-letter queue");
    Console.WriteLine("  10  FIFO queue");
    Console.WriteLine("  11  Competing consumers");
    Console.WriteLine("  12  Order worker");
    return;
}

await run();
