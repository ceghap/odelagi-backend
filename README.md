# Odelagi Backend API

This repository contains the completely scaffolded C# .NET 10 API for **Odelagi**, a SaaS loyalty and stamp curation platform.

## Completed Architecture (MVP Finalized)
✅ **Phase 1: The Stamp Engine**: PostgreSQL relational schemas, Endpoints for requesting and approving unique QR scans.
✅ **Phase 2: Multitenancy**: Dynamic routing middleware injecting EF Core `TenantId` Global Query Filters based on HTTP headers to physically isolate Shop databases securely.
✅ **Phase 3: Real-Time Marketing**: `System.Threading.Channels` native background worker built to simulate massive WhatsApp blasts asynchronously, alongside `@microsoft/signalr` integration to push realtime UI events.
✅ **Phase 4: Monetization & Scaling**: Dynamic Shop Billing Plans enforcing threshold limits (`IPlanEnforcer`), and a Global Wallet Controller that elegantly bypasses Tenant context isolation to provide centralized global data parsing.

## How To Run

1. Make sure you have the database running via Docker:
   ```bash
   docker-compose up -d
   ```
2. Build and launch the .NET API:
   ```bash
   dotnet build
   dotnet run
   ```
3. The API will default to listening on Native Localhost ports (e.g., `5164` or `5000`). SignalR WebSocket hubs are exposed on `/hubs/staff`.
