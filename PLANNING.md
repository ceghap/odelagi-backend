# 🧩 Odelagi Loyalty System – Backend Roadmap

## Phase 1: The Core Stamp Engine (MVP) (✅ Completed)
**Focus:** Proving the *"Scan & Approve"* concept for a single shop.

### Services
- **C# Backend**
  - Basic API to handle: User registration, Stamp requests
- **Authentication**
  - Phone-number-based login with Mock OTP (for now)

### Database Schema (Initial Tables)
```sql
Users: id, phone_number, name, birthday
Tenants: id, name, subdomain_prefix
Branches: id, tenant_id, name, qr_code_key
Stamps: id, user_id, branch_id, status (Pending / Approved), created_at
```

## Phase 2: Multitenancy & Subdomains (✅ Completed)
**Focus:** Implement SaaS architecture with isolated tenant portals.

### Services
- **C# Middleware**: Extract subdomain (e.g., kopikopi.odelagi.com), Set TenantContext
- **EF Core Global Filters**: Automatically filter queries by tenant_id
- **Dynamic QR Generation**: Generate unique QR codes per branch

### Database Schema Additions
```sql
Tenant_Settings: tenant_id, reward_threshold, reward_description
```

## Phase 3: The Communication & Marketing Layer (✅ Completed)
**Focus:** Customer engagement via WhatsApp and real-time updates.

### Services
- **WhatsApp API Integration**: Replace mock OTP with real WhatsApp messages
- **Broadcast Service**: Background worker (C#) to send mass messages
- **Real-time Notifications**: SignalR integration

### Database Schema Additions
```sql
Marketing_Logs: tenant_id, message_content, sent_at, recipient_count
```

## Phase 4: Monetization & Scaling (✅ Completed)
**Focus:** Plan enforcement and platform expansion.

### Services
- **Plan Enforcement**: Limit Free Plan limits.

### Database Schema Additions
```sql
Plans: id, name, max_users, features_json
```

---

## Database ERD
```mermaid
erDiagram
    USER ||--o{ TENANT_USER : "belongs to multiple shops"
    TENANT ||--|{ BRANCH : "has"
    TENANT ||--o{ TENANT_USER : "tracks"
    BRANCH ||--o{ STAMP_LOG : "receives scans"
    USER ||--o{ STAMP_LOG : "initiates scans"
    TENANT ||--|{ PLAN : "is on"

    USER {
        uuid id
        string phone_number
        string name
        date birthday
    }
    TENANT {
        uuid id
        string name
        string subdomain
        uuid plan_id
    }
    TENANT_USER {
        uuid user_id
        uuid tenant_id
        int current_stamps
        int total_rewards_earned
    }
    STAMP_LOG {
        uuid id
        uuid branch_id
        uuid user_id
        string status
        datetime created_at
    }
```
