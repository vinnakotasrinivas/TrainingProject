# Training projects

Hands-on practice projects. Each folder is its own lesson and has the code for that topic. Open the folder README before you run anything.

| Folder | What it teaches |
| --- | --- |
| [LearnDoNet](LearnDoNet/README.md) | C# and ASP.NET from .NET 6 through .NET 11. Start here for the language and the web stack. |
| [AmazonSQS](AmazonSQS/README.md) | Amazon SQS with the AWS SDK for .NET, against a local emulator. Queues, visibility timeout, dead-letter queues, and FIFO. |
| [DaprKafka](DaprKafka/README.md) | Dapr pub/sub with Kafka and C#. Publish, subscribe, consumer groups, partition keys, retries, and a dead-letter topic. |
| [RSSFeedReader](RSSFeedReader/) | An RSS reader with an API project and a UI project in one Visual Studio solution. |

## What is not in git

The `.gitignore` in this folder leaves out files you can rebuild or download:

- `bin/`, `obj/`, and `.vs/` from .NET and Visual Studio builds
- `AmazonSQS/.venv/`, the local Python environment for the SQS emulator
- `DaprKafka/.tools/`, the downloaded Kafka binaries (about 1.4 GB)
- `*.log` files Kafka writes while the broker is running
- `.env` files and certificate or key files

Clone the repo, then install the SDK or tools named in that project's README. Do not commit those downloaded folders back.
