# REST API

Base address with Docker Compose or `dotnet run`: `http://localhost:5039`. In the Development environment, [Swagger UI](http://localhost:5039/swagger/index.html) lists and calls every route. There is no authentication.

## Routes

The employee id is a number chosen by the caller. Work patterns and absences get a generated GUID.

| Method | Route | Purpose |
| --- | --- | --- |
| `GET` | `/api/v1/users` | List employees (without their work patterns) |
| `GET` | `/api/v1/users/{id}` | Get one employee, with work patterns |
| `POST` | `/api/v1/users?id={id}` | Create an employee |
| `PUT` | `/api/v1/users/{id}` | Replace an employee's details |
| `DELETE` | `/api/v1/users/{id}` | Delete an employee, with work patterns and absences |
| `POST` | `/api/v1/users/{id}/check-in` | Check in |
| `POST` | `/api/v1/users/{id}/check-out` | Check out |
| `GET` | `/api/v1/work-patterns` | List work patterns |
| `GET` | `/api/v1/work-patterns/id?id={guid}` | Get one work pattern |
| `POST` | `/api/v1/work-patterns?id={userId}` | Create a work pattern for an employee |
| `PUT` | `/api/v1/work-patterns/{guid}` | Replace dates and parts |
| `DELETE` | `/api/v1/work-patterns/{guid}` | Delete a work pattern |
| `GET` | `/api/v1/employee-absent` | List absences |
| `GET` | `/api/v1/employee-absent/id?id={guid}` | Get one absence |
| `GET` | `/api/v1/employee-absent/userId?userId={userId}` | List an employee's absences |
| `POST` | `/api/v1/employee-absent?id={userId}` | Create an absence for an employee |
| `PUT` | `/api/v1/employee-absent/{guid}` | Replace dates and description |
| `DELETE` | `/api/v1/employee-absent/{guid}` | Delete an absence |

`id` and `userId` in `/id?id=` and `/userId?userId=` are literal path segments followed by a query parameter.

## Request bodies

| Body | Fields | Rules |
| --- | --- | --- |
| Employee | `firstName`, `officeLocation`, `email`, `employeeNumber`, `samAccountName` | All are needed |
| Work pattern | `startDate`, `endDate`, `parts` (`day`, `startTime`, `endTime`) | At least one part; `endDate` after `startDate` |
| Absence | `startDate`, `endDate`, `description` | `endDate` after `startDate`; `description` is optional |

In work pattern parts:

- `day` is a number from `1` (Monday) to `6` (Saturday). Sunday (`0`) is rejected.
- `startTime` and `endTime` are **ticks** (100 ns) since midnight, not text: one hour is `36000000000`, so 08:00 is `288000000000` and 17:00 is `612000000000`. `endTime` must be after `startTime` and before 24:00.
- Set `endDate`. A pattern without one is accepted, but its shifts are not published to the dashboard.

Times are UTC.

Responses use `samAcountName` (one `c`), while requests use `samAccountName`.

## Example

Create an employee, then give them a Monday shift from 08:00 to 17:00:

```bash
curl -X POST "http://localhost:5039/api/v1/users?id=10" \
  -H "Content-Type: application/json" \
  -d '{"firstName":"Frank Example","officeLocation":"Udenhout","email":"frank@example.com","employeeNumber":"TEST-010","samAccountName":"test.user10"}'

curl -X POST "http://localhost:5039/api/v1/work-patterns?id=10" \
  -H "Content-Type: application/json" \
  -d '{"startDate":"2026-01-01","endDate":"2030-12-31","parts":[{"day":1,"startTime":288000000000,"endTime":612000000000}]}'
```

## Errors

| Status | When |
| --- | --- |
| `400` | Validation failed (the body is plain text listing the reasons), or a new record could not be saved, for example a duplicate employee id |
| `404` | The record does not exist |
