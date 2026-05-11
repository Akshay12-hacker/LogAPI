# LogAPI

ASP.NET Core Web API for storing application logs in SQL Server database `ApplicationLogs`, table `SocietyLogs`.

## Project Structure

- `Controllers`: HTTP endpoints.
- `Models/Entities`: EF Core entity models.
- `DTOs`: Request and response contracts.
- `DTOs/Validators`: FluentValidation validators.
- `Repository`: Database access implementation.
- `Interfaces`: Repository and service contracts.
- `Services`: Business logic.
- `Data`: EF Core `DbContext`.
- `Middleware`: Global exception handling.
- `Helpers`: API response and shared exception helpers.
- `Mappings`: AutoMapper profiles.

## Package Installation Commands

```powershell
dotnet add .\LogAPI\LogAPI.csproj package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.10
dotnet add .\LogAPI\LogAPI.csproj package Microsoft.EntityFrameworkCore.Design --version 8.0.10
dotnet add .\LogAPI\LogAPI.csproj package AutoMapper.Extensions.Microsoft.DependencyInjection --version 12.0.1
dotnet add .\LogAPI\LogAPI.csproj package FluentValidation.AspNetCore --version 11.3.0
dotnet add .\LogAPI\LogAPI.csproj package Swashbuckle.AspNetCore --version 6.6.2
```

## Migration Commands

Run these from `C:\Users\anil kumar sahu\source\repos\LogAPI`.

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project .\LogAPI\LogAPI.csproj --startup-project .\LogAPI\LogAPI.csproj
dotnet ef database update --project .\LogAPI\LogAPI.csproj --startup-project .\LogAPI\LogAPI.csproj
```

## Run Commands

```powershell
dotnet restore .\LogAPI\LogAPI.csproj
dotnet build .\LogAPI\LogAPI.csproj
dotnet run --project .\LogAPI\LogAPI.csproj
```

Swagger is available at `/swagger` in the Development environment.

## Sample Requests

Create log:

```http
POST /api/SocietyLogs HTTP/1.1
Content-Type: application/json

{
  "endPoint": "/api/orders",
  "request": "{\"orderId\":123}",
  "response": "{\"status\":\"created\"}",
  "ip": "127.0.0.1",
  "updateBy": "system",
  "httpBurp": "HTTP/1.1",
  "method": "POST"
}
```

Successful create response:

```json
{
  "success": true,
  "message": "Society log created successfully.",
  "data": {
    "id": 1,
    "endPoint": "/api/orders",
    "request": "{\"orderId\":123}",
    "response": "{\"status\":\"created\"}",
    "ip": "127.0.0.1",
    "isActive": true,
    "isDeleted": false,
    "createdDate": "2026-05-11T12:30:00Z",
    "updateBy": "system",
    "updatedDate": null,
    "httpBurp": "HTTP/1.1",
    "method": "POST"
  },
  "errors": null
}
```

Other endpoints:

```http
GET /api/SocietyLogs
GET /api/SocietyLogs/1
PUT /api/SocietyLogs/1
DELETE /api/SocietyLogs/1
```

`DELETE` performs a soft delete by setting only `IsDeleted = true` and `IsActive = false`.
