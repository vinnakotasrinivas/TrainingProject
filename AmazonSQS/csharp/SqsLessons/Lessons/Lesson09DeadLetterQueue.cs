using System.Text.Json;
using Amazon.SQS.Model;

namespace SqsLessons.Lessons;

/// <summary>
/// A redrive policy moves a message to a dead-letter queue
/// after maxReceiveCount receives without a delete.
/// </summary>
static class Lesson09DeadLetterQueue
{
    const string Source = "lab-payments";
    const string DeadLetter = "lab-payments-dlq";

    public static async Task RunAsync()
    {
        Lab.Banner("Lesson 09 — Dead-letter queue");
        await Lab.RequireEmulatorAsync();

        var dlqUrl = await Lab.RecreateQueueAsync(DeadLetter);
        var sourceUrl = await Lab.RecreateQueueAsync(Source);
        var policy = JsonSerializer.Serialize(new
        {
            deadLetterTargetArn = await Lab.QueueArnAsync(dlqUrl),
            maxReceiveCount = 3
        });
        await Lab.Client.SetQueueAttributesAsync(new SetQueueAttributesRequest
        {
            QueueUrl = sourceUrl,
            Attributes = new Dictionary<string, string> { ["RedrivePolicy"] = policy }
        });
        Console.WriteLine("Redrive policy: move the message to the DLQ after 3 receives");

        Lab.Step("Send one poison message");
        await Lab.Client.SendMessageAsync(new SendMessageRequest
        {
            QueueUrl = sourceUrl,
            MessageBody = "amount=not-a-number"
        });

        Lab.Step("Receive it 3 times and never delete it");
        for (var attempt = 1; attempt <= 3; attempt++)
        {
            var response = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
            {
                QueueUrl = sourceUrl,
                MaxNumberOfMessages = 1,
                WaitTimeSeconds = 2,
                VisibilityTimeout = 30,
                MessageSystemAttributeNames = ["ApproximateReceiveCount"]
            });
            var messages = response.Messages ?? [];
            if (messages.Count == 0)
            {
                Console.WriteLine($"attempt {attempt}: source queue has nothing visible");
                continue;
            }

            var message = messages[0];
            Console.WriteLine($"attempt {attempt}: ApproximateReceiveCount={message.Attributes["ApproximateReceiveCount"]}. Worker refuses it.");
            await Lab.Client.ChangeMessageVisibilityAsync(new ChangeMessageVisibilityRequest
            {
                QueueUrl = sourceUrl,
                ReceiptHandle = message.ReceiptHandle,
                VisibilityTimeout = 0
            });
        }

        Lab.Step("Receive once more. The count is now over the limit, so the source queue gives it up");
        var after = await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = sourceUrl,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 1
        });
        Console.WriteLine($"source queue returned {(after.Messages ?? []).Count} message(s)");

        Lab.Step("Look in the dead-letter queue");
        var dead = (await Lab.Client.ReceiveMessageAsync(new ReceiveMessageRequest
        {
            QueueUrl = dlqUrl,
            MaxNumberOfMessages = 1,
            WaitTimeSeconds = 2,
            MessageSystemAttributeNames = ["ApproximateReceiveCount"]
        })).Messages ?? [];
        if (dead.Count > 0)
        {
            Console.WriteLine($"DLQ received: {dead[0].Body}");
            Console.WriteLine($"receive count: {dead[0].Attributes["ApproximateReceiveCount"]}");
            Console.WriteLine("The worker was not given the message again. It is waiting in the DLQ.");
            await Lab.Client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = dlqUrl,
                ReceiptHandle = dead[0].ReceiptHandle
            });
        }
        else
        {
            Console.WriteLine("DLQ is empty. The emulator may not have moved the message yet.");
        }

        Console.WriteLine("\nFix the bad message, or alert a person. Do not put it back in a loop.");
        await Lab.CleanupAsync(sourceUrl);
        await Lab.CleanupAsync(dlqUrl);
    }
}
