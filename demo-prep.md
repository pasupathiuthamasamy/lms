# LMS Demo Prep (Project-Specific Q&A)

This file is tailored to this repository. Each answer references concrete files so you can defend implementation choices during demo.

## 1) Architecture and Layering

### Q1. Why is the solution split into API, Web, and Core projects?
A: `LoanManagementSystem.Api` contains backend business/data logic, `LoanManagementSystem.Web` is Blazor WASM UI, and `LoanManagementSystem.Core` holds shared DTOs/enums/contracts. This avoids UI coupling to EF entities and keeps API contracts reusable.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Program.cs`, `LoanManagementSystem/src/LoanManagementSystem.Web/Program.cs`, `LoanManagementSystem/src/LoanManagementSystem.Core/LoanManagementSystem.Core.csproj`.

### Q2. Where is business logic implemented?
A: Mostly in service classes; controllers are thin and repositories are data access focused.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/ManagerService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/ManagerRepository.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/ManagerController.cs`.

### Q3. How are dependencies wired?
A: Via extension methods (`AddApplicationServices`, `AddSecurityServices`, JWT config) in `Program.cs`.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Extensions/ApplicationServiceExtensions.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Extensions/SecurityServiceExtensions.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Extensions/JwtConfiguration.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Program.cs`.

### Q4. Why store enums as strings in DB?
A: `AppDbContext` applies `EnumToStringConverter` globally, improving readability and reducing ambiguity in data inspection.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Data/AppDbContext.cs`.

### Q5. How are relationships/delete behaviors controlled?
A: `OnModelCreating` explicitly configures FK behaviors (`Restrict`, `Cascade`) per entity relation.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Data/AppDbContext.cs`.

## 2) Security and Auth

### Q6. What password hashing is used?
A: Argon2 via `IPasswordHasher` implementation.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Security/Implementation/Argon2PasswordHasher.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Extensions/SecurityServiceExtensions.cs`.

### Q7. How is JWT auth enforced?
A: JWT bearer is configured with issuer/audience/signing key and role-based `[Authorize]` on controllers/actions.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Extensions/JwtConfiguration.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/ManagerController.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/UserController.cs`.

### Q8. How are refresh tokens handled?
A: Refresh token is generated, hashed with SHA-256 before DB persistence, and sent in HttpOnly cookie.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/AuthService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Helpers/AuthHelper.cs`.

### Q9. How is logout implemented?
A: API marks refresh token revoked and client clears local auth state.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/AuthService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Web/Services/AuthApiService.cs`.

### Q10. How does client auto-refresh access token?
A: `AuthTokenHandler` intercepts 401, calls `api/auth/refresh`, retries original request once.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Web/Services/AuthTokenHandler.cs`.

### Q11. How is role-based UI gating done?
A: `RoleGuard.razor` checks auth state and allowed roles and redirects unauthorized users.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Web/Shared/RoleGuard.razor`, `LoanManagementSystem/src/LoanManagementSystem.Web/States/AuthState.cs`.

## 3) Loan Application and Underwriting

### Q12. What checks happen before loan submission?
A: User exists, KYC complete, no active NPA, CIBIL threshold, active-loan limit, no duplicate active same loan type.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/LoanService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/LoanRepository.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/UserRepository.cs`.

### Q13. How are amount fields defined?
A: `Principal_Amount` is principal, `LoanAmount` is total repayable (principal + interest), `RemainingAmount` tracks outstanding.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Models/Loan.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/LoanService.cs`.

### Q14. How is EMI/math computed during submission?
A: EMI formula with monthly rate, rounded and iterated to estimate total interest and total loan amount.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/LoanService.cs`.

### Q15. How are education-loan nominees handled?
A: For education loans, nominee details are required and persisted with generated `NomineeId`.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/LoanService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Models/NomineeDetails.cs`.

## 4) KYC and Document Flow

### Q16. What happens on KYC submit?
A: User profile + KYC details update to `InProgress` and documents are saved/updated under user folders.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/KycService.cs`.

### Q17. Where are document files physically stored?
A: Under API `wwwroot/documents/{DocumentType}` with generated filenames.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/KycService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/DocumentService.cs`.

### Q18. How does manager approve/reject KYC?
A: Manager updates document verification, updates user/KYC status, and writes verifier metadata.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/ManagerKycRepository.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/ManagerController.cs`.

### Q19. How is KYC status shown in user profile robustly?
A: `GetUserKycStatusAsync` has fallback behavior if KYC row is missing/invalid.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/KycService.cs`.

### Q20. How are manager-view documents fetched?
A: Loan + KYC docs are merged, deduplicated, then loaded as bytes from disk.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/ManagerService.cs`.

## 5) Manager Loan Decisions

### Q21. What validations happen before manager approval?
A: Loan exists, not already approved/rejected, in valid state, all documents verified.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/ManagerService.cs`.

### Q22. What happens after approval?
A: Status/manager metadata are updated and EMI schedule generation is invoked.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/ManagerService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q23. What happens on rejection?
A: Loan is moved to `Rejected`, remarks stored, manager+timestamp recorded.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/ManagerService.cs`.

### Q24. Why use `ApprovedByManagerId` for rejected loans too?
A: It tracks actor identity for both outcomes and enables manager analytics/activity attribution.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/ManagerService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/ManagerKycRepository.cs`.

## 6) EMI Schedules and Payments

### Q25. How are EMI schedules generated?
A: Uses principal, interest rate, tenure; computes per-installment principal/interest and due dates.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q26. Why does first due date differ for education loans?
A: Education loan flow defers repayment start (adds grace period).
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q27. What checks are done before EMI payment?
A: Loan active, not NPA, schedule belongs to loan, not already paid, no previous unpaid EMI.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q28. How does payment affect loan status?
A: EMI marked paid, remaining amount reduced, and loan moves to `Closed` if all EMIs are paid.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q29. How is overdue fine included in gateway order?
A: Active overdue fine is added to EMI amount during order creation.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentGatewayService.cs`.

### Q30. How is payment verification handled?
A: Gateway signature is verified via Razorpay service.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/PaymentGatewayController.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentGatewayService.cs`.

## 7) Overdue and NPA

### Q31. How are overdue charges applied?
A: Hangfire scheduled job triggers overdue service periodically.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Jobs/LoanOverdueJob.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Program.cs`.

### Q32. When is NPA flagged in payment flow?
A: If there is unpaid EMI older than threshold (>90 days), loan can be marked NPA.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

## 8) Dashboard and Reporting (Manager/Admin)

### Q33. What does manager dashboard aggregate?
A: Loan status counts, customer counts, overdue, pending KYC, recent approvals, and disbursement trend.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/ManagerService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/DashboardRepository.cs`.

### Q34. Why principal-only disbursement metrics?
A: Disbursement should represent released principal, not repayable total (`LoanAmount`).
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/DashboardRepository.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/AdminOverviewRepository.cs`.

### Q35. How is manager profile amount computed now?
A: Principal-only sum for manager-attributed loans in approved/active/closed statuses.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/ManagerKycRepository.cs`.

### Q36. How is manager recent activity amount displayed?
A: Activity messages use principal amount values.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/ManagerKycRepository.cs`.

### Q37. What does admin overview include beyond manager overview?
A: Also includes 7-day pending/approved/rejected segmentation and broader top-level KPIs.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/AdminService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/AdminOverviewRepository.cs`.

### Q38. How are manager-performance analytics produced?
A: Aggregates KYC + loan actions in a time window grouped by manager and normalized status buckets.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/AdminAnalyticsRepository.cs`.

### Q39. How are admin reports generated (loanflow/loantypes/payments/kyc/amounts)?
A: Service computes time-window summaries and trends from repository data.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/AdminReportService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/AdminReportsController.cs`.

## 9) API Surface and Endpoints

### Q40. What are key manager endpoints during demo?
A: `dashboard-overview`, `loans`, approve/reject, KYC stats/actions, profile, activities.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/ManagerController.cs`.

### Q41. What are key customer endpoints during demo?
A: Dashboard summary, loan status timeline, profile update, KYC submit/status, EMI schedule/payment.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/UserController.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/KycController.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/PaymentController.cs`.

### Q42. What are key admin endpoints during demo?
A: Dashboard overview, customer lists/filter/sort, manager CRUD, reports, manager analytics.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/AdminDashboardController.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/AdminController.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/AdminReportsController.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/AdminAnalyticsController.cs`.

## 10) Data Access and Query Quality

### Q43. How do you reduce tracking overhead for read-heavy paths?
A: Use `AsNoTracking()` in many repository read queries.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/ManagerRepository.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/AdminRepository.cs`.

### Q44. Where are potential query hot spots?
A: Dashboard/report aggregations and payment schedule-with-fine projections with subqueries.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/DashboardRepository.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/PaymentRepository.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/AdminReportService.cs`.

### Q45. How are paginated APIs implemented?
A: Repositories return `PagedResult<T>` with pagination metadata.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Core/Results/PagedResult.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/ManagerRepository.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/AdminRepository.cs`.

## 11) Frontend Flow (Blazor WASM)

### Q46. How is API base URL configured in client?
A: From configuration (`Api:BaseUrl`/`ApiBaseUrl`) and required at startup.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Web/Program.cs`.

### Q47. How are customer loan/dashboard pages structured?
A: Route-based Razor pages call typed services (`DashboardService`, `PaymentService`, etc.).
Refs: `LoanManagementSystem/src/LoanManagementSystem.Web/Pages/Customer/Dashboard/Page.razor`, `LoanManagementSystem/src/LoanManagementSystem.Web/Pages/Customer/MyLoans/Page.razor`, `LoanManagementSystem/src/LoanManagementSystem.Web/Pages/Customer/Emi/Page.razor`, `LoanManagementSystem/src/LoanManagementSystem.Web/Services/DashboardService.cs`.

### Q48. How are manager/admin dashboards rendered?
A: Razor pages fetch API DTOs and draw charts via chart component options.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Web/Pages/Manager/Overview/Page.razor`, `LoanManagementSystem/src/LoanManagementSystem.Web/Pages/Admin/Overview/Page.razor`.

## 12) Known Tradeoffs and Improvement Topics (Be Ready)

### Q49. What would you improve first for production hardening?
A: Add stricter ownership checks on all resource endpoints, tighten upload validation, and add concurrency tokens on critical entities.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/*.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/DocumentService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Models/*.cs`.

### Q50. What is one metric definition conflict you already resolved?
A: Disbursement and manager branch amount were corrected from total repayable amounts to principal-only business definition.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/DashboardRepository.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/ManagerKycRepository.cs`.

---

## Quick 90-Second Demo Narrative

1. Auth and role routing: login -> role-specific dashboard.
2. Customer journey: KYC -> apply loan -> manager review -> EMI schedule -> payment.
3. Manager journey: verify docs/KYC, approve/reject loans, track KPIs/activities.
4. Admin journey: portfolio overview, manager analytics, report exports and trend monitoring.
5. Financial correctness highlight: principal-only disbursement metrics and status-aware aggregations.


## EMI & Fine Deep Dive (High-Probability Demo Questions)

### Q51. Explain EMI calculation in this project end-to-end.
A: EMI schedule is generated after loan approval in `PaymentService.GenerateEmiAsync`. It uses `Principal_Amount` as principal (`P`), monthly rate `R = InterestRate / 12 / 100`, tenure `N`, and standard EMI formula. For each installment, it stores `EmiAmount`, `PrincipalAmount`, and `InterestAmount` in `RepaymentSchedules`.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q52. Why EMI is based on principal and not loan total amount?
A: `LoanAmount` in this system represents repayable total (principal + interest), while EMI formula should start from principal outstanding. So generation uses `Principal_Amount` by design.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Models/Loan.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q53. How are due dates decided for EMIs?
A: For regular loans, first due date is set to the 8th day with a future offset; for Education Loan, it uses selected EMI start month and applies a 6-month grace offset. Subsequent due dates are monthly increments.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q54. What validations run before paying an EMI?
A: System validates loan exists, loan is `Active`, not NPA, schedule exists, schedule belongs to loan, EMI is unpaid, and all previous EMI numbers are cleared (no out-of-order payment).
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q55. How is payment ordering enforced (no skipping EMIs)?
A: Before payment, service checks if any lower `EMI_Num` is unpaid. If yes, payment is rejected with `EMI.PreviousUnpaid`.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentGatewayService.cs`.

### Q56. What exactly is the overdue fine formula?
A: Overdue service computes:
- Penalty amount = `20% * EMI`
- Penal interest = `(36% / 365) * EMI * overdueDays`
- Total fine = `penalty + penal interest`
These are persisted in `LoanOverdues`.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/LoanOverdueService.cs`.

### Q57. Where is fine added to payable amount?
A: In payment gateway order creation, if overdue is active for that schedule and due date passed, `TotalFineAmount` is added on top of EMI order amount.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentGatewayService.cs`.

### Q58. Does EMI payment mark overdue as cleared?
A: Yes. On successful payment, active overdue row is marked inactive and status moved to `Paid`.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q59. How does remaining loan amount reduce after payment?
A: Current implementation subtracts `schedule.EmiAmount` from `loan.RemainingAmount`; fines are handled separately through overdue records/order amount.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q60. When does loan status become Closed?
A: After paying current EMI, if no other unpaid schedules remain, loan status is set to `Closed`.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q61. When does loan become NPA?
A: If any unpaid EMI is older than 90 days, loan can be marked `NPA = true` in payment flow.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`.

### Q62. How are overdue charges triggered periodically?
A: Hangfire recurring job calls `LoanOverdueJob.ApplyOverDue()` which invokes overdue service computation.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Program.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Jobs/LoanOverdueJob.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/LoanOverdueService.cs`.

### Q63. What Razorpay verification step exists?
A: Payment signature is verified via Razorpay service in `VerifyPaymentAsync`; order creation and verification endpoints are exposed in payment gateway controller.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Controllers/PaymentGatewayController.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentGatewayService.cs`.

### Q64. Tough question: why not allow payment when loan is Approved but not Active?
A: Current rule is strict: EMI payment is allowed only for `Active` loans to avoid pre-repayment state inconsistencies. This is intentionally enforced in both direct pay and gateway order creation paths.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentGatewayService.cs`.

### Q65. Tough question: is there a risk of duplicate fine application?
A: The system tracks overdue rows by schedule and active status; charging logic is centralized in overdue service + repository. In demo, mention this and be ready to discuss idempotency hardening with unique constraints/recalculation strategy.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/LoanOverdueService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/LoanOverdueRepository.cs`.

### Q66. Tough question: time handling consistency?
A: EMI/overdue/payment logic primarily uses UTC (`DateTime.UtcNow`), while some dashboards use `DateTime.Today`. Call this out as a known normalization area to align all reporting windows to UTC or tenant-local timezone.
Refs: `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/PaymentService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Services/Implementations/LoanOverdueService.cs`, `LoanManagementSystem/src/LoanManagementSystem.Api/Repositories/Implementations/DashboardRepository.cs`.

### 30-Second EMI/Fine Pitch (for demo)
A: “In our LMS, EMI schedules are generated from principal using standard reducing-balance formula and stored installment-wise with principal/interest split. Payment is strictly sequential, and overdue logic is automated through Hangfire. Fine has two components: one-time penalty percent plus daily penal interest. During payment, overdue fine is included in gateway amount, and once paid the overdue entry is closed. This keeps repayment, penalties, and loan status transitions consistent and auditable.”

## Top 15 Toughest Cross-Questions (Short Safe Answers)

### 1) Why are some metrics principal-only while others use total loan amount?
A: Business definition differs. Disbursement KPIs must reflect released principal (`Principal_Amount`), while repayable exposure views may use total (`LoanAmount`).

### 2) If asked “Is this production-ready?”, what do you say?
A: Core flows are complete and consistent; for production hardening, I would add stricter ownership checks, upload validation hardening, and broader integration tests.

### 3) Why keep both repository and direct DbContext usage in services?
A: Existing codebase is hybrid. Repositories handle most query logic; direct context usage remains in some legacy service methods and is a refactor target.

### 4) What is your strongest financial correctness control?
A: Clear separation of `Principal_Amount`, `LoanAmount`, and `RemainingAmount`, with EMI schedule persisted per installment and status-driven transitions.

### 5) How do you prevent invalid state transitions?
A: Service guards enforce allowed transitions only (e.g., cannot approve rejected loan, cannot pay EMI unless loan is active).

### 6) What prevents EMI skipping?
A: Before payment, system checks all previous `EMI_Num` are paid; otherwise payment is rejected.

### 7) How do fines work in one sentence?
A: Fine = one-time penalty component plus daily penal-interest component, applied on overdue EMIs and added during payable order creation.

### 8) Why can’t users pay when loan is only Approved?
A: Payment is intentionally enabled only for `Active` loans to keep repayment lifecycle and accounting state consistent.

### 9) What if gateway verifies payment but DB update fails?
A: Current verify endpoint validates signature; operationally, we should add idempotent reconciliation job/webhook persistence as production hardening.

### 10) How do you prevent IDOR?
A: Role checks are present; next hardening step is consistent ownership validation for every user/manager resource endpoint.

### 11) Why use UTC in logic?
A: UTC avoids server-local ambiguity. Some dashboards still use `DateTime.Today`; we identify this as a normalization improvement area.

### 12) Why enums as strings in DB?
A: Better readability/debuggability and safer data interpretation in admin/reporting queries.

### 13) How is manager accountability tracked?
A: Manager actor metadata (`ApprovedByManagerId`, verifier IDs, timestamps, remarks) is persisted and used in profile/activity/analytics.

### 14) What is the biggest current technical debt?
A: Inconsistent query/date conventions across modules plus partial duplication in document handling logic.

### 15) If asked “what did you personally fix recently?”
A: I corrected manager dashboard/profile amount calculations to principal-only business definition and excluded rejected amounts from approved-disbursal style totals.

### 20-Second Close Statement
A: “This LMS is built with layered API + Blazor architecture, role-secured workflows, and explicit loan-lifecycle controls. The most critical part - EMI, overdue, and manager/admin financial metrics - is now aligned to business definitions using principal-based disbursement logic and status-aware aggregations.”
