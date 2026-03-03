# Loan Management System Demo Slides

## Slide 1: Loan Management System
- End-to-end digital loan lifecycle
- Customer, Manager, and Admin portals
- Demo Presentation

## Slide 2: Problem Statement
- Manual loan workflows are slow and error-prone
- Low visibility in approval and repayment stages
- Need secure role-based operations and analytics

## Slide 3: Solution Overview
- Modular monolith architecture
- Blazor WebAssembly frontend + ASP.NET Core Web API
- Centralized business logic with shared DTO contracts

## Slide 4: Technology Stack
- .NET 10, C#
- ASP.NET Core Web API
- Blazor WebAssembly
- EF Core + SQL Server
- JWT + Refresh Tokens
- Hangfire, Razorpay, Twilio, QuestPDF

## Slide 5: System Architecture
- Web UI -> API Controllers -> Services -> Repositories -> SQL Server
- ErrorOr-based standardized error handling
- Role-based authorization across sensitive endpoints

## Slide 6: Core Modules
- Authentication and user profile
- KYC and document verification
- Loan application and manager review
- EMI, payment, overdue and NPA handling
- Admin analytics and reports

## Slide 7: Loan Lifecycle
- Applied -> UnderReview -> Approved/Rejected -> Active -> Closed
- Transition guards prevent invalid state changes
- Manager attribution and remarks stored for traceability

## Slide 8: EMI Logic
- EMI generated from Principal_Amount
- Formula: EMI = P*R*(1+R)^N / ((1+R)^N - 1)
- Installment stores principal + interest split
- Sequential EMI payment enforcement

## Slide 9: Fine and Overdue Logic
- Background overdue job via Hangfire
- Fine includes penalty + daily penal interest
- Fine added to payable order for overdue EMI
- NPA flag for severe overdue threshold

## Slide 10: Data Integrity
- DB transactions in critical flows
- Loan submit, KYC submit, EMI payment are atomic
- Rollback prevents partial writes on failures

## Slide 11: Security Model
- JWT authentication + role authorization
- Argon2 password hashing
- Refresh token stored in HttpOnly cookie and hashed in DB
- Server-side validations for sensitive actions

## Slide 12: Dashboard and Reporting
- Customer dashboard: outstanding and progress
- Manager dashboard: KYC queue, approvals, disbursement trends
- Admin dashboard: KPI overview, manager analytics, reports

## Slide 13: Recent Fixes
- Manager disbursement metrics aligned to principal amount
- Manager profile branch amount excludes rejected loans
- My Loans outstanding now uses RemainingAmount

## Slide 14: Demo Flow
- Login by role
- Customer applies loan and uploads documents
- Manager verifies and approves
- EMI generation and payment
- Admin analytics and reports

## Slide 15: Future Enhancements
- Idempotency keys for payment and approval APIs
- Stricter ownership checks on all sensitive endpoints
- Centralized audit trail and security alerting
- Mobile-focused API versioning and sync readiness

## Slide 16: Thank You
- Q&A

