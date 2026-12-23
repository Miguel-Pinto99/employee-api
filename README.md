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
- A development database with fictitious employees, created on first start.

## Context

This repository highlights the work accomplished during my internship, where I developed an application
to connect a front-end and a back-end system through an MQTT broker. The main goal was to build a fully
functional dashboard for the Hoppenbrouwers factory floors across the Netherlands.
The dashboard remains updated by subscribing to various topics on an MQTT broker, which are continuously
refreshed by the back-end application.

https://github.com/user-attachments/assets/5f8edf18-4133-4907-b148-7e4e3e9877b7

## Project Structure

- **src/EmployeeApi**: This folder contains the back-end application, a REST API coded in C# using .NET. It manages a local database storing personal information about employees, such as name, ID, and location. The API determines each employee's state by comparing their work pattern with check-in status, absence records, and the current time. It also includes an MQTT publisher to update the broker when data in the local database is altered.

- **src/EmployeeFrontEnd**: This folder contains the front-end application, which interacts with the back-end through the MQTT broker to display real-time data on the dashboard.

- **tests**: xUnit tests of the back-end (`EmployeeApi.Tests`) and pytest end-to-end tests of the running API (`e2e`).

```mermaid
flowchart LR
    client["REST client<br/>Swagger UI"] -->|"HTTP /api/v1"| api["EmployeeApi<br/>REST API"]
    api -->|"reads and writes"| db[("SQLite<br/>DB.db")]
    api -->|"publishes users/#<br/>and locations/#"| broker["MQTT broker<br/>EMQX"]
    broker -->|"pushes subscribed topics"| front["EmployeeFrontEnd<br/>Blazor Server"]
    front -->|"live pages"| browser["Browser"]
```

## MQTT broker

`EmployeeApi` publishes retained messages to EMQX and `EmployeeFrontEnd` subscribes to `users/#` and `locations/#`, so the dashboard receives the latest state as soon as it connects.

| Topic | Payload | Published by | Subscribed by | When |
| --- | --- | --- | --- | --- |
| `users/{id}/name`, `email`, `employee_number`, `sam_account_name` | text | EmployeeApi | EmployeeFrontEnd | API start, create, edit, check-in, check-out |
| `users/{id}/pvs/checked_in` | JSON | EmployeeApi | EmployeeFrontEnd | same as above |
| `users/{id}/pvs/schedule` (scheduled now) | JSON | EmployeeApi | EmployeeFrontEnd | API start, changes to the employee, work patterns or absences, shift start and end |
| `users/{id}/pvs/schedule/shift_today`, `absent_today` | JSON list | EmployeeApi | EmployeeFrontEnd | same as above |
| `locations/{office}/pvs/mechanics` | JSON list of ids | EmployeeApi | EmployeeFrontEnd | API start, create, edit, delete |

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

## Technologies and Tools

- **C# and .NET 8.0**: Utilized for developing the back-end REST API.
- **MQTT**: Employed for message brokering between the front-end and back-end applications.
- **Docker**: Used for containerizing the applications and managing dependencies.
- **Swagger UI**: Implemented for API documentation and testing.
- **Unit Tests**: Written with xUnit to ensure the reliability and correctness of the back-end.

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

The first start builds the images and takes a few minutes; then open the addresses under [Accessing the Applications](#accessing-the-applications). `docker compose down` removes the containers and their data.

This is a development setup with no authentication and an open broker: do not expose it to a network you do not trust. CI also publishes compiled images, `ghcr.io/dr-pintas/employee-api` and `employee-api-front-end`, which listen on port 8080 and take the broker address from `Mqtt__Host`.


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
| build, audit | pull requests, `main` | format and style checks, xUnit tests with coverage, NuGet vulnerability check |
| docker | pull requests, `main` | starts the stack, runs the pytest end-to-end tests, also against the release images |
| publish, release | `main` and `v*` tags, after the jobs above | pushes the images to GHCR; a tag also creates a GitHub release |

CodeQL also runs on pull requests, `main` and weekly.
