# Advanced Demo Questions With Answers

## 1) Two managers click approve at the same time. How do you prevent double-approval and duplicate EMI generation?
Answer: Enforce optimistic concurrency (`rowversion`) on `Loan`, wrap approve + EMI generation in one transaction, and keep an idempotency guard (`EMI.AlreadyGenerated`) before inserting schedules.

## 2) If one manager approves and another rejects within milliseconds, which result should win, and how do you enforce it?
Answer: First committed valid transition wins. Second request should fail on concurrency token mismatch or invalid current status check.

## 3) How would you implement optimistic concurrency (`rowversion`) for loan decisions?
Answer: Add `byte[] RowVersion` with `[Timestamp]` to `Loan`, include it in update checks, catch `DbUpdateConcurrencyException`, return conflict response.

## 4) Which operations should be inside a DB transaction during approval flow?
Answer: Loan status update, manager attribution, approval timestamp, and EMI schedule generation should be atomic.

## 5) How do you make loan approval idempotent?
Answer: If loan is already approved/rejected, return conflict without re-processing. Also block duplicate EMI creation by checking existing schedules.

## 6) How do you prevent duplicate EMI schedules if retry happens after timeout?
Answer: Keep pre-check for existing schedules and add DB unique safety (e.g., unique on `LoanId + EMI_Num`).

## 7) How do you handle gateway success callback arriving twice for the same EMI payment?
Answer: Make payment write idempotent by checking schedule/payment status first; if already paid, return success/no-op.

## 8) If payment is successful in Razorpay but DB write fails, how do you reconcile?
Answer: Persist gateway identifiers, add reconciliation job/webhook reprocessing, and re-apply missing state updates idempotently.

## 9) Why is EMI computed from principal and not total loan amount?
Answer: EMI formula should use principal outstanding. `LoanAmount` here is total repayable, so EMI generation correctly uses `Principal_Amount`.

## 10) Show exact EMI formula and explain each variable with your code.
Answer: `EMI = P * R * (1+R)^N / ((1+R)^N - 1)` where `P=Principal_Amount`, `R=annualRate/12/100`, `N=TenureMonths`.

## 11) How do you handle rounding drift across 12/24/36 month schedules?
Answer: Use `decimal`, round per installment, and adjust final installment/principal balance reconciliation to avoid residual drift.

## 12) Why does remaining amount reduce by EMI amount, and where is fine accounted?
Answer: Current flow reduces `RemainingAmount` by EMI. Fine is tracked in overdue records and added at payment gateway order amount.

## 13) Explain your overdue fine formula (penalty + daily penal interest) with one example.
Answer: Penalty = `20% * EMI`; penal interest = `(36%/365) * EMI * overdueDays`; total fine = penalty + penal interest.

## 14) Is fine recalculated daily? How do you avoid over-charging or duplicate overdue entries?
Answer: Overdue job recalculates on overdue schedules; avoid duplication by using one active overdue record per schedule and idempotent update logic.

## 15) Why is NPA set after >90 overdue days, and what is the reversal rule?
Answer: It’s a risk-control threshold for severe delinquency. Reversal policy should be explicit (manual/admin or rule-based once dues cleared).

## 16) How do you ensure timezone consistency in EMI due-date and overdue calculations?
Answer: Standardize all business computations to UTC (or one configured business timezone) and avoid mixing with local `DateTime.Today` in reports.

## 17) If business changes penalty from 20% to 15%, where should config live?
Answer: Move penalty and penal-interest rates to configuration (`appsettings`/DB table) and inject via options, not hardcoded constants.

## 18) How would you expose all this logic safely to a mobile app without breaking existing web clients?
Answer: Reuse same API contracts where possible, add versioned endpoints/DTOs only when needed, keep business logic server-side.

## 19) What API versioning strategy would you use when mobile needs different DTOs?
Answer: Introduce `v2` endpoints or media-type versioning, preserve `v1` behavior for web until migration completes.

## 20) How would auth change for mobile (refresh token storage, biometrics, token rotation)?
Answer: Use secure keychain/keystore storage, short-lived access token, rotating refresh token, optional biometric gate for local unlock.

## 21) Which endpoints are most sensitive for mobile and need extra ownership checks?
Answer: Payment, loan detail, EMI schedule, profile updates, and manager/admin actions; validate both role and resource ownership.

## 22) How would you reduce payload size for mobile dashboards and EMI screens?
Answer: Use lightweight DTOs, pagination, selective fields, cached summaries, and avoid heavy nested payloads.

## 23) How would you make offline-tolerant EMI status in mobile (sync + conflict handling)?
Answer: Cache read data locally, queue actions with idempotency keys, and resolve on sync using server state as source of truth.

## 24) What telemetry/logs would you add to debug production payment disputes?
Answer: Correlation ID, loanId, scheduleId, gateway order/payment IDs, state transitions, retry attempts, and reconciliation outcomes.

## 25) If you had to harden one thing first before mobile launch, what would it be and why?
Answer: Concurrency + idempotency around approve/payment flows, because financial correctness and duplicate processing are highest risk.
