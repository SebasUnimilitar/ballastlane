# Invoice Flow API - Complete Setup & Testing Guide

## Overview

**Invoice Flow** is a .NET 8 Minimal API application for managing invoices with an automated approval workflow based on amount and vendor status. It demonstrates Clean Architecture, JWT authentication, and design patterns in a production-ready scenario.

### Key Features

- JWT-based authentication & authorization
- Multi-level approval workflow (Manager → Director → VP)
- Invoice CRUD operations with ownership validation
- Approval history tracking & audit trail
- Role-based access control (Admin, Manager, Director, User)
- SQLite database with no ORM (direct SQL queries)
- Swagger/OpenAPI documentation with JWT authentication

---

## Prerequisites

- **.NET 8 SDK** ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))
- **Postman** (optional, for manual API testing) ([Download](https://www.postman.com/downloads/))
- **SQLite Browser** (optional, for viewing database) ([Download](https://sqlitebrowser.org/))

---

## Installation & Setup

### Step 1: Navigate to Project

```bash
cd c:\InfoSebas\Dev\ballastlane\InvoiceFlow
```

### Step 2: Restore NuGet Packages

```bash
dotnet restore
```

### Step 3: Build Project

```bash
dotnet build
```

**Expected Output:**

```
Build succeeded in X.Xs
```

### Step 4: Run Application

```bash
dotnet run
```

**Expected Output:**

```
info: InvoiceFlow.Database.DatabaseInitializer[0]
      Database connection successful
info: InvoiceFlow.Database.DatabaseInitializer[0]
      Database schema created/verified
info: InvoiceFlow.Database.DatabaseInitializer[0]
      Database seeded with demo data
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5268
```

The application will start on: **http://localhost:5268**

---

## Accessing the API

### Option 1: Swagger UI (Recommended for Manual Testing)

1. Open browser: **http://localhost:5268/swagger/ui/index.html**
2. You'll see all available endpoints documented
3. To authenticate:
   - Click **Authorize** button (lock icon at top)
   - Navigate to `/api/auth/login` endpoint first
   - Execute the login request with demo credentials
   - Copy the token from response
   - Go back to **Authorize** button
   - Paste token in format: `Bearer {token}`
   - Click **Authorize** - now all requests will include the token

### Option 2: Postman

1. Open Postman
2. Start with the `/api/auth/login` endpoint (see examples below)
3. Copy the token from response
4. Set `Authorization` header: `Bearer {token}`
5. Use token for all protected endpoints

### Option 3: cURL

```bash
# Login
curl -X POST http://localhost:5268/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "manager@example.com",
    "password": "ManagerPass123"
  }'

# Use returned token in Authorization header
curl -X GET http://localhost:5268/api/invoices \
  -H "Authorization: Bearer {token}"
```

---

## Demo Credentials

The database is seeded with 4 demo users:

| Email                | Password        | Role     |
| -------------------- | --------------- | -------- |
| admin@example.com    | AdminPass123    | Admin    |
| manager@example.com  | ManagerPass123  | Manager  |
| director@example.com | DirectorPass123 | Director |
| user@example.com     | UserPass123     | User     |

**Use these credentials to login and test the API.**

---

## Database Location

The SQLite database file is created automatically on first run:

```
C:\InfoSebas\Dev\ballastlane\InvoiceFlow\invoiceflow.db
```

You can view it with SQLite Browser to inspect tables, data, etc.

---

## API Endpoints Summary

### Authentication (No Token Required)

- `POST /api/auth/register` - Create new user account
- `POST /api/auth/login` - Get JWT token

### Invoices (Token Required)

- `GET /api/invoices` - List all invoices (accessible to all authenticated users)
- `GET /api/invoices/{id}` - Get invoice detail
- `POST /api/invoices` - Create new invoice
- `PUT /api/invoices/{id}` - Update invoice (only Pending status)
- `DELETE /api/invoices/{id}` - Delete invoice (only Pending status)

### Approvals (Token Required)

- `POST /api/invoices/determine-approvers` - Get required approvers for an amount (reference only)

---

## Quick Test Flow

### 1. Login and Get Token

Open Swagger UI and test with:

**Endpoint:** POST /api/auth/login

**Request Body:**

```json
{
  "email": "manager@example.com",
  "password": "ManagerPass123"
}
```

**Response:**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "manager@example.com",
  "role": "Manager",
  "expiresAt": "2025-12-15T13:30:00Z"
}
```

Save the `token` value.

### 2. Authorize in Swagger

1. Click **Authorize** button (lock icon)
2. Paste token in format: `Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...`
3. Click **Authorize**

Now all protected endpoints will automatically include your token.

### 3. Create an Invoice

**Endpoint:** POST /api/invoices

**Request Body:**

```json
{
  "invoiceNumber": "INV-2025-001",
  "amount": 5000,
  "vendorName": "Tech Supplies Inc",
  "isPreferredVendor": false,
  "description": "IT Equipment"
}
```

**Response:** Invoice created with ID

### 4. Determine Approvers

**Endpoint:** POST /api/invoices/determine-approvers

**Request Body:**

```json
{
  "amount": 5000,
  "isPreferredVendor": false
}
```

**Response:**

```json
{
  "approvers": ["Manager", "Director"]
}
```

### 5. Update or Delete Invoice

**Endpoint:** PUT /api/invoices/{id} or DELETE /api/invoices/{id}

**Note:** Changes only work for invoices in "Pending" status

---

## Approval Rules Reference

The `determine-approvers` endpoint shows which approvers would be needed for a given amount:

| Amount          | Normal Vendor         | Preferred Vendor |
| --------------- | --------------------- | ---------------- |
| < $1,000        | Manager               | (None)           |
| $1,000 - $9,999 | Manager, Director     | Director         |
| >= $10,000      | Manager, Director, VP | Director, VP     |

**Note:** This endpoint provides reference information about approval requirements. The system no longer maintains approval workflow history.

---

## Troubleshooting

### Error: "no such table: Users"

**Problem:** Database hasn't been initialized yet.

**Solution:**

1. Verify application started successfully with `dotnet run`
2. Check logs for database initialization messages
3. If database file doesn't exist, wait a few seconds - it will be created
4. If issue persists:
   - Delete `invoiceflow.db` file
   - Restart application: `dotnet run`
   - Database will be recreated with seed data

### Error: "Invalid credentials"

**Problem:** Email or password is incorrect.

**Solution:**

- Use exact credentials from Demo Credentials section above
- Passwords are case-sensitive
- Verify you're using the correct email format

### Error: "JWT was not well-formed" or token issues

**Problem:** Token format is incorrect or expired.

**Solution:**

- Get a fresh token from `/api/auth/login`
- Use format: `Authorization: Bearer {token}` (with space between Bearer and token)
- Token expires in 60 minutes (configured in appsettings.json)
- Check Swagger **Authorize** dialog has correct format

### Port Already in Use (5268)

**Problem:** Port 5268 is already in use by another application.

**Solution:**

```bash
# Option 1: Use different port
dotnet run --urls "http://localhost:5269"

# Option 2: Kill process using port 5268 (PowerShell)
netstat -ano | findstr :5268
taskkill /PID {PID} /F
```

### Swagger Not Loading

**Problem:** Swagger UI shows blank page.

**Solution:**

1. Clear browser cache (Ctrl+Shift+Delete)
2. Try incognito/private window
3. Check browser console for errors (F12)
4. Verify API is running on correct port

---

## Project Structure

```
InvoiceFlow/
├── Database/
│   ├── schema.sql              # Database tables definition
│   ├── seed-data.sql           # Demo users and invoices
│   └── DatabaseInitializer.cs  # Auto-initialization on startup
├── DataAccess/
│   ├── Interfaces/
│   │   ├── IUserRepository.cs
│   │   ├── IInvoiceRepository.cs
│   │   └── IApprovalHistoryRepository.cs
│   └── Repositories/
│       ├── UserRepository.cs          # SQL direct (no ORM)
│       ├── InvoiceRepository.cs
│       └── ApprovalHistoryRepository.cs
├── Models/
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── Invoice.cs
│   │   └── ApprovalHistory.cs
│   ├── DTOs/
│   │   ├── LoginRequest.cs
│   │   ├── RegisterRequest.cs
│   │   ├── AuthResponse.cs
│   │   ├── CreateInvoiceRequest.cs
│   │   ├── UpdateInvoiceRequest.cs
│   │   ├── ApproveInvoiceRequest.cs
│   │   ├── InvoiceDto.cs
│   │   └── ApprovalHistoryDto.cs
│   └── InvoiceRequest.cs
├── Services/
│   ├── IAuthService.cs
│   ├── AuthService.cs              # Login/Register logic
│   ├── IApprovalService.cs
│   ├── ApprovalService.cs          # Approval rules
│   ├── ApprovalStrategies.cs       # Strategy Pattern
│   ├── LoggingApprovalStrategyDecorator.cs
│   ├── IInvoiceService.cs
│   └── InvoiceService.cs           # Invoice CRUD
├── Extensions/
│   ├── JwtExtensions.cs            # JWT configuration
│   └── SwaggerExtensions.cs        # Swagger/OpenAPI config
├── Middleware/
│   └── ExceptionHandlerMiddleware.cs  # Global error handling
├── appsettings.json                # Configuration
├── appsettings.Development.json    # Dev-specific settings
├── launchSettings.json             # Run profiles
├── Program.cs                      # Entry point & middleware
├── invoiceflow.db                  # SQLite (created at runtime)
└── POSTMAN_EXAMPLES.md             # Example API requests
```

---

## Configuration Files

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=invoiceflow.db"
  },
  "Jwt": {
    "SecretKey": "YourSuperSecretKeyMinimum32CharactersLongForJWT!",
    "Issuer": "InvoiceFlow",
    "Audience": "InvoiceFlowUsers",
    "ExpirationMinutes": 60
  }
}
```

**JWT Settings:**

- **SecretKey:** Used to sign and validate tokens (change in production!)
- **ExpirationMinutes:** Token validity duration (60 = 1 hour)

**Connection String:**

- **Data Source:** SQLite database location (relative = project folder)

---

## Running Tests

### Build & Run Tests

```bash
cd ..\InvoiceFlow.Test
dotnet test
```

### Manual API Testing

Use Swagger UI or follow the Quick Test Flow section above.

---

## Development Notes

### Architecture Patterns Used

1. **Repository Pattern** - Data access abstraction (IRepository interfaces)
2. **Strategy Pattern** - Approval workflow rules (ApprovalStrategies)
3. **Decorator Pattern** - Logging wrapper for approvals (LoggingApprovalStrategyDecorator)
4. **Template Method Pattern** - Invoice status updates
5. **Clean Architecture** - Clear separation between layers (Models, Services, DataAccess)

### Adding New Endpoints

1. Create DTO if needed (Models/DTOs/)
2. Add endpoint in Program.cs using `app.MapGet/MapPost/etc`
3. Add `.RequireAuthorization()` if protected
4. Add `.Produces()` for response status codes
5. Test in Swagger UI

### Modifying Database

1. Update `Database/schema.sql` for schema changes
2. Update repository interfaces and implementations
3. Run `dotnet run` - DatabaseInitializer runs on startup
4. Schema changes are idempotent (safe to re-run)

### Authentication Flow

```
1. User sends credentials → POST /api/auth/login
2. AuthService validates BCrypt password
3. JWT token generated with claims (sub, role, email)
4. Token returned to client
5. Client includes token in Authorization header for protected endpoints
6. JwtBearer middleware validates token signature and expiration
7. Claims extracted from token and available in HttpContext
```

---

## Technical Stack

| Component        | Technology                | Version                               |
| ---------------- | ------------------------- | ------------------------------------- |
| Framework        | ASP.NET Core Minimal APIs | .NET 8                                |
| Database         | SQLite (Direct SQL)       | Latest                                |
| Authentication   | JWT                       | System.IdentityModel.Tokens.Jwt 8.0.0 |
| Password Hashing | BCrypt                    | BCrypt.Net-Next 4.0.3                 |
| Documentation    | Swagger/OpenAPI           | Swashbuckle.AspNetCore                |

---

## Security Features

- ✅ JWT authentication with expiration
- ✅ Password hashing with BCrypt (never stored plaintext)
- ✅ Role-based authorization checks
- ✅ Ownership validation (users access only their invoices)
- ✅ Parameterized SQL queries (prevents SQL injection)
- ✅ HTTP status code validation (400, 401, 403, 404)
- ✅ CORS configured for frontend integration
- ✅ Centralized exception handling (no stack traces exposed)

---

## API Response Format

### Success Response Example

```json
{
  "id": 1,
  "invoiceNumber": "INV-2025-001",
  "amount": 5000,
  "status": "Pending",
  "createdAt": "2025-12-15T10:30:00Z"
}
```

### Error Response Example

```json
{
  "message": "User-friendly error message"
}
```

### HTTP Status Codes

- **200 OK** - Successful request
- **201 Created** - Resource created
- **204 No Content** - Delete successful
- **400 Bad Request** - Validation error
- **401 Unauthorized** - Missing/invalid token
- **403 Forbidden** - Permission denied
- **404 Not Found** - Resource doesn't exist

---

## Production Considerations

1. **JWT Secret Key** - Change in production (use environment variables)
2. **Database Backup** - Regular backups of invoiceflow.db
3. **Logging** - Configure structured logging (JSON, etc.)
4. **CORS** - Update allowed origins for production domain
5. **HTTPS** - Always use HTTPS in production
6. **Rate Limiting** - Add request rate limiting
7. **Audit Trail** - Already implemented via ApprovalHistory

---

## Next Steps

1. **Test API** - Use Swagger UI to explore all endpoints
2. **View Database** - Open `invoiceflow.db` with SQLite Browser to see tables/data
3. **Study Code** - Examine repository pattern and approval logic
4. **Implement Frontend** - Build React UI connected to these endpoints
5. **Run Tests** - Execute unit and integration tests
6. **Add Features** - Extend with custom approval rules, reports, etc.

---

## Support & Troubleshooting Checklist

- [ ] Application runs with `dotnet run`
- [ ] Database initializes (log shows "Database seeded")
- [ ] Swagger UI loads at http://localhost:5268/swagger/ui/index.html
- [ ] Can login with demo credentials
- [ ] Can create an invoice
- [ ] Token appears valid in Swagger Authorize
- [ ] Can view approval history

If stuck, check logs in console for detailed error messages.

---

**Ready? Start with:** `dotnet run` then visit **http://localhost:5268/swagger/ui/index.html** 🚀

                           ↓
                    CORS Policy Check
                           ↓

┌─────────────────────────────────────────────────────────────┐
│ .NET 8 Web API Backend │
│ (http://localhost:5268) │
│ │
│ POST /api/invoices/determine-approvers │
│ ↓ │
│ ┌──────────────────────────────────────────────────────┐ │
│ │ ExceptionHandlerMiddleware │ │
│ │ - Validates input │ │
│ │ - Catches exceptions │ │
│ │ - Returns JSON error responses │ │
│ └──────────────────────────────────────────────────────┘ │
│ ↓ │
│ ┌──────────────────────────────────────────────────────┐ │
│ │ ApprovalService (IApprovalService) │ │
│ │ - Validates amount (≥ 0) │ │
│ │ - Logs processing │ │
│ └──────────────────────────────────────────────────────┘ │
│ ↓ │
│ ┌──────────────────────────────────────────────────────┐ │
│ │ Strategy Pattern Selection │ │
│ │ - SmallAmountStrategy (< $1,000) │ │
│ │ - MediumAmountStrategy ($1,000-$9,999) │ │
│ │ - LargeAmountStrategy (≥ $10,000) │ │
│ └──────────────────────────────────────────────────────┘ │
│ ↓ │
│ ┌──────────────────────────────────────────────────────┐ │
│ │ LoggingApprovalStrategyDecorator │ │
│ │ - Wraps strategy with logging │ │
│ │ - Logs strategy name and results │ │
│ └──────────────────────────────────────────────────────┘ │
│ ↓ │
│ ┌──────────────────────────────────────────────────────┐ │
│ │ ApplyVendorExceptions() │ │
│ │ - Removes Manager for preferred vendors │ │
│ └──────────────────────────────────────────────────────┘ │
│ ↓ │
│ Return Approvers List (JSON) │
└─────────────────────────────────────────────────────────────┘
↓
HTTP 200 OK Response
↓
┌────────────────────────────────────┐
│ Frontend displays Approvers │
│ (Visual workflow boxes/badges) │
└────────────────────────────────────┘

````

---

## Setup Instructions

### Prerequisites

- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download)
- **Node.js 18+** - [Download](https://nodejs.org/)
- **Git** (optional)

### Backend Setup

1. **Navigate to backend directory:**

   ```powershell
   cd c:\InfoSebas\Dev\arroyo\InvoiceFlow
````

2. **Restore NuGet packages:**

   ```powershell
   dotnet restore
   ```

3. **Run the application:**

   ```powershell
   dotnet run
   ```

   Expected output:

   ```
   info: Microsoft.Hosting.Lifetime[14]
         Now listening on: http://localhost:5268
   ```

4. **Access Swagger UI** (optional):
   - Open: `http://localhost:5268/swagger/index.html`

### Frontend Setup

1. **Navigate to frontend directory:**

   ```powershell
   cd c:\InfoSebas\Dev\arroyo\InvoiceFlow-front
   ```

2. **Install dependencies:**

   ```powershell
   npm install
   ```

3. **Start development server:**

   ```powershell
   npm run dev
   ```

   Expected output:

   ```
   VITE v5.x.x  ready in xxx ms

   ➜  Local:   http://localhost:5173/
   ```

4. **Open in browser:**
   - Navigate to: `http://localhost:5173/`

---

## API Usage

### Endpoint

```
POST /api/invoices/determine-approvers
```

### Request Body

```json
{
  "amount": 5000,
  "isPreferredVendor": false
}
```

### Response

```json
{
  "approvers": ["Manager", "Director"]
}
```

### Example with cURL

```bash
curl -X POST http://localhost:5268/api/invoices/determine-approvers \
  -H "Content-Type: application/json" \
  -d '{"amount": 5000, "isPreferredVendor": false}'
```

---

## Testing

### Run All Tests

```powershell
cd c:\InfoSebas\Dev\arroyo\InvoiceFlow.Test
dotnet test
```

**Test Coverage:**

- ✅ 10 Unit Tests (Business Logic)
- ✅ 10 Integration Tests (HTTP Endpoints)
- ✅ All 20 tests passing

### Run Specific Test File

```powershell
dotnet test --filter "ApprovalServiceUnitTests"
```

---

## Project Structure

```
arroyo/
├── InvoiceFlow/                          # Backend (.NET 8)
│   ├── Program.cs                        # Application entry point
│   ├── Models/
│   │   └── InvoiceRequest.cs             # DTO for invoice data
│   ├── Services/
│   │   ├── IApprovalService.cs           # Service interface
│   │   ├── ApprovalService.cs            # Main business logic
│   │   ├── IApprovalStrategy.cs          # Strategy pattern interface
│   │   ├── ApprovalStrategies.cs         # Strategy implementations
│   │   └── LoggingApprovalStrategyDecorator.cs
│   └── Middleware/
│       └── ExceptionHandlerMiddleware.cs # Centralized error handling
│
├── InvoiceFlow.Test/                     # Tests
│   ├── ApprovalServiceUnitTests.cs       # Unit tests
│   └── ApprovalEndpointIntegrationTests.cs # Integration tests
│
└── InvoiceFlow-front/                    # Frontend (Vue 3)
    ├── src/
    │   ├── App.vue
    │   └── components/
    └── public/
```

---

## Technology Stack

### Backend

- **.NET 8** - Web framework
- **ASP.NET Core** - Minimal APIs
- **xUnit** - Unit testing framework
- **Moq** - Mocking library
- **Swashbuckle** - Swagger/OpenAPI

### Frontend

- **Vue 3** (Composition API) - UI framework
- **TypeScript** (strict mode) - Type safety
- **Vite** - Build tool
- **Axios** - HTTP client
- **Vitest** - Unit testing
- **Playwright** - E2E testing

### Patterns & Principles

- **Template Method Pattern** - Strategy-based approval routing
- **Decorator Pattern** - Cross-cutting logging concerns
- **Dependency Injection** - Loose coupling
- **SOLID Principles** - Clean code architecture

---

## Troubleshooting

| Issue                   | Solution                                              |
| ----------------------- | ----------------------------------------------------- |
| **Port already in use** | Change port in Program.cs or stop conflicting service |
| **CORS errors**         | Check frontend URL matches CORS policy in Program.cs  |
| **Swagger not loading** | Verify backend is running on correct port             |
| **Tests failing**       | Run `dotnet clean` then `dotnet test`                 |

---

## Documentation

- **API Examples:** See `POSTMAN_EXAMPLES.md`
- **Code Comments:** Inline XML documentation in source files

---

## License

Open source for educational purposes.

---

**Last Updated:** December 2, 2025
