# Pengu 3D Print Monitor

Pengu 3D Print Monitor is a web application for managing 3D printers and their
related beds, nozzles, and filaments. It includes a live dashboard for printer
status and active print progress.

## Stack

- **Frontend:** Angular
- **API:** ASP.NET Core 10 with SignalR
- **Database:** PostgreSQL
- **Database administration:** pgAdmin

## Start with Docker Compose

Install Docker with the Docker Compose plugin. From the repository root, create a
`.env` file containing the values required by Compose:

```dotenv
POSTGRES_DB=pengu
POSTGRES_USER=pengu
POSTGRES_PASSWORD=change-this-local-password
PGADMIN_DEFAULT_EMAIL=admin@pengu.local
PGADMIN_DEFAULT_PASSWORD=change-this-local-password
ASPNETCORE_ENVIRONMENT=Development
```

These are local-development examples. Choose your own passwords and keep `.env`
out of version control.

Build the images and start the services:

```sh
docker compose up --build -d
```

Open the application and supporting services at:

| Service    | URL                     |
| ---------- | ----------------------- |
| Frontend   | <http://localhost:8080> |
| API        | <http://localhost:5066> |
| pgAdmin    | <http://localhost:5050> |
| PostgreSQL | `localhost:5432`        |

The API connects to PostgreSQL using the Compose service name `postgres`.
pgAdmin can connect to the database using host `postgres` and port `5432`.
In Docker, Nginx proxies API and SignalR requests to the API service. This keeps
browser requests on the frontend's origin, so the application also works when
opened through a local DNS name or LAN address. Port `5066` remains published
for direct API access.

View service status and logs with:

```sh
docker compose ps
docker compose logs -f api
```

Stop the services without deleting database data:

```sh
docker compose down
```

The database and pgAdmin data are stored in named Docker volumes

## Database migrations

The API automatically applies pending Entity Framework Core migrations when it
starts. Compose waits until PostgreSQL is healthy before starting the API.

To add a migration after changing the data model, install the .NET 10 SDK and
run these commands from the repository root:

```sh
dotnet tool restore
dotnet ef migrations add <MigrationName> --project Pengu3DPrintApi
```

The API applies the new migration on its next startup. See
[the API README](Pengu3DPrintApi/README.md) for database setup details and
printer connectivity.

## Run the frontend for development

With the API available at `http://localhost:5066`, run:

```sh
cd pengu-3dprint-monitor-frontend
npm ci
npm start
```

The Angular development server is available at <http://localhost:4200>.
