# Odelagi Backend API

This repository contains the monolithic backend for the **Odelagi SaaS Loyalty Platform**. It manages multitenant shops, branches, customer stamps, and handles incoming real-time requests (e.g., QR Code scan verifications).

## 🚀 Tech Stack
- **Framework**: .NET 10 (ASP.NET Core Web API)
- **Database**: PostgreSQL (via Entity Framework Core)
- **Architecture**: Minimal APIs and modular controllers

## 📖 Related Documents
- `PRODUCT_SUMMARY.md`: Overview of backend models, user stories, and features.
- `PLANNING.md`: Overall roadmap, ERD, and workflow diagram for the loyalty workflows.

## 🛠️ Local Development

### 1. Start the PostgreSQL Database
We've included a Docker Compose file to easily spin up a matching PostgreSQL instance. You'll need Docker installed.
```bash
docker compose up -d db
```

### 2. Run the API
Compile and run the ASP.NET Core project:
```bash
dotnet restore
dotnet run
```
The API will start listening and connect directly to the fresh database container using Entity Framework `InitialCreate` migrations. 

## 🏗️ Building and CI/CD
This repository includes a `Dockerfile` for testing and deployment, along with a configured GitHub Actions workflow (`.github/workflows/ci.yml`) to automatically restore and build on pushes to `main`.
