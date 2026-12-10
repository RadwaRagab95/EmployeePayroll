# Employee Payroll
Employee management and monthly payslip calculation.

Backend: ASP.NET Core (.NET 10) + EF Core + SQL Server. Frontend: React + TypeScript + SCSS.
## Run it
### local
# terminal 1: API (creates the database, applies migrations and seeds 12 employees)
dotnet run --project src/Payroll.Api --launch-profile http
# terminal 2: client
cd client

npm install

npm run dev

- Client: http://localhost:5173
- API: http://localhost:5205 (OpenAPI document at `/openapi/v1.json`, health check at `/health`)
The local connection string lives in `appsettings.Development.json` and uses LocalDB.

### Tests

```bash
dotnet test          # backend unit tests
cd client && npm test   # frontend validation tests
```

## Architecture

```
src/
  Payroll.Domain          entities and business rules, no dependencies
  Payroll.Application     use cases, DTOs, abstractions (repository, unit of work), configuration binding
  Payroll.Infrastructure  EF Core, repository implementation, migrations, seeding
  Payroll.Api             controllers, global error handling, DI wiring
tests/Payroll.UnitTests   xUnit tests, no database and no network
client/                   React app (api / features / components / hooks / shared)
```
## Payroll rules and assumptions

- Gross = base salary + sum of configured allowances (fixed amounts, the same for every employee).
- Income tax is progressive and calculated on **gross**. Default config: 0% up to 5,000, 10% from 5,000 to 15,000, 20% above. Only the part of the salary inside a bracket is taxed at that bracket's rate; a salary exactly on a boundary is not taxed at the next rate.
- Social insurance = rate × min(base salary, cap). The cap is the maximum insurable salary (default rate 10%, cap 8,000).
- Net = gross − tax − insurance − other fixed deductions.
- **Rounding**: every deduction and allowance is rounded once to 2 decimals using `MidpointRounding.AwayFromZero` (0.005 becomes 0.01). Gross and net are sums of already rounded values, so a payslip always adds up to the cent.
- Inactive employees get no payslip (422).
- A payslip cannot be generated for a month before the hire month. The hire month itself is paid in full (no proration).
- If deductions exceed gross, the calculation is rejected (422) instead of returning a negative net.
- Month format is `yyyy-MM`. "Today" is the server's UTC date.

## API

| Method | Route | Description |
|---|---|---|
| GET | `/api/employees?search=&department=&page=&pageSize=` | Paged list (page size capped at 100) |
| GET | `/api/employees/{id}` | Get one |
| POST | `/api/employees` | Create |
| PUT | `/api/employees/{id}` | Update |
| DELETE | `/api/employees/{id}` | Delete |
| GET | `/api/employees/{id}/payslip?month=2026-03` | Monthly payslip |
| GET | `/health` | Health check including database |

## Authentication and authorization
- `POST /api/auth/login` returns a signed JWT (60 minutes) with the claims `sub`, `email`, `role` and `employeeId`.
- Two roles: **HR** (full access) and **Employee** (can only view their own payslip).
- Authorization is enforced **on the server**:
  - Every endpoint requires authentication by default (fallback policy); only login and `/health` are anonymous.
  - Employee CRUD requires the `HR` role.
  - The payslip endpoint uses resource based authorization (`PayslipAccessHandler`): HR can read any payslip, an employee only the one linked to their account. Other requests get 403
  - Passwords are hashed with ASP.NET Core's `PasswordHasher`. Login returns the same error for an unknown email and a wrong password.
- **IMPORTANT**: the signing key is read from `Jwt:Key`. `appsettings.Development.json` holds a development-only key so that the project runs after a clone; in any other environment set the `Jwt__Key` environment variable (at least 32 characters). The app refuses to start without a valid key.

- Demo accounts (development seed, password `Demo#12345`):

| Email | Role |
|---|---|
| `hr@example.com` | HR |
| `radwa.ahmed@example.com` | Employee (own payslip only) |
| `omar.hassan@example.com` | Employee (own payslip only) |

- The seed password and the development signing key are for local development only.

# AI usage

I used Claude AI throughout this assessment especially in the front end part to integrate with the API calls.





