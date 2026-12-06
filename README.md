# Helpdesk Ticketing System

An IT helpdesk ticketing system built with ASP.NET Core MVC. Users raise support tickets, technicians manage them through a queue, and every change is recorded in an audit log.

## Features

- User registration and login (ASP.NET Core Identity)
- Role-based access: User, Technician, Admin
- Raise and track tickets by category and priority
- Technician queue sorted by priority
- Assign tickets and update status
- Comments and staff-only internal notes
- Audit history on every ticket
- Staff dashboard with ticket stats

## Tech stack

C#, .NET 10, ASP.NET Core MVC, Entity Framework Core, SQL Server (LocalDB), Bootstrap

## Run locally

```bash
git clone https://github.com/YOUR-USERNAME/HelpdeskTicketing.git
cd HelpdeskTicketing
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run
```

Demo accounts are created on first run:
- Admin: `admin@helpdesk.com` / `Something@2246`
- Technician: `tech@helpdesk.com` / `Something@2246`