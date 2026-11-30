"""SQS client pointed at the local Moto emulator."""

from __future__ import annotations

import os
import sys
from functools import lru_cache

import boto3
from botocore.exceptions import ClientError

ENDPOINT_URL = os.environ.get("SQS_ENDPOINT_URL", "http://localhost:9324")
REGION = os.environ.get("AWS_DEFAULT_REGION", "us-east-1")

MISSING_QUEUE_CODES = {
    "AWS.SimpleQueueService.NonExistentQueue",
    "QueueDoesNotExist",
}


@lru_cache(maxsize=1)
def client():
    """Return a boto3 SQS client. Credentials are dummy values for the emulator."""
    return boto3.client(
        "sqs",
        region_name=REGION,
        endpoint_url=ENDPOINT_URL,
        aws_access_key_id=os.environ.get("AWS_ACCESS_KEY_ID", "local"),
        aws_secret_access_key=os.environ.get("AWS_SECRET_ACCESS_KEY", "local"),
    )


def banner(title: str) -> None:
    line = "=" * 68
    print(f"\n{line}\n{title}\n{line}")


def step(message: str) -> None:
    print(f"\n>> {message}")


def _missing_queue(exc: ClientError) -> bool:
    return exc.response.get("Error", {}).get("Code") in MISSING_QUEUE_CODES


def require_emulator() -> None:
    try:
        client().list_queues()
    except Exception as exc:
        print(f"Cannot reach the SQS emulator at {ENDPOINT_URL}")
        print("Start it with:  .\\.venv\\Scripts\\python.exe -m moto.server -H 127.0.0.1 -p 9324")
        print(f"Detail: {exc}")
        sys.exit(1)


def delete_queue_if_exists(name: str) -> None:
    sqs = client()
    try:
        url = sqs.get_queue_url(QueueName=name)["QueueUrl"]
    except ClientError as exc:
        if _missing_queue(exc):
            return
        raise
    sqs.delete_queue(QueueUrl=url)


def create_queue(name: str, attributes: dict[str, str] | None = None) -> str:
    params: dict = {"QueueName": name}
    if attributes:
        params["Attributes"] = attributes
    url = client().create_queue(**params)["QueueUrl"]
    print(f"queue: {name}")
    print(f"url:   {url}")
    return url


def recreate_queue(name: str, attributes: dict[str, str] | None = None) -> str:
    delete_queue_if_exists(name)
    return create_queue(name, attributes)


def queue_arn(url: str) -> str:
    attrs = client().get_queue_attributes(QueueUrl=url, AttributeNames=["QueueArn"])
    return attrs["Attributes"]["QueueArn"]


def cleanup(url: str) -> None:
    if os.environ.get("KEEP_QUEUES") == "1":
        print("\nKEEP_QUEUES=1, so the queue is still in the emulator.")
        return
    client().delete_queue(QueueUrl=url)
    print("\nCleaned up the queue. Set KEEP_QUEUES=1 to leave it in the emulator.")
