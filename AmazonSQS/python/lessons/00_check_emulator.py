"""Lesson 00 — Confirm the emulator is up before the SQS lessons."""

from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))

from sqs_lab.client import ENDPOINT_URL, banner, client, require_emulator

banner("Lesson 00 — Emulator check")
require_emulator()

queues = client().list_queues().get("QueueUrls", [])
print(f"Connected to {ENDPOINT_URL}")
print(f"Queues currently in the emulator: {len(queues)}")
for url in queues:
    print(f"  {url}")
print("\nNext: python lessons/01_create_queue.py")
