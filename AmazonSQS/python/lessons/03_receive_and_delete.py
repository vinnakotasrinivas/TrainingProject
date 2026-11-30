"""Lesson 03 — Receive hides a message. Delete removes it.

Receive returns a ReceiptHandle. That handle is the token for DeleteMessage
and ChangeMessageVisibility. It is not the MessageId, and it changes every
time the message is received again.

SQS is at-least-once: if you do not delete, the message comes back.
"""

from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-orders"

banner("Lesson 03 — Receive, then delete")
require_emulator()
sqs = client()
url = recreate_queue(QUEUE)

step("Producer sends two orders")
for order_id in ("A-100", "A-101"):
    sqs.send_message(QueueUrl=url, MessageBody=f"order {order_id}")

step("Consumer receives up to 10 messages")
received = sqs.receive_message(
    QueueUrl=url,
    MaxNumberOfMessages=10,
    WaitTimeSeconds=1,
    VisibilityTimeout=30,
)
messages = received.get("Messages", [])
print(f"Received {len(messages)} message(s)")

for message in messages:
    print(f"  body:    {message['Body']}")
    print(f"  id:      {message['MessageId']}")
    print(f"  receipt: {message['ReceiptHandle'][:24]}...")
    sqs.delete_message(QueueUrl=url, ReceiptHandle=message["ReceiptHandle"])
    print("  deleted")

step("Receive again — the queue should be empty")
again = sqs.receive_message(QueueUrl=url, MaxNumberOfMessages=10, WaitTimeSeconds=1)
print(f"Received {len(again.get('Messages', []))} message(s)")
print("Delete is what finishes the job. Receive alone only hides the message.")

cleanup(url)
