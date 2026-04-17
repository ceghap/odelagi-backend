# Project Context for AI (Gemini)

## Overview
This is the **Backend** repository for the Odelagi Loyalty System. It is built as a monolithic API responsible for managing multitenant shops, branches, customer stamps, and user data.

## Technology Stack
- **Framework**: .NET 10 Web API
- **Language**: C#
- **Database**: Entity Framework Core with PostgreSQL

## Architecture Rules
- Use modern `.NET` minimal APIs or standard controllers depending on feature complexity.
- Maintain isolation of tenant data using tenant IDs.
- Ensure all business logic is strictly typed and properly validated. 
- Avoid raw SQL; use EF Core LINQ exclusively unless doing deep performance tuning.

## Roadmap & Features (Phase 1)
- User Registration
- Stamp Requests and Approvals via QR.
