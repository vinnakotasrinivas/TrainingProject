"""Lesson 05 — Long polling waits for a message instead of returning empty.

WaitTimeSeconds=0 is a short poll: one look, then return.
WaitTimeSeconds=1..20 is a long poll: the call stays open until a message
arrives or the wait ends.

On real AWS, long polling cuts empty receives and the bill that comes with them.
"""

from pathlib import Path
import sys
import threading
import time

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-orders"

banner("Lesson 05 — Short poll vs long poll")
require_emulator()
sqs = client()
url = recreate_queue(QUEUE)

step("Short poll on an empty queue")
started = time.perf_counter()
short = sqs.receive_message(QueueUrl=url, MaxNumberOfMessages=1, WaitTimeSeconds=0)
short_elapsed = time.perf_counter() - started
print(f"returned in {short_elapsed:.2f}s with {len(short.get('Messages', []))} messages")

step("Long poll, and a producer sends a message 3 seconds later")


def send_later() -> None:
    time.sleep(3)
    sqs.send_message(QueueUrl=url, MessageBody="packed and ready")
    print("producer: sent 'packed and ready'")


threading.Thread(target=send_later, daemon=True).start()
started = time.perf_counter()
long = sqs.receive_message(QueueUrl=url, MaxNumberOfMessages=1, WaitTimeSeconds=15)
long_elapsed = time.perf_counter() - started
messages = long.get("Messages", [])
print(f"returned in {long_elapsed:.2f}s with {len(messages)} message(s)")
if messages:
    print(f"body: {messages[0]['Body']}")
    sqs.delete_message(QueueUrl=url, ReceiptHandle=messages[0]["ReceiptHandle"])

print(
    "\nThe long poll did not sit for the full 15 seconds. "
    "It returned as soon as the message arrived."
)

cleanup(url)
