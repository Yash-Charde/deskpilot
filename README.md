# DeskPilot

An AI customer support desk. Customers raise tickets, agents claim and resolve them, and team leads keep the work moving. AI will draft replies from help documents, and a person will always approve them before they are sent.

> **Status: in development.** The backend works and is tested, and the React app has login, sign-up, a ticket list and a staff board. The ticket page, AI service and live site come next. All data in this project is made up.

## What works today

- **Login and roles:** customers sign up themselves, admins create staff, and every request is checked by role
- **Tickets:** create, list, filter and page through tickets
- **Claiming:** agents claim a ticket before working on it, and only one agent can win a ticket
- **Reopening:** customers have 48 hours to say a problem isn't fixed, and a team lead decides
- **Automatic closing:** resolved tickets close by themselves after the reopening window
- **Reassigning:** team leads can move a ticket to another agent
- **History:** every action on a ticket is recorded with who did it and when
- **Web app:** a ticket list with filters, a board view for staff, light and dark themes, and a page for each ticket where staff can claim, resolve and reassign it, and customers can ask to reopen it

| Role | Can do |
|---|---|
| Customer | Create tickets, see their own tickets, ask for a reopen |
| Agent | See all tickets, claim, unclaim and resolve their own |
| Team lead | Resolve any claimed ticket, decide on reopen requests, change the assignee |
| Admin | Everything staff can do, and create agents and team leads |

## Architecture

```mermaid
flowchart LR
    Client["Client<br/>React app"] --> Gateway["API gateway<br/>YARP, rate limits"]
    Gateway --> Identity["Identity service<br/>users, login, roles"]
    Gateway --> Tickets["Tickets service<br/>tickets, history"]
    Tickets -->|"Is this a real agent?"| Identity
    Identity --> IdentityDb[("identity database")]
    Tickets --> TicketsDb[("tickets database")]
```

Clients can reach only the gateway. Each service owns its own database, and no service reads another service's tables.

### Life of a ticket

```mermaid
stateDiagram-v2
    [*] --> Open
    Open --> InProgress: agent claims
    InProgress --> Open: agent unclaims
    InProgress --> Resolved: resolved with a reason
    Resolved --> InProgress: reopen approved
    Resolved --> Closed: 48 hours pass
    Closed --> [*]
```

## Design decisions

| Problem | Solution |
|---|---|
| Two agents claim the same ticket at once | Optimistic concurrency: the second save fails and returns 409 |
| A ticket and its history could disagree | Both are saved in one database transaction |
| A customer asks for a reopen while the ticket is closing | The reopen state is also checked on save, so only one of them succeeds |
| Identity is down while a ticket is being moved | The request returns 503 and changes nothing, while creating and claiming still work |
| Someone guesses another customer's ticket ID | The API returns 404, so it doesn't reveal that the ticket exists |
| Password guessing | The gateway allows 10 login or sign-up requests a minute for each address |

## Tech stack

| Area | Tools |
|---|---|
| Frontend | React, TypeScript, Vite, Tailwind CSS, React Router |
| Backend | C#, .NET 10, ASP.NET Core, EF Core |
| Gateway | YARP |
| Database | PostgreSQL 18 |
| Security | JWT, role-based access |
| Tests | xUnit, Postman, Newman |
| Containers | Docker, Docker Compose |

## Run it locally

You need Docker, the .NET 10 SDK and Git.

**1. Get the code and create your settings**

```bash
git clone https://github.com/Yash-Charde/deskpilot.git
cd deskpilot
cp .env.example .env
```

Open `.env` and change every value. `JWT_KEY` needs at least 32 characters, and the passwords at least 12.

**2. Create the databases**

```bash
dotnet tool restore
docker compose up -d --wait postgres
DB="Host=localhost;Port=5433;Username=deskpilot;Password=$(grep '^POSTGRES_PASSWORD=' .env | cut -d= -f2-)"
dotnet ef database update --project services/identity/Identity.Api --connection "$DB;Database=identity"
dotnet ef database update --project services/tickets/Tickets.Api --connection "$DB;Database=tickets"
```

**3. Start everything**

```bash
docker compose up -d --build --wait
```

The API is now at `http://localhost:5100`. The first admin is created from the values in your `.env`.

**4. Start the web app**

You need Node.js for this step.

```bash
cd web
npm install
npm run dev
```

Open `http://localhost:5173`.

## Tests

**Unit tests** check the ticket rules without a database:

```bash
dotnet test services/tickets/Tickets.UnitTests
```

**Integration tests** run the Tickets API against a temporary PostgreSQL. Docker must be running:

```bash
dotnet test services/tickets/Tickets.IntegrationTests
```

**API tests** log in as every role and follow a ticket from creation to reopening, through the gateway. They need Node.js:

```bash
envval() { grep "^$1=" .env | cut -d= -f2-; }
npx newman run tests/postman/DeskPilot.postman_collection.json \
  --env-var "adminEmail=$(envval ADMIN_EMAIL)" \
  --env-var "adminPassword=$(envval ADMIN_PASSWORD)" \
  --env-var "staffPassword=$(envval TEST_STAFF_PASSWORD)"
```

## API overview

Every request except sign-up and login needs a bearer token.

| Method | Path | Who |
|---|---|---|
| POST | `/api/auth/register` | Anyone |
| POST | `/api/auth/login` | Anyone |
| GET | `/api/agents` | Team lead, admin |
| POST | `/api/agents` | Admin |
| GET | `/api/tickets` | Everyone (customers see only their own) |
| POST | `/api/tickets` | Everyone |
| GET | `/api/tickets/{id}` | Everyone (customers see only their own) |
| GET | `/api/tickets/{id}/history` | Staff |
| POST | `/api/tickets/{id}/claim` | Agent, admin |
| POST | `/api/tickets/{id}/unclaim` | Agent, admin |
| POST | `/api/tickets/{id}/resolve` | Staff |
| POST | `/api/tickets/{id}/assign` | Team lead, admin |
| POST | `/api/tickets/{id}/reopen-request` | Customer |
| POST | `/api/tickets/{id}/reopen-request/approve` | Team lead, admin |
| POST | `/api/tickets/{id}/reopen-request/reject` | Team lead, admin |

## Roadmap

- [x] Tickets service with PostgreSQL
- [x] Login, roles and access rules
- [x] API gateway with rate limiting
- [x] Claiming, history, reopening and automatic closing
- [x] Integration tests against a real database
- [ ] First deployment to Azure
- [ ] React and TypeScript frontend
- [ ] Caching with Redis, events with RabbitMQ, and load balancing
- [ ] AI drafts that cite their source document
- [ ] Browser tests with Playwright
- [ ] Jenkins pipeline that builds, tests and deploys

## Author and copyright

Built by [Yash Charde](https://github.com/Yash-Charde).

Copyright © 2026 Yash Charde. All rights reserved. You're welcome to read the code and run it locally to evaluate it. Any other use, such as copying it into your own project or publishing it as your own work, needs my written permission. See [LICENSE](LICENSE).
