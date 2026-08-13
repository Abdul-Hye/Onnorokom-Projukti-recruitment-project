# Assignment Submission Platform

This repository contains a full-stack assignment submission platform with an ASP.NET Core Web API backend and a Next.js frontend.

## Structure

- `backend/AssignmentApi` — ASP.NET Core Web API
- `backend/AssignmentApi.Tests` — backend unit tests
- `frontend` — Next.js frontend app

## Backend Setup

1. Open a terminal in `backend/AssignmentApi`
2. Copy `.env.example` to `.env` and update values if needed
3. Run migrations and start the API:

```bash
cd backend/AssignmentApi
dotnet build
dotnet run
```

The API defaults to `http://localhost:5284`.

### Demo Accounts

- Admin: `admin@onnorokom.com` / `Admin123!`
- Teacher: `teacher@onnorokom.com` / `Teacher123!`
- Student: `student@onnorokom.com` / `Student123!`

## Frontend Setup

1. Open a terminal in `frontend`
2. Copy `.env.example` to `.env`
3. Run the app:

```bash
cd frontend
npm install
npm run dev
```

The frontend defaults to `http://localhost:3000` and should call the backend at `http://localhost:5284`.

## Tests

Run backend tests from the repository root or backend test folder:

```bash
dotnet test backend/AssignmentApi.Tests/AssignmentApi.Tests.csproj
```

## Notes

- Backend uses PostgreSQL in production, with local fallback to `Host=localhost;Database=assignmentdb;Username=postgres;Password=postgres`.
- Frontend is built with Next.js 16 and Tailwind CSS.

## Optional

You can add Docker support later with separate `docker-compose.yml` for backend and frontend.
