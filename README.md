# INFOTECH DEVELOPMENT SYSTEM COLLEGES, INC. SEMS

A complete ASP.NET Core 8 Student Enrollment & Management System (SEMS) for **INFOTECH DEVELOPMENT SYSTEM COLLEGES, INC.**

## Features

- Public academic website matching the requested royal-blue and gold design language.
- Student portal for registration status, document upload, payment submission, enrollment, notifications, profile, and enrollment slip.
- Registrar/admin portal for dashboards, payment verification, student management, subject management, enrollment records, reports, and user administration.
- REST API endpoints for auth, students, payments, enrollment, and notifications.
- EF Core Code First SQL Server infrastructure.
- ASP.NET Core Identity role-based authentication.
- JWT bearer API authentication configuration.
- File storage abstraction for document and payment proof uploads.
- Email notification abstraction.
- HTML-based enrollment slip generation endpoint ready for PDF renderer integration.
- Bootstrap 5 responsive UI with custom IDSC theme.

## Project Structure

```text
SEMS.sln
├── SEMS.Domain
├── SEMS.Application
├── SEMS.Infrastructure
└── SEMS.Web
```

## Getting Started

> This repository is ready for .NET 8. Install the .NET 8 SDK before running commands.

```bash
dotnet restore SEMS.sln
dotnet ef database update --project SEMS.Infrastructure --startup-project SEMS.Web
dotnet run --project SEMS.Web
```

Default seeded roles and demo users are created at startup:

| Role | Email | Password |
| --- | --- | --- |
| Registrar | registrar@idsc.edu.ph | Admin@12345 |
| Student | student@idsc.edu.ph | Student@12345 |

## Branding

- Institution: INFOTECH DEVELOPMENT SYSTEM COLLEGES, INC.
- Tagline: Empowering Futures with Dedicated Service
- Primary: `#0A3D91`
- Accent: `#F4C542`
