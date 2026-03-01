# Wonga Assessment

Login/registration app. React, C# .NET 8, PostgreSQL, Docker.

---

## Prerequisites

- **Docker (recommended):** [Docker Desktop](https://docs.docker.com/get-docker/)
- **Local dev:** [.NET 8 SDK](https://dotnet.microsoft.com/download), [Node.js 18+](https://nodejs.org/), [PostgreSQL](https://www.postgresql.org/)

---

## How to Run

### Option 1: Docker (recommended)

Starts frontend, backend, and PostgreSQL together:

```bash
docker compose up --build
```

- **App:** http://localhost:3000
- **API (Swagger):** http://localhost:5000/swagger
- **PostgreSQL:** localhost:5432 (user: postgres, password: postgres)

If `docker compose` fails, try `docker-compose`.

### Option 2: Local development

1. **PostgreSQL:** Create the database: `CREATE DATABASE wonga_assessment;`
2. **Credentials:** If your password is not `postgres`, copy `backend/src/WongaAssessment.API/appsettings.Local.json.example` to `appsettings.Local.json` and set your connection string (this file is gitignored).
3. **Backend:**
   ```bash
   cd backend
   dotnet run --project src/WongaAssessment.API
   ```
4. **Frontend** (in another terminal):
   ```bash
   cd frontend
   npm install
   npm run dev
   ```
5. Open http://localhost:5173. Vite proxies `/api` to the backend.

---

## How It Works

### Authentication flow

1. **Register:** User submits form → API checks email uniqueness → password hashed with BCrypt → user saved → JWT returned → user is logged in.
2. **Login:** User submits credentials → API verifies password → JWT returned.
3. **User Details:** Route is protected; `ProtectedRoute` checks token. If missing, redirects to login; otherwise shows first name, last name, and email.

### Security

- Passwords hashed with BCrypt; never stored in plain text.
- JWT used for stateless authentication.
- Same error message for invalid email or password to avoid user enumeration.
- User details endpoint requires a valid JWT.

### Future improvements

- **Rate limiting** – The login and register endpoints currently have no rate limiting. In production, this would allow brute-force attacks (trying many passwords) or credential stuffing. Adding rate limiting (e.g. per IP or per email) would throttle failed attempts and protect against these attacks. ASP.NET Core supports this via `AspNetCoreRateLimit` or similar middleware.

### Backend structure

- **Core:** Entities and interfaces
- **Infrastructure:** DbContext, repositories, BCrypt, JWT
- **API:** Controllers and DTOs

Uses interfaces between layers so implementations can be swapped or split out later if needed.

---

## Project Structure

```
wonga-assessment/
├── backend/
│   ├── src/
│   │   ├── WongaAssessment.API/        # Controllers, JWT, Program
│   │   ├── WongaAssessment.Core/       # User entity, interfaces
│   │   └── WongaAssessment.Infrastructure/  # DbContext, repositories, BCrypt
│   └── tests/
│       ├── WongaAssessment.UnitTests/
│       └── WongaAssessment.IntegrationTests/
├── frontend/
│   └── src/
│       ├── api/authApi.js
│       ├── context/AuthContext.jsx
│       ├── components/ProtectedRoute.jsx
│       └── pages/Register, Login, UserDetails
├── docker-compose.yml
├── build.ps1
└── build.sh
```

---

## API Reference

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/register` | No | Register a new user |
| POST | `/api/auth/login` | No | Log in |
| GET | `/api/users/me` | Yes | Get current user (Bearer token) |

### Testing the API

**Swagger UI:** http://localhost:5000/swagger (when backend is running)

**Postman:** Import `Wonga-Assessment.postman_collection.json` from the project root. Run Login first; the token is saved for the User Details request.

**Postman / cURL – Register:**
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"firstName":"John","lastName":"Doe","email":"john@example.com","password":"password123"}'
```

**Login:**
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"john@example.com","password":"password123"}'
```

**User details (with token):**
```bash
curl http://localhost:5000/api/users/me -H "Authorization: Bearer <token>"
```

---

## Tests

```bash
dotnet test
```

- **Unit tests:** AuthController (mocked dependencies), BCryptPasswordHasher.
- **Integration tests:** Full API flow; in-memory DB (no PostgreSQL required).

---

## Build Script

**Windows:** `.\build.ps1` (add `-Docker` to build Docker images)  
**Unix:** `./build.sh` (add `--docker` to build Docker images)

---

