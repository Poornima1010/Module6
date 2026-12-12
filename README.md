# Module 6 — ASP.NET Core Web API

Open `Module6_ASPNET_Core_Web_API.sln` in Visual Studio 2026.
Restore NuGet packages, set `StudentDirectoryApi` as startup project, then press F5.
Swagger is enabled in Development.

Endpoints:
- GET `/api/students`
- GET `/api/students/{id}`
- POST `/api/students` with JSON `{ "name": "Nila", "department": "CSE" }`
- DELETE `/api/students/{id}`

The static list remains available while the API process runs. It resets after restart.
