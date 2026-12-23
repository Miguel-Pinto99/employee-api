# Employee API

A REST API and a live dashboard that show which employees are in, scheduled or absent, connected through MQTT.

[![.NET](https://github.com/dr-pintas/employee-api/actions/workflows/dotnet.yml/badge.svg)](https://github.com/dr-pintas/employee-api/actions/workflows/dotnet.yml)
[![CodeQL](https://github.com/dr-pintas/employee-api/actions/workflows/codeql.yml/badge.svg)](https://github.com/dr-pintas/employee-api/actions/workflows/codeql.yml)
![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet)
![Blazor Server](https://img.shields.io/badge/Blazor-Server-512BD4?style=flat&logo=blazor)
![MQTT](https://img.shields.io/badge/MQTT-EMQX-660066?style=flat&logo=mqtt)

## Features

- REST API for employees, work patterns and absences, with check-in and check-out.
- Dashboard per office location, updated through retained MQTT messages.
- A development database with four fictitious employees, created on first start.

## Context

This repository highlights the work accomplished during my internship, where I developed an application
to connect a front-end and a back-end system through an MQTT broker. The main goal was to build a fully
functional dashboard for the Hoppenbrouwers factory floors across the Netherlands.

https://github.com/user-attachments/assets/5f8edf18-4133-4907-b148-7e4e3e9877b7

## Project Structure

- **src/EmployeeApi**: C# REST API. It stores employees, work patterns and absences in SQLite and publishes their check-in state and today's schedule to the MQTT broker.
- **src/EmployeeFrontEnd**: Blazor Server dashboard. It reads from the broker and decides which state to show for each employee.
- **tests**: xUnit tests of the back-end (`EmployeeApi.Tests`) and pytest end-to-end tests of the running API (`e2e`).

```mermaid
flowchart LR
    client["REST client<br/>Swagger UI"] -->|"HTTP /api/v1"| api["EmployeeApi<br/>REST API"]
    api -->|"reads and writes"| db[("SQLite<br/>DB.db")]
    api -->|"publishes users/#<br/>and locations/#"| broker["MQTT broker<br/>EMQX"]
    broker -->|"pushes subscribed topics"| front["EmployeeFrontEnd<br/>Blazor Server"]
    front -->|"live pages"| browser["Browser"]
```

More in [docs/architecture.md](docs/architecture.md): how the state is decided, the data model, the dashboard pages and the configuration keys.

## API

Routes under `/api/v1`:

- `users`: create, read, edit and delete employees, check in and check out.
- `work-patterns`: weekly shifts of an employee.
- `employee-absent`: absences of an employee.

All routes, request bodies and an example are in [docs/api.md](docs/api.md). Shift times are sent as ticks, not as `"08:00"`.

## MQTT broker

`EmployeeApi` publishes retained messages to EMQX and `EmployeeFrontEnd` subscribes to `users/#` and `locations/#`, so the dashboard receives the latest state as soon as it connects.

| Topic | Payload | When |
| --- | --- | --- |
| `users/{id}/name`, `email`, `employee_number`, `sam_account_name` | text | API start, create, edit, check-in, check-out |
| `users/{id}/pvs/checked_in` | JSON | same as above |
| `users/{id}/pvs/schedule` (scheduled now) | JSON | API start, changes to the employee, work patterns or absences, shift start and end |
| `users/{id}/pvs/schedule/shift_today`, `absent_today` | JSON list | same as above |
| `locations/{office}/pvs/mechanics` | JSON list of ids | API start, create, edit, delete |

Deleting an employee (and editing one, before the new values) publishes empty messages, which remove the retained topics.

Real messages, after creating a made-up employee with a work pattern and checking them in:

```
users/5/name Erin Example
users/5/pvs/checked_in {"Value":true,"Timestamp":"2026-12-23T21:26:59.9508828Z"}
users/5/pvs/schedule/shift_today [{"From":"08:00:00","Till":"17:00:00"}]
locations/Udenhout/pvs/mechanics [1,2,5]
```

To watch the messages while the stack is running:

```
docker run --rm -it --network employee-api_default eclipse-mosquitto:2 mosquitto_sub -h emqx -t "users/#" -t "locations/#" -v
```

The EMQX dashboard is at `http://localhost:18083`, on this computer only (default account `admin` / `public`). Its Retained Messages page:

![EMQX dashboard listing the retained topics](docs/images/emqx-retained-messages.png)

## Deployment

You need Git and Docker with Docker Compose. To start the application:

1. Clone the repository:
   ```
   git clone https://github.com/dr-pintas/employee-api.git
   ```

2. Navigate to the main directory:
   ```
   cd employee-api
   ```

3. Run the following command in the terminal:
   ```
   docker compose up
   ```

The first start builds the images and takes a few minutes; then open the addresses under [Accessing the Applications](#accessing-the-applications). After changing the code, use `docker compose up --build`. `docker compose down` removes the containers and their data.

This is a development setup with no authentication and an open broker: do not expose it to a network you do not trust. CI also publishes compiled images, `ghcr.io/dr-pintas/employee-api` and `employee-api-front-end`, which listen on port 8080 and take the broker address from `Mqtt__Host`. They run without Swagger UI and sample data.

## Running the Application

The commands below need the .NET 8 SDK.

### Build the Application
To build the application, use the following command:
   ```
   dotnet build
   ```

### Run Tests
To execute the tests, use the command:
   ```
   dotnet test
   ```

To check the formatting and code style, as CI does:
   ```
   dotnet format whitespace employee-api.sln --verify-no-changes
   dotnet format style employee-api.sln --verify-no-changes
   ```

`npm install` adds a Git pre-commit hook that runs these two checks.

With the application running, the end-to-end tests (they need [uv](https://docs.astral.sh/uv/)) call the API:
   ```
   uv run --project tests/e2e pytest tests/e2e
   ```

### Run Backend or Frontend Individually
Stop the full stack first, then start a broker with `docker compose up emqx`. In another terminal for each, go to the `src/EmployeeApi` or `src/EmployeeFrontEnd` folder (both retry until the broker is on `localhost:1883`) and run:
   ```
   dotnet run
   ```

### Accessing the Applications
- **API Documentation and Testing**: The Swagger UI for API documentation and testing is available at `http://localhost:5039/swagger/index.html`.
- **Front-end Application**: The front-end application can be accessed at `https://localhost:7212` (self-signed development certificate, so the browser warns once; `http://localhost:5241` redirects there).

## CI/CD

| Job | When | What it does |
| --- | --- | --- |
| build, audit | pull requests, `main`, `v*` tags | format and style checks, xUnit tests with coverage, NuGet vulnerability check |
| docker | pull requests, `main`, `v*` tags | starts the stack, runs the pytest end-to-end tests, also against the release images |
| publish, release | `main` and `v*` tags, after the jobs above | pushes the images to GHCR; a tag also creates a GitHub release |

CodeQL also runs on pull requests, `main` and weekly.
