# Virtual Event Ticketing System

A web app for publishing virtual events and selling tickets, built with ASP.NET Core MVC.
Group project for COMP 2139 (Web Application Development) at George Brown College.

**Team:** Yatin Korat, Yash Zinzuvadiya

## Screenshots

### Home

![Home page](docs/screenshots/home.jpg)

### Events

![Events page](docs/screenshots/events.jpg)

### Log in

![Log in page](docs/screenshots/login.jpg)

### Admin analytics

![Admin analytics page](docs/screenshots/analytics.jpg)

## Features
- Browse events, with live search, category and date filters, and sorting
- Register, log in and reset a password (ASP.NET Core Identity)
- Buy tickets with availability checks, and view your own purchases
- Rate events you have tickets for
- Edit your profile and picture
- Admin tools: create, edit and delete events, and view sales analytics

## Built with
ASP.NET Core MVC (.NET 9), C#, Entity Framework Core, PostgreSQL, Bootstrap, jQuery

## Run it locally
You need the .NET 9 SDK and PostgreSQL. Run these from the `GBC_Ticketing_Group_101` project folder.

1. Store your settings as user secrets (they stay outside the repository):
   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=EventTicketing;Username=postgres;Password=<your password>"
   dotnet user-secrets set "SeedAdmin:Email" "<admin email>"
   dotnet user-secrets set "SeedAdmin:Password" "<admin password>"
   ```
2. Create the database:
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```
3. Start the app and open the address it prints:
   ```
   dotnet run
   ```

Confirmation and password reset emails are written to the console, not sent.
