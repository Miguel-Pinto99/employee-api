# Architecture

`EmployeeApi` stores the data and publishes it to the MQTT broker. `EmployeeFrontEnd` only reads from the broker: it keeps the latest messages in memory and updates the open pages. The topics are listed in the [README](../README.md#mqtt-broker).

## When the API publishes

- At start-up, for every employee and office.
- After a change made through the API.
- At the start and end of shifts, using a timer.

Nothing republishes schedules at midnight, so `shift_today` can still show the previous shift day until one of these happens.

## Employee state

The API publishes the facts and the dashboard picks the state.

The API builds them like this. The current time is in UTC, but today's date and weekday follow the server's time zone, so run the API in UTC (the containers already do):

- **Checked in**: set by the check-in and check-out routes. It does not change on its own.
- **Today's shifts**: the parts for today's weekday from work patterns whose dates include today. Overlapping parts are merged.
- **Absences**: cut out of today's shifts. An absence that starts before a shift and ends after it removes that shift.
- **Scheduled now**: the current time is inside one of the remaining shifts.

The dashboard uses the first row that matches:

| Condition | State shown |
| --- | --- |
| Checked in | Checked in |
| Has a shift today and is scheduled now | Scheduled to work today, not checked in |
| Has a shift today and an absence covers the current time | Scheduled to be absent because _description_ |
| Anything else | Not scheduled to work |

So an employee whose absence removes all of today's shifts is shown as not scheduled to work.

`absent_today` lists absences that start and end today. For absences over several days, the first day is not listed.

## Data model

SQLite, in `DB.db` in the API's working directory. The API applies the migrations at start-up.

| Table | Columns | Relation |
| --- | --- | --- |
| `Users` | `Id`, `FirstName`, `OfficeLocation`, `Email`, `EmployeeNumber`, `SAMAcountName`, `CheckedIn` | |
| `WorkPattern` | `Id`, `UserId`, `StartDate`, `EndDate` | many per user |
| `WorkPatternPart` | `Id`, `WorkPatternId`, `Day`, `StartTime`, `EndTime` | many per work pattern |
| `Absent` | `Id`, `UserId`, `StartDate`, `EndDate`, `Description` | many per user |

Deleting an employee deletes their work patterns and absences.

In the Development environment an empty database is filled with four fictitious employees (ids 1 to 4), each working Monday to Friday, 08:00 to 17:00 UTC, for one year.

## Dashboard pages

| Path | Shows |
| --- | --- |
| `/` | Map with the offices Udenhout, Sittard and Deurne |
| `/{office}` | Office totals and description |
| `/{office}/Dashboard` | Employees as coloured initials, grouped by state |
| `/{office}/Dashboard_Extended` | Name and state of each employee |
| `/{office}/Registered_Workers` | Contact details and employee numbers |
| `/{office}/Workers_For_Today` | Employees with a shift today |
| `/{office}/Checked_In` | Employees checked in |
| `/{office}/Absents_For_Today` | Employees absent today |

## Configuration

Both applications read these keys from `appsettings.json` or environment variables:

| Key | Environment variable | Default | Meaning |
| --- | --- | --- | --- |
| `Mqtt:Host` | `Mqtt__Host` | `localhost` | Broker address |
| `Mqtt:Port` | `Mqtt__Port` | `1883` | Broker port |
| `Mqtt:RetrySeconds` | `Mqtt__RetrySeconds` | `5` | Delay between connection checks |

`ASPNETCORE_ENVIRONMENT=Development` turns on Swagger UI and the sample data in the API. The development ports (5039, 7212 and 5241) are set in each project's `appsettings.Development.json`. The end-to-end tests read the API address from `API_URL` (default `http://localhost:5039`).
