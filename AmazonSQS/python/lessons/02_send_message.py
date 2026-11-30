"""Lesson 02 — A producer sends a message body and gets back a MessageId.

The body is a string. Applications usually put JSON in it.
SQS does not look inside the body.
"""

from pathlib import Path
import json
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-orders"

banner("Lesson 02 — Send a message")
require_emulator()
url = recreate_queue(QUEUE)

order = {"orderId": "A-100", "item": "keyboard", "qty": 1}
body = json.dumps(order)

step("Send one message")
response = client().send_message(QueueUrl=url, MessageBody=body)

print(f"MessageId: {response['MessageId']}")
print(f"MD5 of body: {response['MD5OfMessageBody']}")
print("Body you sent:")
print(f"  {body}")

depth = client().get_queue_attributes(
    QueueUrl=url, AttributeNames=["ApproximateNumberOfMessages"]
)["Attributes"]["ApproximateNumberOfMessages"]
print(f"\nMessages waiting in the queue: {depth}")
print("The message stays there until a consumer receives it and deletes it.")

cleanup(url)
