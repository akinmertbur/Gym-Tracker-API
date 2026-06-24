# GymTracker API

A production-ready **Gym Workout Session Tracker** built with .NET 9 Web API, SQL Server, and a React/Vite/Tailwind CSS frontend.

## Architecture

```
GymTrackerAPI/
├── src/
│   ├── GymTracker.Domain/          # Entities, Interfaces (zero dependencies)
│   ├── GymTracker.Infrastructure/  # EF Core, SQL Server, Repositories, JWT
│   └── GymTracker.API/             # Controllers, DTOs, Middleware, Validators
└── client/                         # React + Vite + Tailwind CSS SPA
```

## ERD

```mermaid
erDiagram
    User {
        int Id PK
        string Username
        string PasswordHash
    }
    Category {
        int Id PK
        string Name
    }
    Exercise {
        int Id PK
        string Name
        int CategoryId FK
    }
    WorkoutSession {
        int Id PK
        int UserId FK
        string Name
        datetime Date
        string Notes
    }
    WorkoutSet {
        int Id PK
        int WorkoutSessionId FK
        int ExerciseId FK
        int SetNumber
        int Reps
        decimal Weight
    }

    User ||--o{ WorkoutSession : "has"
    WorkoutSession ||--o{ WorkoutSet : "contains"
    Category ||--o{ Exercise : "groups"
    Exercise ||--o{ WorkoutSet : "tracked in"
```

---

## Option A — Docker Compose (recommended)

**Prerequisites:** Docker Desktop

```bash
git clone <repo-url>
cd GymTrackerAPI
docker-compose up --build
```

| Service | URL |
|---|---|
| API | http://localhost:8080/api |
| Scalar API Explorer | http://localhost:8080/scalar/v1 |
| React SPA | run `client/` separately (see Option B) |

> On first start SQL Server initialises, then the API runs `EnsureCreated` and seeds 7 muscle categories and 27 exercises automatically.

**Change the JWT secret before deploying.** It must be at least 64 characters (512 bits for HMAC-SHA512). Update `Jwt__Secret` in `docker-compose.yml` or pass it as an environment variable.

---

## Option B — Local Development (no Docker)

**Prerequisites:** .NET 9 SDK, Node.js 20+, a local SQL Server instance (Express / Developer / full edition — Windows Authentication works out of the box).

### 1. Start the API

```powershell
cd src/GymTracker.API
dotnet run --urls http://localhost:5000
```

The `appsettings.Development.json` uses Windows Authentication against `localhost`:

```json
"DefaultConnection": "Server=localhost;Database=GymTrackerDb;Integrated Security=True;TrustServerCertificate=True;"
```

On first run the database is created and seeded automatically. Wait for:

```
Now listening on: http://localhost:5000
```

### 2. Start the React frontend

Open a **second terminal**:

```powershell
cd client
npm install      # first time only
npm run dev
```

Wait for:

```
Local: http://localhost:5173/
```

The Vite dev server proxies all `/api` requests to `http://127.0.0.1:5000`, so no CORS configuration is needed during development.

### Dev URLs

| Service | URL |
|---|---|
| React SPA | http://localhost:5173 |
| API (direct) | http://localhost:5000/api |
| Scalar API Explorer | http://localhost:5000/scalar/v1 |

---

## Authentication

### Register
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username": "johndoe", "password": "secret123"}'
```

### Login
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username": "johndoe", "password": "secret123"}'
```

Response:
```json
{ "token": "<jwt>", "username": "johndoe" }
```

---

## Core Endpoints

All workout endpoints require `Authorization: Bearer <token>`.

### List sessions
```bash
curl http://localhost:5000/api/workoutsessions \
  -H "Authorization: Bearer <token>"
```

### Create a session
```bash
curl -X POST http://localhost:5000/api/workoutsessions \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{"name": "Thursday Push Day", "date": "2024-06-20T10:00:00Z", "notes": "Felt strong"}'
```

### Add a set to a session
```bash
curl -X POST http://localhost:5000/api/sessions/1/sets \
  -H "Authorization: Bearer <token>" \
  -H "Content-Type: application/json" \
  -d '{"exerciseId": 1, "setNumber": 1, "reps": 5, "weight": 100}'
```

### List available exercises
```bash
curl http://localhost:5000/api/categories \
  -H "Authorization: Bearer <token>"
```

---

## Analytics Endpoints

### Volume by muscle group
```bash
curl "http://localhost:5000/api/analytics/volume?from=2024-01-01&to=2024-12-31&groupBy=category" \
  -H "Authorization: Bearer <token>"
```

Response:
```json
[
  { "category": "Chest", "totalVolume": 12500.0 },
  { "category": "Back",  "totalVolume": 18200.0 }
]
```

### Volume by session
```bash
curl "http://localhost:5000/api/analytics/volume?from=2024-01-01&to=2024-12-31&groupBy=session" \
  -H "Authorization: Bearer <token>"
```

### Estimated 1RM trend (Epley Formula)
```bash
curl "http://localhost:5000/api/analytics/1rm?exerciseId=1&from=2024-01-01&to=2024-12-31" \
  -H "Authorization: Bearer <token>"
```

Response:
```json
[
  { "date": "2024-03-01", "sessionId": 1, "sessionName": "Push Day", "maxOneRepMax": 118.3 },
  { "date": "2024-04-15", "sessionId": 2, "sessionName": "Push Day", "maxOneRepMax": 122.5 }
]
```

> Formula: `1RM = Weight × (1 + Reps / 30)` — best (max) estimate per session.

---

## Seeded Data

The `DataSeeder` runs on every startup and skips if data already exists. It populates:

| Category | Exercises |
|---|---|
| Chest | Bench Press, Incline Dumbbell Press, Cable Fly, Push-Up |
| Back | Deadlift, Pull-Up, Barbell Row, Lat Pulldown, Seated Cable Row |
| Legs | Squat, Leg Press, Romanian Deadlift, Leg Curl, Leg Extension, Calf Raise |
| Shoulders | Overhead Press, Lateral Raise, Front Raise, Face Pull |
| Biceps | Barbell Curl, Hammer Curl, Preacher Curl |
| Triceps | Tricep Pushdown, Skull Crusher, Overhead Tricep Extension |
| Core | Plank, Cable Crunch, Hanging Leg Raise |

---

## Security

- Passwords hashed with **BCrypt** (work factor 11)
- JWT signed with **HMAC-SHA512**, 7-day expiry — secret must be ≥ 64 characters
- Every data query is **scoped to the authenticated `UserId`** — users cannot read or modify each other's data
- Global **ProblemDetails** middleware (RFC 7807) — no raw stack traces in responses
- **FluentValidation** rejects zero/negative reps and weights before controllers execute

---

## Tech Stack

| Layer | Technology |
|---|---|
| Runtime | .NET 9 |
| Database | SQL Server (local or Docker 2022) |
| ORM | EF Core 9 + SQL Server provider |
| Auth | JWT Bearer + BCrypt.Net-Next |
| Validation | FluentValidation 11 |
| API Docs | Scalar 2.x + OpenAPI |
| Frontend | React 19 + Vite 8 + Tailwind CSS 4 |
| HTTP Client | Axios |
| Containers | Docker Compose (optional) |
