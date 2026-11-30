"""Lesson 06 — Attributes are metadata. The body is the payload.

Consumers can filter or route on attributes without parsing the body.
Each attribute has a type: String, Number, or Binary.
Ask for them on receive with MessageAttributeNames. Otherwise SQS omits them.
"""

from pathlib import Path
import json
import sys
import time

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-orders"

banner("Lesson 06 — Message attributes")
require_emulator()
sqs = client()
url = recreate_queue(QUEUE)

body = json.dumps({"orderId": "A-100", "item": "keyboard"})

step("Send a body plus attributes")
sqs.send_message(
    QueueUrl=url,
    MessageBody=body,
    MessageAttributes={
        "eventType": {"DataType": "String", "StringValue": "OrderPlaced"},
        "amount": {"DataType": "Number", "StringValue": "79.99"},
    },
)

step("Receive without asking for attributes")
plain = sqs.receive_message(
    QueueUrl=url,
    MaxNumberOfMessages=1,
    WaitTimeSeconds=1,
    VisibilityTimeout=2,
)["Messages"][0]
print(f"body:       {plain['Body']}")
print(f"attributes: {plain.get('MessageAttributes', {})}")

step("Wait for visibility to expire, then ask for every attribute")
time.sleep(3)
rich = sqs.receive_message(
    QueueUrl=url,
    MaxNumberOfMessages=1,
    WaitTimeSeconds=1,
    MessageAttributeNames=["All"],
)["Messages"][0]
for name, value in rich["MessageAttributes"].items():
    print(f"  {name}: {value['StringValue']} ({value['DataType']})")
sqs.delete_message(QueueUrl=url, ReceiptHandle=rich["ReceiptHandle"])

print("\nUse attributes for routing. Keep the business document in the body.")

cleanup(url)
