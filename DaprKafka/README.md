# Dapr pub/sub with Kafka, in C#

This repo is a hands-on lesson. Checkout publishes an order. Inventory, Notification, and Billing each subscribe. Kafka stores the messages. Your C# talks only to a Dapr sidecar.

Read this file from top to bottom once. Then run Lesson 1 and come back for the later lessons.

## The idea

An ASP.NET app publishes a plain C# object. A Dapr sidecar, running beside that app, wraps the object in a CloudEvent and writes it to a Kafka topic. Each subscriber has its own sidecar. That sidecar reads Kafka and POSTs the object to a route in the app.

Swap Kafka for another broker by editing `components/kafka-pubsub.yaml`. The C# method names stay the same, because the code names a Dapr component (`kafka-pubsub`) and a topic (`orders`), and the YAML says that component is Kafka.

```mermaid
sequenceDiagram
    participant Checkout
    participant Sidecar as Checkout sidecar
    participant Kafka
    participant Inventory
    participant Notification

    Checkout->>Sidecar: PublishEventAsync("kafka-pubsub", "orders", order)
    Sidecar->>Kafka: CloudEvent on topic orders
    Kafka->>Inventory: consumer group inventory
    Kafka->>Notification: consumer group notification
```

## Words that keep coming up

| Word | In this repo |
| --- | --- |
| Sidecar | A Dapr process started next to your app by `dapr run`. The app reaches it on localhost. It owns the Kafka client. |
| Component | `components/kafka-pubsub.yaml`. `metadata.name` is `kafka-pubsub`. That string is the first argument to publish and subscribe. |
| Topic | `orders`. A named stream inside Kafka. Publishers append. Subscribers read. |
| App id | `--app-id` on `dapr run`. Here it is also the Kafka consumer group, because the component leaves `consumerID` empty. |
| Consumer group | Kafka's unit of delivery. Every group gets every message. Inside one group, a message goes to one member. |
| Partition | Kafka splits a topic into ordered logs. This broker creates topics with 3 partitions. |
| Partition key | Publish metadata. Kafka hashes `customerId` so one customer's orders stay on one partition, in order. |
| CloudEvent | The envelope on the Kafka record. `UseCloudEvents()` strips it before your handler runs. |
| Offset | How far a consumer group has read. A successful handler lets the sidecar commit it. |
| Dead letter | A second topic, `orders-deadletter`, for messages Billing still cannot handle after retries. |

## What the four apps do

| App | App id | Port | Role |
| --- | --- | --- | --- |
| `src/Checkout` | `checkout` | 5001 | Publishes `OrderSubmitted` |
| `src/Inventory` | `inventory` | 5002 | Reserves stock. Same topic, own consumer group. |
| `src/Notification` | `notification` | 5003 | Sends a confirmation. Proves fan-out. |
| `src/Billing` | `billing` | 5004 | Charges the order. SKU `POISON` fails, then lands on the dead-letter topic. |

Shared message types live in `src/Contracts/Messages.cs`.

## One-time setup

You need the .NET 10 SDK, the Dapr CLI, and a Kafka broker on `localhost:9092`. The C# and the component YAML are the same either way you start Kafka.

### This laptop: no virtualization

Docker Desktop and WSL2 both need a hypervisor. With virtualization turned off, run Kafka and Dapr as ordinary Windows processes.

1. Install Java 17 or newer and make sure `java` is on PATH. The native Kafka script is a Java program. It does not use Hyper-V.

```powershell
winget install Microsoft.OpenJDK.17
```

The installer adds the JDK `bin` folder to the machine PATH. That folder looks like `C:\Program Files\Microsoft\jdk-17*\bin`. A terminal that is already open keeps the old PATH and still reports `Java is not on PATH`. Close it, open a new one, and confirm the version before step 3:

```powershell
java -version
```

You need version 17 or newer. `.\scripts\start-kafka-native.ps1` exits immediately when this command is not found.

2. Install the Dapr CLI and make sure `dapr` is on PATH. `.\scripts\run-checkout.ps1` and the other `run-*.ps1` scripts call `dapr run`. They stop with `The Dapr CLI is not on PATH` when this command is not found.

```powershell
winget install Dapr.CLI
```

The installer puts `dapr.exe` in `C:\dapr` and adds `C:\dapr` to the user PATH. A terminal that is already open keeps the old PATH, the same way an old terminal misses `java` after step 1. Close it, open a new one, and confirm the CLI before `dapr init` or any `run-*.ps1` script:

```powershell
dapr version
```

You should see a CLI version. Then initialize without Docker and start the two local services:

```powershell
dapr init --slim
.\scripts\start-dapr-services.ps1
```

`--slim` installs the sidecar, the scheduler, and the placement service on disk. It does not start them. `dapr run` still calls the scheduler on `localhost:6060` and placement on `localhost:6050`. The script starts those two processes. These samples do not publish jobs or use actors. The processes are here so the sidecar logs stay quiet.

3. Start Kafka from the new terminal in step 1, and leave that window open. The script calls `java` to launch the broker. The first run downloads the Apache Kafka 4.4.0 binaries into `.tools\` (about 120 MB).

```powershell
java -version
.\scripts\start-kafka-native.ps1
```

The broker listens on `localhost:9092`. That is already the address in `components/kafka-pubsub.yaml`.

### When virtualization is available

```powershell
winget install Dapr.CLI
dapr init
docker compose up -d
```

`dapr init` pulls placement, scheduler, and Redis containers. Redis is unused here. Wait until `docker compose ps` shows the broker as healthy, then continue with Lesson 1.

## Lesson 1 — Publish, and see who is listening

Open four new terminals in the repo root. Each one must see `dapr` on PATH. In a terminal opened before `winget install Dapr.CLI`, run `dapr version` first. If that command is not found, close the terminal and open another. Then:

```powershell
dapr version
.\scripts\run-checkout.ps1
.\scripts\run-inventory.ps1
.\scripts\run-notification.ps1
.\scripts\run-billing.ps1
```

Each command starts the ASP.NET app and a sidecar. The flags are explained in `scripts/run-app.ps1`.

Open http://localhost:5001 and publish an order. Or:

```powershell
.\scripts\place-order.ps1 -CustomerId cust-42 -Sku WIDGET -Quantity 2 -Amount 19.99
```

Checkout's console logs a publish. Inventory, Notification, and Billing each log the same order. That is fan-out: three app ids, three consumer groups, three copies.

The publish call is the whole Kafka API this app uses:

```csharp
await dapr.PublishEventAsync(Topics.PubSub, Topics.Orders, order, metadata, cancellationToken);
```

`Topics.PubSub` is `"kafka-pubsub"`, matching the YAML name. `Topics.Orders` is the topic. `order` is serialized as JSON. `metadata` carries the partition key.

Start the apps with the scripts. A plain `dotnet run` has no sidecar, and the publish returns HTTP 503.

## Lesson 2 — How a subscriber is registered

Look at `src/Inventory/Program.cs`. Three lines do the Dapr work.

1. `app.UseCloudEvents()` unwraps the envelope so the action receives `OrderSubmitted`.
2. `app.MapSubscribeHandler()` exposes `GET /dapr/subscribe`. On startup the sidecar calls that route, reads the topic list, and joins the consumer group.
3. `.WithTopic(Topics.PubSub, Topics.Orders)` adds `orders` to that list and routes deliveries to `POST /orders`.

The sidecar sends the order as an HTTP POST. Your return value is the ack:

| Response | Meaning |
| --- | --- |
| 2xx | Success. The consumer group commits the offset. |
| 404 | Drop. The message is skipped. |
| Anything else, including 500 | Retry, using the resiliency policy if one is in scope. |

Inventory and Notification always return 200.

## Lesson 3 — Look at the bytes Kafka stored

The handlers see a C# record. Kafka stores a CloudEvent. After at least one publish:

```powershell
.\scripts\peek-orders.ps1
```

You should see JSON with `specversion`, `type`, `source`, `id`, and a `data` object that is the order. That envelope is what makes the same topic usable from another language. The subscriber middleware hands you `data` only.

## Lesson 4 — Partition key and ordering

Checkout sets `partitionKey` to the customer id. Kafka hashes that key onto one of the three partitions. Orders for `cust-42` stay in order on that partition. Orders for `cust-99` can land on a different partition and be handled in parallel.

Try:

```powershell
.\scripts\place-order.ps1 -CustomerId cust-42 -Sku WIDGET
.\scripts\place-order.ps1 -CustomerId cust-99 -Sku GADGET
```

Ordering is per partition. A single topic-wide order is not something Kafka gives you, and Dapr does not add one.

## Lesson 5 — Competing consumers

Fan-out is different app ids. Competing consumers are the same app id, on purpose.

`scripts/run-inventory-2.ps1` starts a second Inventory process with app id `inventory` and a different port. Both sidecars use consumer group `inventory`. Kafka assigns the three partitions across the two members. Each order is reserved once, by whichever instance owns that partition.

Publish several orders with different customer ids. The two Inventory consoles print `[inventory-a]` and `[inventory-b]`. The same customer keeps hitting the same instance, because the partition key never changes for that customer.

Notification still prints every order. Its consumer group is separate, so the split inside Inventory does not affect it.

```mermaid
flowchart LR
  topic["topic orders · 3 partitions"]
  topic --> inventory["consumer group inventory"]
  topic --> notification["consumer group notification"]
  inventory --> a["inventory-a"]
  inventory --> b["inventory-b"]
  notification --> n["notification"]
```

## Lesson 6 — Retry and the dead-letter topic

Publish SKU `POISON` from the page, or:

```powershell
.\scripts\place-order.ps1 -CustomerId cust-42 -Sku POISON -Amount 5
```

Inventory and Notification still succeed. Billing returns HTTP 500. `components/resiliency.yaml` is scoped to app id `billing`: retry three more times, two seconds apart. The Billing console shows the warning on each attempt.

The subscription in `src/Billing/Program.cs` sets `DeadLetterTopic` to `orders-deadletter`. When the retries are spent, the sidecar publishes the original order there and commits the offset on `orders`, so the partition keeps moving. Billing's `/deadletter` route logs that order as an error.

A dead letter is for a message you have given up on automatically. A person, or another process, looks at it. Returning 200 from `/deadletter` acks that copy too.

## What you change when you leave Kafka

Keep the C#. Replace `components/kafka-pubsub.yaml` with another `pubsub.*` component that still has `metadata.name: kafka-pubsub`. Publishers and subscribers keep calling that name. Partition-key behavior is specific to the Kafka component. The publish and subscribe calls are the building block.

## Names you can ignore until a later lesson

This sample uses plaintext Kafka on localhost. A real cluster adds `authType` (`password`, `mtls`, `oidc`, or `awsiam`) and leaves TLS on. The same YAML file is where those fields go.

Also left out, all of them real Dapr Kafka features: bulk subscribe, Avro with a schema registry, producer transactions, and exactly-once consume-transform-produce. Learn the sidecar, the topic, the consumer group, and the ack first. Those features sit on top of the same component.

## If something is quiet

- Virtualization is off, so Docker will not start. Use `dapr init --slim` and `.\scripts\start-kafka-native.ps1`.
- `docker compose` cannot connect to the docker API. Start Docker Desktop, or switch to the native script above.
- `The Dapr CLI is not on PATH` or `dapr` is not recognized. The CLI is installed at `C:\dapr\dapr.exe`. Open a new terminal so it picks up the user PATH, run `dapr version`, then run the `run-*.ps1` script again. Install with `winget install Dapr.CLI` only when `C:\dapr\dapr.exe` is missing.
- Sidecar logs repeat "Failed to connect to scheduler host" or "Failed to connect to placement service". Run `.\scripts\start-dapr-services.ps1`. The lines already on screen stay there. New ones stop once the log says the scheduler stream connected.
- `Java is not on PATH` or `java` is not recognized when starting native Kafka. Install `Microsoft.OpenJDK.17`, open a new terminal, and run `java -version` before `.\scripts\start-kafka-native.ps1`. The JDK `bin` directory must be on PATH.
- Checkout returns 503. The app was started without `dapr run`, so nothing is listening for the SDK.
- Subscribers never log. Kafka is down, the subscriber script is not running, or the component name in C# and YAML differ.
- Publish fails with a message-size error. `maxMessageBytes` in the component must stay large enough for the CloudEvent. The Kafka default inside Dapr is 1024 bytes.
- Both Inventory instances print nothing new after a restart. Offsets are already committed for that consumer group. Publish another order. `initialOffset: oldest` only applies the first time a group reads a topic.
- Every Inventory message hits one instance. The topic has a single partition, or every order used the same customer id and therefore the same partition key.

## Layout

```
components/kafka-pubsub.yaml    Kafka connection used by every sidecar
components/resiliency.yaml      Billing retry policy
docker-compose.yml              Kafka broker, when Docker is available
scripts/start-kafka-native.ps1  Kafka broker as a Windows process, no virtualization
scripts/start-dapr-services.ps1 Scheduler and placement, so slim mode stops logging connection errors
scripts/                        dapr run wrappers, place-order, peek-orders
src/Contracts                   OrderSubmitted and the topic names
src/Checkout                    Publisher and the browser form
src/Inventory                   Subscriber, plus a second instance for competing consumers
src/Notification                Second subscriber, same topic
src/Billing                     Failure, retry, dead letter
```
