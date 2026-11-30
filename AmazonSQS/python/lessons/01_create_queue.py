"""Lesson 01 — A queue is the named buffer producers and consumers share.

A queue URL is the address you pass to every later API call.
Attributes are the queue's settings: how long a message stays hidden
after a receive, how long it is retained, and so on.
"""

from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-orders"

banner("Lesson 01 — Create a queue and read its settings")
require_emulator()

step("Create a standard queue with a 45-second visibility timeout")
url = recreate_queue(QUEUE, {"VisibilityTimeout": "45"})

step("Read the settings SQS stored on the queue")
names = [
    "VisibilityTimeout",
    "DelaySeconds",
    "MaximumMessageSize",
    "MessageRetentionPeriod",
    "ReceiveMessageWaitTimeSeconds",
    "ApproximateNumberOfMessages",
]
attrs = client().get_queue_attributes(QueueUrl=url, AttributeNames=names)["Attributes"]
for name in names:
    print(f"  {name:<32} {attrs[name]}")

print(
    """
Remember:
  VisibilityTimeout          seconds a received message stays hidden
  DelaySeconds               seconds a new message waits before it can be received
  MessageRetentionPeriod     how long SQS keeps an unprocessed message
  ReceiveMessageWaitTimeSeconds  default long-poll wait for this queue
  The queue URL, not the queue name, is what send/receive/delete use
"""
)

cleanup(url)
