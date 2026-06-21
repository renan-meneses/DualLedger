# DualLedger

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![React](https://img.shields.io/badge/React-19-61DAFB?logo=react)
![TypeScript](https://img.shields.io/badge/TypeScript-6-3178C6?logo=typescript)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql)
![Dapper](https://img.shields.io/badge/Dapper-2.1-FA7E0E)
![License](https://img.shields.io/badge/License-MIT-green)

> **DualLedger** — Unified Financial Management for Personal (PF) and Corporate (PJ) finances under a single account, with strict data isolation and a compliant integration bridge.

---

## Architecture

```
Modular Monolith + Clean Architecture + Vertical Slices + Selective DDD
```

| Layer | Technology |
|-------|-----------|
| **Backend** | .NET 8, ASP.NET Core, Dapper, Npgsql, FluentValidation |
| **Frontend** | React 19, TypeScript 6, Vite, Tailwind CSS 4, TanStack Query |
| **Database** | PostgreSQL 16 |
| **Testing** | xUnit, FluentAssertions, NSubstitute, Vitest, Testing Library |
| **Deploy** | Docker, Docker Compose, Kubernetes |

---

## Features

- **Dual Profile (PF/PJ):** One login, seamless toggle between Personal and Corporate profiles.
- **Credit Card Engine:** Automated invoice routing based on closing/due days, with full installment (parcelamento) support.
- **Integration Bridge:** Pró-labore/Dividends (Corporate → Personal) and Capital Injections (Personal → Corporate).
- **Theme Persistence:** Light/Dark mode stored in localStorage and synced to the backend per user.
- **Responsive UI:** Mobile-first layout with bottom navigation and horizontally scrollable data tables.
- **High-Performance Queries:** Dapper-based repositories for complex financial reporting and paginated ledger views.

---

## Quick Start

### Prerequisites

- .NET 8 SDK
- Node.js 20+
- Docker & Docker Compose

### Run with Docker Compose

```bash
docker compose up --build
```

- Frontend: http://localhost:5173
- Backend API: http://localhost:5000
- Swagger UI: http://localhost:5000/swagger
- PostgreSQL: `localhost:5432`

### Run locally

```bash
# Backend
cd backend
dotnet restore
dotnet run --project src/DualLedger.WebApi

# Frontend
cd frontend
npm install
npm run dev
```

---

## Testing

```bash
# Backend (36 tests)
cd backend && dotnet test

# Frontend (12 tests)
cd frontend && npx vitest run
```

| Suite | Tests | Scope |
|-------|-------|-------|
| Finance Tests | 27 | Credit Card Engine, Profile Isolation, Bridge Operations, Entity Behavior |
| Architecture Tests | 9 | Layer dependency validation, controller conventions |
| Frontend Tests | 12 | Theme toggle, ProfileSwitcher, DataTable, Responsive Layout |

---

## Project Structure

```
├── backend/
│   ├── src/
│   │   ├── DualLedger.Domain/        # Entities, Enums, Domain Services
│   │   ├── DualLedger.Application/   # DTOs, Use Cases, Validators
│   │   ├── DualLedger.Infrastructure/ # Dapper Repositories, DB Init
│   │   └── DualLedger.WebApi/        # Controllers, Middleware
│   └── tests/
│       ├── DualLedger.ArchitectureTests/
│       └── DualLedger.Modules.Finance.Tests/
│
├── frontend/
│   ├── src/
│   │   ├── app/           # Providers, Router
│   │   ├── features/      # Dashboard, Accounts, CreditCards, Transactions
│   │   └── shared/        # API client, Components, Types
│   └── tests/
│
├── deploy/
│   ├── k8s/               # Kubernetes manifests
│   └── docker-compose.yml
│
├── Dockerfile              # Backend multi-stage build
└── README.md
```

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/profile/{userId}` | Get user profile with companies |
| `PATCH` | `/api/profile/{userId}/theme` | Update theme preference |
| `POST` | `/api/accounts` | Create account |
| `GET` | `/api/accounts/user/{userId}` | List user accounts |
| `GET` | `/api/accounts/company/{companyId}` | List company accounts |
| `POST` | `/api/creditcards` | Register credit card |
| `GET` | `/api/creditcards/account/{accountId}` | List credit cards |
| `POST` | `/api/creditcards/purchase` | Process purchase (supports installments) |
| `POST` | `/api/transactions` | Create direct transaction |
| `POST` | `/api/transactions/bridge` | Execute bridge operation |
| `GET` | `/api/transactions/account/{accountId}` | Paginated transaction history |
| `GET` | `/api/invoices/credit-card/{creditCardId}` | List invoices |
| `GET` | `/api/invoices/{invoiceId}/transactions` | Invoice transactions |

---

## Deploy

### Docker Compose

```bash
docker compose up --build -d
```

### Kubernetes

```bash
kubectl apply -f deploy/k8s/00-namespace.yaml -f deploy/k8s/01-secrets.yaml
kubectl apply -f deploy/k8s/02-postgres-statefulset.yaml -f deploy/k8s/03-postgres-service.yaml
kubectl apply -f deploy/k8s/04-backend-deployment.yaml -f deploy/k8s/05-backend-service.yaml
kubectl apply -f deploy/k8s/06-frontend-deployment.yaml -f deploy/k8s/07-frontend-service.yaml
kubectl apply -f deploy/k8s/08-ingress.yaml
```

> **Note:** Configure secrets (connection strings) via environment variables or a secret manager. Never commit secrets to the repository.

---

## License

MIT
