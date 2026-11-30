"""Lesson 10 — FIFO queues keep order inside a message group and drop duplicates.

The queue name must end in .fifo.
MessageGroupId is required. Messages that share a group are delivered in order.
Different groups are independent, so workers can process them in parallel.

MessageDeduplicationId stops the same send from landing twice inside a
5-minute window. A duplicate SendMessage succeeds but does not enqueue again.
"""

from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-orders.fifo"

banner("Lesson 10 — FIFO order and deduplication")
require_emulator()
sqs = client()
url = recreate_queue(
    QUEUE,
    {"FifoQueue": "true", "ContentBasedDeduplication": "false"},
)

step("Send ordered events for two customers")
for group, steps in (
    ("customer-A", ("created", "paid", "shipped")),
    ("customer-B", ("created", "cancelled")),
):
    for index, name in enumerate(steps, start=1):
        sqs.send_message(
            QueueUrl=url,
            MessageBody=f"{group}:{name}",
            MessageGroupId=group,
            MessageDeduplicationId=f"{group}-{index}",
        )
        print(f"  sent {group}:{name}")

step("Receive one at a time. Order holds inside each group")
seen: dict[str, list[str]] = {}
while True:
    response = sqs.receive_message(
        QueueUrl=url,
        MaxNumberOfMessages=1,
        WaitTimeSeconds=1,
        MessageSystemAttributeNames=["MessageGroupId"],
        VisibilityTimeout=30,
    )
    messages = response.get("Messages", [])
    if not messages:
        break
    message = messages[0]
    group = message["Attributes"]["MessageGroupId"]
    seen.setdefault(group, []).append(message["Body"])
    print(f"  {group} -> {message['Body']}")
    sqs.delete_message(QueueUrl=url, ReceiptHandle=message["ReceiptHandle"])

for group, bodies in seen.items():
    print(f"{group} order: {', '.join(bodies)}")

step("Send the same deduplication id twice")
first = sqs.send_message(
    QueueUrl=url,
    MessageBody="customer-A:paid",
    MessageGroupId="customer-A",
    MessageDeduplicationId="payment-100",
)
second = sqs.send_message(
    QueueUrl=url,
    MessageBody="customer-A:paid",
    MessageGroupId="customer-A",
    MessageDeduplicationId="payment-100",
)
print(f"first MessageId:    {first['MessageId']}")
print(f"second MessageId:   {second['MessageId']}")

received = sqs.receive_message(QueueUrl=url, MaxNumberOfMessages=10, WaitTimeSeconds=1)
messages = received.get("Messages", [])
print(f"messages actually queued: {len(messages)}")
print("The second send was accepted, and the queue still holds one copy.")
for message in messages:
    sqs.delete_message(QueueUrl=url, ReceiptHandle=message["ReceiptHandle"])

print("\nFIFO is for ordered work such as one customer's order events.")
print("Standard queues are for independent work at higher throughput.")

cleanup(url)
