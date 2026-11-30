"""Lesson 09 — A dead-letter queue catches messages that keep failing.

A redrive policy says: after maxReceiveCount receives without a delete,
move the message to another queue.

The source queue is where the worker retries. The DLQ is where you inspect
poison messages instead of retrying them forever.
"""

from pathlib import Path
import json
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import (
    banner,
    cleanup,
    queue_arn,
    recreate_queue,
    require_emulator,
    step,
    client,
)

SOURCE = "lab-payments"
DLQ = "lab-payments-dlq"

banner("Lesson 09 — Dead-letter queue")
require_emulator()
sqs = client()

dlq_url = recreate_queue(DLQ)
source_url = recreate_queue(SOURCE)
policy = json.dumps({"deadLetterTargetArn": queue_arn(dlq_url), "maxReceiveCount": 3})
sqs.set_queue_attributes(QueueUrl=source_url, Attributes={"RedrivePolicy": policy})
print("Redrive policy: move the message to the DLQ after 3 receives")

step("Send one poison message")
sqs.send_message(QueueUrl=source_url, MessageBody="amount=not-a-number")

step("Receive it 3 times and never delete it")
for attempt in range(1, 4):
    response = sqs.receive_message(
        QueueUrl=source_url,
        MaxNumberOfMessages=1,
        WaitTimeSeconds=2,
        VisibilityTimeout=30,
        MessageSystemAttributeNames=["ApproximateReceiveCount"],
    )
    messages = response.get("Messages", [])
    if not messages:
        print(f"attempt {attempt}: source queue has nothing visible")
        continue
    message = messages[0]
    count = message["Attributes"]["ApproximateReceiveCount"]
    print(f"attempt {attempt}: ApproximateReceiveCount={count}. Worker refuses it.")
    sqs.change_message_visibility(
        QueueUrl=source_url,
        ReceiptHandle=message["ReceiptHandle"],
        VisibilityTimeout=0,
    )

step("Receive once more. The count is now over the limit, so the source queue gives it up")
after = sqs.receive_message(
    QueueUrl=source_url,
    MaxNumberOfMessages=1,
    WaitTimeSeconds=1,
)
print(f"source queue returned {len(after.get('Messages', []))} message(s)")

step("Look in the dead-letter queue")
dead = sqs.receive_message(
    QueueUrl=dlq_url,
    MaxNumberOfMessages=1,
    WaitTimeSeconds=2,
    MessageSystemAttributeNames=["ApproximateReceiveCount"],
).get("Messages", [])
if dead:
    print(f"DLQ received: {dead[0]['Body']}")
    print(f"receive count: {dead[0]['Attributes']['ApproximateReceiveCount']}")
    print("The worker was not given the message again. It is waiting in the DLQ.")
    sqs.delete_message(QueueUrl=dlq_url, ReceiptHandle=dead[0]["ReceiptHandle"])
else:
    print("DLQ is empty. The emulator may not have moved the message yet.")

print("\nFix the bad message, or alert a person. Do not put it back in a loop.")

cleanup(source_url)
cleanup(dlq_url)
