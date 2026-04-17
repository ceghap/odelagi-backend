# Odelagi SaaS Backend Product Summary

Odelagi is a multitenant SaaS digital loyalty platform. The platform operates as a centralised ecosystem where customers can use a single identity (phone number) to collect loyalty stamps across various participating local businesses.

## Key Features for Backend (Tenants):
- **Custom Shop Portals**: Ensure subdomains map correctly to `TenantId`.
- **Secure QR Stamp System**: API to validate the QR code key, prevent fraudulent requests via timestamp/location, and map to SignalR notification.
- **Marketing Integration**: Background workers to handle WhatsApp integrations.
- **Tiered Membership Plans**: Enforce user limits per tenant based on `PlanId`.

## User Stories (Backend Logic Perspective)
1. **The Customer**: Needs endpoints to register optionally with a birthday, request a stamp by branch ID/QR key, and pull a unified list of stamps across `tenant_id`s.
2. **The Shop Staff**: Needs real-time push notification endpoints (SignalR) when a stamp is pending. Endpoint to approve the stamp securely.
3. **The Shop Owner**: Needs data aggregation for member last purchase dates, and a broadcast endpoint.

