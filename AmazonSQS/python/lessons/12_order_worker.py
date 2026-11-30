"""Lesson 12 — A small producer and consumer, using the pieces from earlier lessons.

The producer submits orders. The worker long-polls, reads the body, and
deletes only after the work succeeds. One bad order is left undeleted so
you can see it return on the next receive.
"""

from pathlib import Path
import json
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-order-pipeline"

banner("Lesson 12 — Order pipeline")
require_emulator()
sqs = client()
url = recreate_queue(QUEUE, {"VisibilityTimeout": "2"})

orders = [
    {"orderId": "A-100", "item": "keyboard", "ok": True},
    {"orderId": "A-101", "item": "mouse", "ok": True},
    {"orderId": "A-102", "item": "cable", "ok": False},
    {"orderId": "A-103", "item": "monitor", "ok": True},
]

step("Producer submits 4 orders")
for order in orders:
    sqs.send_message(QueueUrl=url, MessageBody=json.dumps(order))
    print(f"  queued {order['orderId']}")

step("Worker drains the queue")
done: list[str] = []
retried: list[str] = []
idle_polls = 0

while idle_polls < 2:
    response = sqs.receive_message(
        QueueUrl=url,
        MaxNumberOfMessages=1,
        WaitTimeSeconds=2,
        VisibilityTimeout=2,
    )
    messages = response.get("Messages", [])
    if not messages:
        idle_polls += 1
        continue
    idle_polls = 0
    message = messages[0]
    order = json.loads(message["Body"])
    if not order["ok"] and order["orderId"] not in retried:
        print(f"  {order['orderId']} failed. Leaving it for a retry.")
        retried.append(order["orderId"])
        continue
    print(f"  {order['orderId']} shipped ({order['item']})")
    sqs.delete_message(QueueUrl=url, ReceiptHandle=message["ReceiptHandle"])
    done.append(order["orderId"])

print(f"\nshipped: {done}")
print(f"needed a retry: {retried}")
print("The failed order was delivered twice because the first attempt did not delete it.")

cleanup(url)
