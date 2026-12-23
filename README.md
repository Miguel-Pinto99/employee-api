# Employee API
[![.NET](https://github.com/Miguel-Pinto99/employee-api/actions/workflows/dotnet.yml/badge.svg)](https://github.com/Miguel-Pinto99/employee-api/actions/workflows/dotnet.yml)

## Context

This repository highlights the work accomplished during my internship, where I developed an application
to connect a front-end and a back-end system through an MQTT broker. The main goal was to build a fully
functional dashboard for the Hoppenbrouwers factory floors across the Netherlands.
The dashboard remains updated by subscribing to various topics on an MQTT broker, which are continuously
refreshed by the back-end application.

https://github.com/user-attachments/assets/5f8edf18-4133-4907-b148-7e4e3e9877b7

## Project Structure

- **employee-api**: This folder contains the back-end application, a REST API coded in C# using .NET. It manages a local database storing personal information about employees, such as name, ID, and location. The API determines each employee's state by comparing their work pattern with check-in status, absence records, and the current time. It also includes an MQTT publisher to update the broker when data in the local database is altered.

- **employee-front-end**: This folder contains the front-end application, which interacts with the back-end through the MQTT broker to display real-time data on the dashboard.

```mermaid
flowchart LR
    client["REST client<br/>Swagger UI"] -->|"HTTP /api/v1"| api["employee-api<br/>REST API"]
    api -->|"reads and writes"| db[("SQLite<br/>DB.db")]
    api -->|"publishes users/#<br/>and locations/#"| broker["MQTT broker<br/>EMQX"]
    broker -->|"pushes subscribed topics"| front["employee-front-end<br/>Blazor Server"]
    front -->|"live pages"| browser["Browser"]
```

## Technologies and Tools

- **C# and .NET 8.0**: Utilized for developing the back-end REST API.
- **MQTT**: Employed for message brokering between the front-end and back-end applications.
- **Docker**: Used for containerizing the applications and managing dependencies.
- **Swagger UI**: Implemented for API documentation and testing.
- **Unit Tests**: Written with xUnit to ensure the reliability and correctness of the back-end.

## Deployment

To start the application:

1. Clone the repository:
   ```
   git clone https://github.com/Miguel-Pinto99/employee-api.git
   ```

2. Navigate to the main directory:
   ```
   cd employee-api
   ```

3. Run the following command in the terminal:
   ```
   docker compose up
   ```


## Running the Application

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

### Run Backend or Frontend Individually
From the `employee-api` or `employee-front-end` folder (both retry until a broker is on `localhost:1883`, e.g. `docker compose up emqx`):
   ```
   dotnet run
   ```

### Accessing the Applications
- **API Documentation and Testing**: The Swagger UI for API documentation and testing is available at `http://localhost:5039/swagger/index.html`.
- **Front-end Application**: The front-end application can be accessed at `https://localhost:7212` (self-signed development certificate; `http://localhost:5241` redirects there).
