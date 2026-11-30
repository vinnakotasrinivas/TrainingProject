"""Lesson 08 — DelaySeconds keeps a new message invisible for a while.

Use it when the consumer should not start immediately. For example, wait
a few seconds so a related database write can commit.

The delay can be set on one message (0-900 seconds) or as the queue default.
"""

from pathlib import Path
import sys
import time

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-orders"
DELAY_SECONDS = 5

banner("Lesson 08 — Delayed messages")
require_emulator()
sqs = client()
url = recreate_queue(QUEUE)

step(f"Send a message that cannot be received for {DELAY_SECONDS} seconds")
sqs.send_message(
    QueueUrl=url,
    MessageBody="send the shipping email",
    DelaySeconds=DELAY_SECONDS,
)

step("Receive immediately")
early = sqs.receive_message(QueueUrl=url, MaxNumberOfMessages=1, WaitTimeSeconds=1)
print(f"messages available now: {len(early.get('Messages', []))}")

step(f"Wait {DELAY_SECONDS} seconds and receive again")
time.sleep(DELAY_SECONDS)
late = sqs.receive_message(QueueUrl=url, MaxNumberOfMessages=1, WaitTimeSeconds=1)
messages = late.get("Messages", [])
print(f"messages available after the delay: {len(messages)}")
if messages:
    print(f"body: {messages[0]['Body']}")
    sqs.delete_message(QueueUrl=url, ReceiptHandle=messages[0]["ReceiptHandle"])

print("\nDelay hides a message before the first receive.")
print("Visibility timeout hides it after a receive.")

cleanup(url)
