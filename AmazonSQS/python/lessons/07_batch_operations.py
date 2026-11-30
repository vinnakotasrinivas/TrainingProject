"""Lesson 07 — Batch APIs send, receive, or delete up to 10 messages per call.

Each entry has its own Id so you can tell successes from failures.
A batch can partially succeed: check Successful and Failed instead of
assuming the whole call worked.
"""

from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-orders"

banner("Lesson 07 — Batch send, receive, and delete")
require_emulator()
sqs = client()
url = recreate_queue(QUEUE)

step("Send 4 messages in one SendMessageBatch call")
entries = [
    {"Id": f"order-{index}", "MessageBody": f"order A-10{index}"}
    for index in range(4)
]
sent = sqs.send_message_batch(QueueUrl=url, Entries=entries)
print(f"successful: {len(sent.get('Successful', []))}")
print(f"failed:     {len(sent.get('Failed', []))}")
for item in sent.get("Successful", []):
    print(f"  id={item['Id']} messageId={item['MessageId']}")

step("Receive them in one call")
received = sqs.receive_message(
    QueueUrl=url,
    MaxNumberOfMessages=10,
    WaitTimeSeconds=1,
)
messages = received.get("Messages", [])
print(f"received {len(messages)}")

step("Delete them in one DeleteMessageBatch call")
deleted = sqs.delete_message_batch(
    QueueUrl=url,
    Entries=[
        {"Id": f"del-{index}", "ReceiptHandle": message["ReceiptHandle"]}
        for index, message in enumerate(messages)
    ],
)
print(f"deleted: {len(deleted.get('Successful', []))}")
print(f"failed:  {len(deleted.get('Failed', []))}")
print("On real AWS, one batch call is cheaper than 10 single calls.")

cleanup(url)
