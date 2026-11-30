"""Lesson 11 — Competing consumers share a standard queue.

Several workers call ReceiveMessage on the same queue. SQS hands each
in-flight message to one worker. You scale by adding workers, not by
splitting the queue yourself.

Distribution is not a perfect split. What matters is that each message
is processed by one worker at a time.
"""

from pathlib import Path
from concurrent.futures import ThreadPoolExecutor
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import banner, cleanup, recreate_queue, require_emulator, step, client

QUEUE = "lab-jobs"

banner("Lesson 11 — Competing consumers")
require_emulator()
sqs = client()
url = recreate_queue(QUEUE)

step("Enqueue 6 independent jobs")
for number in range(1, 7):
    sqs.send_message(QueueUrl=url, MessageBody=f"job-{number}")


def worker(name: str) -> list[str]:
    handled: list[str] = []
    while True:
        response = sqs.receive_message(
            QueueUrl=url,
            MaxNumberOfMessages=1,
            WaitTimeSeconds=1,
            VisibilityTimeout=30,
        )
        messages = response.get("Messages", [])
        if not messages:
            return handled
        message = messages[0]
        handled.append(message["Body"])
        print(f"  {name} processed {message['Body']}")
        sqs.delete_message(QueueUrl=url, ReceiptHandle=message["ReceiptHandle"])


step("Start two workers against one queue")
with ThreadPoolExecutor(max_workers=2) as pool:
    results = list(pool.map(worker, ("worker-1", "worker-2")))

print("\nWork split:")
for name, jobs in zip(("worker-1", "worker-2"), results):
    print(f"  {name}: {jobs or 'none'}")
print(f"total processed: {sum(len(jobs) for jobs in results)}")

cleanup(url)
