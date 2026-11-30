# Learn Amazon SQS with a local emulator

The C# lessons use `AWSSDK.SQS`, the same AWS SDK you would use against real Amazon SQS. They talk to a local emulator, so nothing is created in an AWS account.

The emulator is [Moto](https://docs.getmoto.org/), a small Python process. It serves the SQS API at `http://127.0.0.1:9324`. The lessons you study are C#.

The earlier Python lessons are in the `python` folder.

## Learning path

From this folder, run `dotnet run --project csharp\SqsLessons -- <number>`. Read the matching file in `csharp/SqsLessons/Lessons`.

| Step | Lesson file | What you learn |
| --- | --- | --- |
| 0 | `Lesson00CheckEmulator.cs` | The emulator is reachable |
| 1 | `Lesson01CreateQueue.cs` | Queue URL and queue settings |
| 2 | `Lesson02SendMessage.cs` | Producers, message body, MessageId |
| 3 | `Lesson03ReceiveAndDelete.cs` | Consumers, receipt handle, delete |
| 4 | `Lesson04VisibilityTimeout.cs` | In-flight messages and retries |
| 5 | `Lesson05LongPolling.cs` | Short poll vs waiting for work |
| 6 | `Lesson06MessageAttributes.cs` | Metadata beside the body |
| 7 | `Lesson07BatchOperations.cs` | Send, receive, and delete in batches of 10 |
| 8 | `Lesson08DelaySeconds.cs` | Hide a message before the first receive |
| 9 | `Lesson09DeadLetterQueue.cs` | Poison messages and redrive |
| 10 | `Lesson10FifoQueue.cs` | Order, message groups, deduplication |
| 11 | `Lesson11CompetingConsumers.cs` | Several workers, one standard queue |
| 12 | `Lesson12OrderWorker.cs` | A producer and a worker together |

After lesson 12 you can explain the life of a message: send, optional delay, receive, visibility timeout, delete or retry, and dead-letter after too many receives.

## Concepts

**Standard queue.** At-least-once delivery and best-effort ordering. Use it when jobs are independent: resize an image, send an email, charge a card that you can make idempotent.

**FIFO queue.** Name ends in `.fifo`. Order is preserved inside a `MessageGroupId`. A `MessageDeduplicationId` drops a duplicate send for 5 minutes. Use it when one entity's events must stay in order, such as `created -> paid -> shipped` for a single order.

**MessageId.** Identifies the message. It stays the same if the message is received again.

**Receipt handle.** Returned by receive. Required to delete or to change the visibility timeout. It changes on every receive.

**Visibility timeout.** After receive, the message is hidden so a second worker does not take it. Delete before the timeout ends. If you do not, SQS delivers it again.

**Delay.** `DelaySeconds` hides a message *before* anyone can receive it.

**Long polling.** `WaitTimeSeconds` from 1 to 20 keeps the receive call open until a message arrives.

**Dead-letter queue.** A second queue plus a redrive policy. After `maxReceiveCount` receives without a delete, SQS moves the message there.

```
producer --send--> [ queue ] --receive--> consumer
                      |                      |
                      | visibility timeout   | delete  --> message is gone
                      |                      | crash   --> message returns
                      |
                      +-- too many receives --> dead-letter queue
```

## Setup

You need the .NET 10 SDK. The emulator is a Python process, so you also need Python 3.11 or newer. From this folder:

```powershell
.\setup.ps1
```

That creates `.venv`, installs Moto, and starts the emulator if port 9324 is free.

Or start the emulator yourself and leave that terminal open:

```powershell
python -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r python\requirements.txt
.\.venv\Scripts\python.exe -m moto.server -H 127.0.0.1 -p 9324
```

| | |
| --- | --- |
| SQS API | http://127.0.0.1:9324 |

The API accepts any access key. The lab sends `local` / `local`. Region is `us-east-1`. A queue URL looks like `http://127.0.0.1:9324/123456789012/lab-orders`. There is no browser UI on this path. Lesson output and `list_queues` show what is in the emulator.

## Run the C# lessons

Run these from the `AmazonSQS` folder. `dotnet run` only searches the current folder, and the project file is `csharp\SqsLessons\SqsLessons.csproj`.

```powershell
dotnet run --project csharp\SqsLessons -- 00
dotnet run --project csharp\SqsLessons -- 01
```

`dotnet run -- 00` from the `AmazonSQS` folder fails with `Couldn't find a project to run`. Pass `--project`, or `cd csharp\SqsLessons` and then run `dotnet run -- 00`.

Continue through `dotnet run --project csharp\SqsLessons -- 12`. Lessons 04, 05, 08, and 09 wait a few seconds on purpose so you can see timing.

Each lesson deletes its queues at the end. To leave them in the emulator:

```powershell
$env:KEEP_QUEUES = "1"
dotnet run --project csharp\SqsLessons -- 01
```

Stop the emulator by closing the terminal that is running `moto.server`.

## What the test run showed

Lessons 00 through 12 were run with `dotnet run --project csharp\SqsLessons -- <number>` against Moto at `http://127.0.0.1:9324`. All 13 finished successfully. The project targets `net10.0` and uses `AWSSDK.SQS` 4.1.0.2.

| Lesson | Result |
| --- | --- |
| 00 | Connected. The emulator had 0 queues. |
| 01 | Created `lab-orders` with `VisibilityTimeout` 45, then deleted it. |
| 02 | One send left `ApproximateNumberOfMessages` at 1. |
| 03 | Received 2 messages, deleted both, and the next receive returned 0. |
| 04 | The message was hidden, then delivered again with receive count 2. |
| 05 | Short poll returned in 0.05s with 0 messages. Long poll returned in 3.07s with the message sent during the wait. |
| 06 | Attributes were omitted until requested. Then `eventType=OrderPlaced` and `amount=79.99`. |
| 07 | Batch send, receive, and delete each handled 4 messages, with 0 failures. |
| 08 | Immediate receive returned 0. After 5 seconds the delayed message was available. |
| 09 | Three refused receives, then the source queue returned 0. The DLQ held `amount=not-a-number` with receive count 4. |
| 10 | `customer-A` stayed `created, paid, shipped`. `customer-B` stayed `created, cancelled`. Two sends with the same deduplication id queued 1 message. |
| 11 | Six jobs were split across two workers, three each. |
| 12 | `A-102` failed once and shipped on the retry. Shipped order was `A-100, A-101, A-103, A-102`. |

On this emulator a duplicate FIFO send can return a new `MessageId` and still store only one copy. The DLQ receive count includes the earlier source-queue receives.

## Python lessons

The same sequence is in `python/lessons`. Run one with:

```powershell
.\.venv\Scripts\python.exe python\lessons\01_create_queue.py
```

## What is different from real AWS

The SDK calls are the same shape. These things are not:

- No AWS account, IAM, or bill. The emulator does not check credentials.
- No encryption keys, VPC endpoints, or CloudWatch metrics.
- Moto covers the SQS API this lab uses. It is not a full copy of every SQS feature. A duplicate FIFO send may return a new MessageId while still storing one copy.
- On real AWS you create the queue in a region, attach a least-privilege IAM policy, and point the SDK at AWS by omitting `ServiceURL`.

When you move to AWS, delete `ServiceURL` and the dummy `local` keys, and use a normal credential chain instead. The send, receive, and delete calls stay as they are.

## Practice

1. In lesson 04, change `TimeoutSeconds` and predict when the second receive succeeds.
2. Run lesson 11 again and compare which worker got which job. The split can change.
3. Add a third `MessageGroupId` in lesson 10 and confirm that group's events stay in order.
4. In lesson 12, delete the bad order on the first failure and confirm it is not shipped twice.
