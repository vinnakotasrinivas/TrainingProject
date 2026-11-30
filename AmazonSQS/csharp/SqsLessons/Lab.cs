using Amazon.Runtime;
using Amazon.SQS;
using Amazon.SQS.Model;

namespace SqsLessons;

static class Lab
{
    public const string Endpoint = "http://127.0.0.1:9324";

    public static IAmazonSQS Client { get; } = CreateClient();

    public static void Banner(string title)
    {
        var line = new string('=', 68);
        Console.WriteLine();
        Console.WriteLine(line);
        Console.WriteLine(title);
        Console.WriteLine(line);
    }

    public static void Step(string message) => Console.WriteLine($"\n>> {message}");

    public static async Task RequireEmulatorAsync()
    {
        try
        {
            await Client.ListQueuesAsync(new ListQueuesRequest());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cannot reach the SQS emulator at {Endpoint}");
            Console.WriteLine(@"Start it with:  .\.venv\Scripts\python.exe -m moto.server -H 127.0.0.1 -p 9324");
            Console.WriteLine($"Detail: {ex.Message}");
            Environment.Exit(1);
        }
    }

    public static async Task<string> RecreateQueueAsync(string name, Dictionary<string, string>? attributes = null)
    {
        await DeleteQueueIfExistsAsync(name);
        return await CreateQueueAsync(name, attributes);
    }

    public static async Task<string> QueueArnAsync(string url)
    {
        var attrs = await Client.GetQueueAttributesAsync(new GetQueueAttributesRequest
        {
            QueueUrl = url,
            AttributeNames = ["QueueArn"]
        });
        return attrs.Attributes["QueueArn"];
    }

    public static async Task CleanupAsync(string url)
    {
        if (Environment.GetEnvironmentVariable("KEEP_QUEUES") == "1")
        {
            Console.WriteLine("\nKEEP_QUEUES=1, so the queue is still in the emulator.");
            return;
        }

        await Client.DeleteQueueAsync(url);
        Console.WriteLine("\nCleaned up the queue. Set KEEP_QUEUES=1 to leave it in the emulator.");
    }

    static async Task DeleteQueueIfExistsAsync(string name)
    {
        try
        {
            var existing = await Client.GetQueueUrlAsync(name);
            await Client.DeleteQueueAsync(existing.QueueUrl);
        }
        catch (QueueDoesNotExistException)
        {
        }
        catch (AmazonSQSException ex) when (ex.ErrorCode is "AWS.SimpleQueueService.NonExistentQueue" or "QueueDoesNotExist")
        {
        }
    }

    static async Task<string> CreateQueueAsync(string name, Dictionary<string, string>? attributes)
    {
        var request = new CreateQueueRequest { QueueName = name };
        if (attributes is not null)
            request.Attributes = attributes;

        var url = (await Client.CreateQueueAsync(request)).QueueUrl;
        Console.WriteLine($"queue: {name}");
        Console.WriteLine($"url:   {url}");
        return url;
    }

    static IAmazonSQS CreateClient()
    {
        Environment.SetEnvironmentVariable("AWS_EC2_METADATA_DISABLED", "true");
        var config = new AmazonSQSConfig
        {
            ServiceURL = Environment.GetEnvironmentVariable("SQS_ENDPOINT_URL") ?? Endpoint,
            AuthenticationRegion = Environment.GetEnvironmentVariable("AWS_DEFAULT_REGION") ?? "us-east-1"
        };
        var credentials = new BasicAWSCredentials(
            Environment.GetEnvironmentVariable("AWS_ACCESS_KEY_ID") ?? "local",
            Environment.GetEnvironmentVariable("AWS_SECRET_ACCESS_KEY") ?? "local");
        return new AmazonSQSClient(credentials, config);
    }
}
