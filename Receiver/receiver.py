import json
import signal
import sys
from azure.servicebus import ServiceBusClient

CONNECTION_STR = "Endpoint=sb://localhost;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=SAS_KEY_VALUE;UseDevelopmentEmulator=true;"
TOPIC_NAME = "topic.1"
SUBSCRIPTION_NAME = "subscription.3"  # subscription.3 has no filter rules, so it receives all messages


def handle_message(msg):
    """Process a received message."""
    body = str(msg)
    print(f"  Message ID : {msg.message_id}")
    print(f"  Subject    : {msg.subject}")
    print(f"  Body       : {body}")

    try:
        payload = json.loads(body)
        print(f"  Parsed JSON: {json.dumps(payload, indent=2)}")
    except (json.JSONDecodeError, TypeError):
        pass

    print("-" * 50)


def main():
    print(f"Connecting to topic '{TOPIC_NAME}', subscription '{SUBSCRIPTION_NAME}'...")
    print("Waiting for messages. Press Ctrl+C to exit.\n")

    with ServiceBusClient.from_connection_string(CONNECTION_STR) as client:
        with client.get_subscription_receiver(
            topic_name=TOPIC_NAME,
            subscription_name=SUBSCRIPTION_NAME,
        ) as receiver:

            def shutdown(sig, frame):
                print("\nShutting down receiver...")
                sys.exit(0)

            signal.signal(signal.SIGINT, shutdown)
            signal.signal(signal.SIGTERM, shutdown)

            while True:
                messages = receiver.receive_messages(
                    max_message_count=10,
                    max_wait_time=5,  # seconds
                )

                if not messages:
                    continue

                print(f"Received {len(messages)} message(s):\n")
                for msg in messages:
                    handle_message(msg)
                    receiver.complete_message(msg)


if __name__ == "__main__":
    main()
