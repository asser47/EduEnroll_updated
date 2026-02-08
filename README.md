# EduEnroll - Course Registration API

A .NET 8 backend API for an EdTech course registration platform built with Clean Architecture, CQRS pattern, and hybrid ORM approach (EF Core + Dapper).

## 🏗️ Architecture

```
EduEnroll/
├── EduEnroll.Api/           # ASP.NET Core Web API
├── EduEnroll.Application/   # CQRS Commands & Queries (MediatR)
├── EduEnroll.Domain/        # Entities & Repository Interfaces
├── EduEnroll.Infrastructure/# EF Core DbContext, Dapper, Repositories
└── EduEnroll.Tests/         # xUnit Unit Tests
```

## 🛠️ Technologies

- **.NET 8** - Framework
- **SQL Server (LocalDB)** - Database
- **Entity Framework Core 8** - ORM for write operations
- **Dapper** - Micro-ORM for high-performance reads
- **MediatR** - CQRS pattern implementation
- **JWT Bearer** - Authentication
- **Serilog** - Structured logging
- **xUnit + Moq** - Unit testing

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server LocalDB](https://docs.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) (included with Visual Studio)
- **Or** a SQL Server instance (update connection string accordingly)

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/your-username/EduEnroll.git
cd EduEnroll
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Apply Database Migrations

```bash
dotnet ef database update --project EduEnroll.Infrastructure --startup-project EduEnroll.Api
```

**This will:**
- Create the `EduEnrollDb` database in LocalDB
- Apply migrations to create tables
- Seed initial data (2 student, 3 courses)

### 4. Run the API

```bash
dotnet run --project EduEnroll.Api
```

The API will be available at:
- **Swagger UI**: https://localhost:5001/swagger
- **HTTP**: http://localhost:5000

### 5. Run Unit Tests

```bash
dotnet test
```

## 🔐 Seeded Test Data

| Type | Data |
|------|------|
| **Student** | Email: `john.doe@example.com`, Password: `Student123!` |
| **Course 1** | "Introduction to Programming" (Mar 1-31, 2026, 30 seats) |
| **Course 2** | "Advanced Database Design" (Apr 1-30, 2026, 25 seats) |

## 📡 API Endpoints

### Authentication (Public)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/login` | Login and receive JWT token |

**Request:**
```json
{
  "email": "john.doe@example.com",
  "password": "Student123!"
}
```

### Course Catalog (Public) - Uses Dapper

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/courses` | Get all available courses |

### Enrollments (Requires JWT)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/enrollments` | Enroll in a course |

**Request:** (Include `Authorization: Bearer <token>` header)
```json
{
  "courseId": 1
}
```

## ⚙️ Business Rules

The enrollment endpoint enforces the following rules (returns 400 Bad Request on violation):

1. **No Double Booking**: Students cannot enroll in courses that overlap in time with their existing enrollments.
2. **Capacity Limits**: Courses cannot exceed their maximum capacity.
3. **Uniqueness**: Students cannot enroll in the same course twice.

## 🧪 Testing with Swagger

1. Navigate to https://localhost:5001/swagger
2. **Login**: Execute POST `/api/login` with the seeded credentials
3. **Authorize**: Click "Authorize" button, enter `Bearer <your-token>`
4. **Get Courses**: Execute GET `/api/courses`
5. **Enroll**: Execute POST `/api/enrollments` with a course ID

## 📝 Configuration

### Connection String (appsettings.json)

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EduEnrollDb;Trusted_Connection=True;..."
}
```

### JWT Settings

```json
"JwtSettings": {
  "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
  "Issuer": "EduEnroll",
  "Audience": "EduEnrollApi"
}
```

## 🏆 Bonus Features Implemented

- ✅ **Unit Tests**: Comprehensive tests for business rules
- ✅ **Concurrency Handling**: Row versioning for race conditions
- ✅ **Logging**: Serilog with console and file sinks

## 📁 Project Structure Highlights

| Component | Pattern/Technology |
|-----------|-------------------|
| `GET /api/courses` | Dapper (high-performance read) |
| `POST /api/enrollments` | EF Core + CQRS Command |
| `POST /api/login` | JWT Token generation |
| Business Rules | Command Handler validation |

## 📄 License

This project is created for assessment purposes.
"# edu_enroll_updated" 
