# Task Management API

ASP.NET Core Web API (net10.0) + Entity Framework Core (Code First) + SQL Server + JWT Bearer.
Folder structure and coding style follow the HRMS project (Controllers / Models / Dtos / DbContexts / Enums).

## Run

1. Edit the connection string in `TaskManagement/appsettings.json` (`ConnectionStrings:TaskManagementContext`).
2. From the `TaskManagement` project folder:

```bash
dotnet tool install --global dotnet-ef      # once
dotnet ef migrations add init
dotnet ef database update
dotnet run --launch-profile https
```

3. Test with `TaskManagement.http` (VS / VS Code) : Signup, Login, copy the token, then call the task endpoints.
   Swagger is at https://localhost:7291/swagger but it has no Authorize button, so use the `.http` file for the task endpoints.

## Endpoints

| Method | Route                          | Notes                                                           |
|--------|--------------------------------|-----------------------------------------------------------------|
| POST   | /api/auth/Signup               | Rejects duplicate email and duplicate username                  |
| POST   | /api/auth/Login                | Email + password, returns JWT (claims : UserId, Username, Email) |
| GET    | /api/tasks/GetByCriteria       | Tasks of the logged-in user, filter by `Title` or `StatusId`    |
| GET    | /api/tasks/GetById/{id}        | BadRequest if the task belongs to another user                  |
| POST   | /api/tasks/Add                 | Validates `FromDate <= ToDate`                                  |
| PUT    | /api/tasks/Update              | BadRequest if the task belongs to another user                  |
| DELETE | /api/tasks/Delete/{id}         | BadRequest if the task belongs to another user                  |

## Lookups (seeded with HasData)

| Id | MajorCode | MinorCode | Name          |
|----|-----------|-----------|---------------|
| 1  | 1         | 0         | Task Statuses |
| 2  | 1         | 1         | Initiated     |
| 3  | 1         | 2         | In Progress   |
| 4  | 1         | 3         | Completed     |
| 5  | 1         | 4         | Cancelled     |
