# Student Hotel

Web application for running a student hotel: rooms, move-in and move-out, monthly charges,
online payments with Stripe, absence notices, a blacklist, background jobs and a reception
dashboard with charts. It is an installable PWA, and the reception pages also work offline.

Seminar project for the course Razvoj softvera 1 (RS1), academic year 2025/26.
Built on the course template [adil-fit-ba/rs1-2025-26](https://github.com/adil-fit-ba/rs1-2025-26).

## Tech stack

| Part | Technology |
| --- | --- |
| Backend | .NET 8, ASP.NET Core Web API, Clean Architecture (Domain / Application / Infrastructure / API), CQRS with MediatR, FluentValidation, EF Core (SQL Server), JWT + refresh tokens, Serilog |
| Frontend | Angular 21, Angular Material, ngx-translate (Bosnian + English), Chart.js, Angular service worker (PWA) |
| Payments | Stripe Checkout (test mode) |
| Tests | xUnit: unit tests and integration tests (in-memory API) |

## Roles

| Role | What they do |
| --- | --- |
| Admin | Rooms, users (with activation e-mail), settings, background jobs |
| Reception | Move-in / move-out, charges and payments, cash "mark as paid", absences, blacklist, dashboard with charts; works offline |
| Student | Own charges (pays with Stripe) and absence notices |
| Kitchen | Start page for now (the kitchen module is a teammate's part) |

## Repository layout

```
backend/     StudentHotel.Backend.sln (API, Application, Domain, Infrastructure, Shared, Tests)
frontend/    Angular app
db-backups/  Zipped backups of the project database
dokumenti/   Project documents (diagrams, defense package)
```

## Getting started

### Requirements

- .NET 8 SDK (or newer)
- Node.js 20.19+ / 22.12+ / 24 and npm
- SQL Server (local default instance; see `ConnectionStrings:Main` in `backend/StudentHotel.API/appsettings.json`)

### 1. Backend

```bash
cd backend
dotnet run --project StudentHotel.API --launch-profile https
```

The API runs at https://localhost:7260 (Swagger: https://localhost:7260/swagger).
In Development it creates the `StudentHotel` database, applies the migrations and adds demo data on start.

For Stripe payments, add your **test** keys as user secrets (never in appsettings):

```bash
dotnet user-secrets set "Stripe:SecretKey" "sk_test_..." --project StudentHotel.API
dotnet user-secrets set "Stripe:WebhookSecret" "whsec_..." --project StudentHotel.API   # optional
```

In Development, e-mails (account activation, payment reminders) are saved as files in
`backend/StudentHotel.API/Emails/` instead of being sent.

### 2. Frontend

```bash
cd frontend
npm install
npm start
```

Open http://localhost:4200.

### Demo logins

| Role | E-mail | Password |
| --- | --- | --- |
| Admin | admin@studenthotel.local | Admin123! |
| Reception | reception@studenthotel.local | Reception123! |
| Student | student@studenthotel.local | Student123! |
| Kitchen | kitchen@studenthotel.local | Kitchen123! |

Stripe test card: `4242 4242 4242 4242`, any future date, any CVC.

## Tests

```bash
cd backend
dotnet test
```

Stop the running API first: it locks the build output.

## PWA (installable app + offline mode)

The service worker runs only in a production build:

```bash
cd frontend
npm run build:pwa
npm run serve:pwa   # http://localhost:4200 (stop "npm start" first)
```

Then install the app from the browser. Reception pages keep the last loaded data offline,
and a cash "mark as paid" or a move-out made offline is sent when the connection is back.

## Work process

Azure Boards user story → branch `feature/<id>-<short-name>` from `develop` →
commits start with `#<id>` → pull request into `develop`.
