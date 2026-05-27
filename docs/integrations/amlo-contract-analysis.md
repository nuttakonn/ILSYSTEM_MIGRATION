# AMLO Contract Analysis

## 1. Request/Response Mapping
*   **Protocol**: REST / JSON.
*   **Endpoint**: `POST /api/v1/blacklist/check`.
*   **Payload**: `citizen_id`, `first_name`, `last_name`.
*   **Response**: `is_blacklisted` (bool), `reason_code` (string), `reference_no` (string).

## 2. Timeout Semantics
*   **Expectation**: High performance (< 2 seconds).
*   **Timeout**: 5 seconds.

## 3. Retry Safety
*   **Safe**: Safe to retry multiple times as it is a read-only check.
*   **Strategy**: Exponential backoff (1s, 2s, 4s).

## 4. Reconciliation Requirements
*   None. AMLO checks are point-in-time.
*   Audit log of the check must be stored with the loan application draft.

## 5. Operational Fallback Behavior
*   **Fail Closed**: If AMLO is unreachable, the customer cannot be created, and the loan application cannot be submitted.
*   **Manual Bypass**: Only authorized Senior Officers can bypass AMLO check in emergency situations (logged as a critical security override).
