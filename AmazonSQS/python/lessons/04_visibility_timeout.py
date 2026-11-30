"""Lesson 04 — Visibility timeout is the lock other consumers must respect.

After ReceiveMessage, the message is in-flight. Other consumers cannot see it
until the timeout ends, or until you delete it.

If the worker crashes before DeleteMessage, the timeout expires and SQS
delivers the message again. That is how retries work.
"""

from pathlib import Path
import sys
import time

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-orders"
TIMEOUT_SECONDS = 5

banner("Lesson 04 — Visibility timeout")
require_emulator()
sqs = client()
url = recreate_queue(QUEUE)

sqs.send_message(QueueUrl=url, MessageBody="payment for order A-100")

step(f"First receive. The message is hidden for {TIMEOUT_SECONDS} seconds")
first = sqs.receive_message(
    QueueUrl=url,
    MaxNumberOfMessages=1,
    WaitTimeSeconds=1,
    VisibilityTimeout=TIMEOUT_SECONDS,
    MessageSystemAttributeNames=["ApproximateReceiveCount"],
)["Messages"][0]
print(f"body:          {first['Body']}")
print(f"receive count: {first['Attributes']['ApproximateReceiveCount']}")
receipt = first["ReceiptHandle"]

step("Second receive immediately — another worker would see nothing")
second = sqs.receive_message(QueueUrl=url, MaxNumberOfMessages=1, WaitTimeSeconds=1)
print(f"messages visible right now: {len(second.get('Messages', []))}")

step("Extend the lock with ChangeMessageVisibility, then let it expire")
sqs.change_message_visibility(
    QueueUrl=url,
    ReceiptHandle=receipt,
    VisibilityTimeout=TIMEOUT_SECONDS,
)
print(f"Lock refreshed for another {TIMEOUT_SECONDS} seconds. Waiting...")
time.sleep(TIMEOUT_SECONDS + 1)

step("Timeout expired and nobody deleted the message, so SQS delivers it again")
third = sqs.receive_message(
    QueueUrl=url,
    MaxNumberOfMessages=1,
    WaitTimeSeconds=1,
    VisibilityTimeout=30,
    MessageSystemAttributeNames=["ApproximateReceiveCount"],
)["Messages"][0]
print(f"body:          {third['Body']}")
print(f"receive count: {third['Attributes']['ApproximateReceiveCount']}")
print("The receipt handle is new. Always delete with the latest handle.")
sqs.delete_message(QueueUrl=url, ReceiptHandle=third["ReceiptHandle"])
print("deleted on the retry")

cleanup(url)
