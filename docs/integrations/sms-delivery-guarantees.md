# SMS Delivery Guarantees

## 1. Delivery Semantics
*   **Protocol**: HTTP / GET/POST.
*   **Guarantee**: Best effort (At-most-once).
*   **Tracking**: Provider returns a `MessageID` for status polling.

## 2. Operational Safety
*   Fire and forget for non-critical notifications.
*   Retry critical OTPs up to 3 times.
*   **Fallback**: User can request a voice call or secondary email if SMS fails.
