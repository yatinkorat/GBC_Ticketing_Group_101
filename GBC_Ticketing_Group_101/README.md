# Virtual Event Ticketing System
COMP2139 Assignment 1 - Group 101

## Team Members
- Yatin Korat - 101560107
- Yash Zinzuvadiya - [Student ID]

## Project Description
A web-based Virtual Event Ticketing System for hosting and managing virtual events. Users can browse events, search and filter by categories, and purchase tickets as guests without registration.

## Setup Instructions

### Prerequisites
- .NET 8.0 SDK or higher
- PostgreSQL (or SQL Server)
- Visual Studio 2022 or JetBrains Rider

### Installation Steps

1. Clone the repository
```
git clone https://github.com/yourusername/GBC_Ticketing_Group_101.git
```

2. Navigate to project folder
```
cd GBC_Ticketing_Group_101
```

3. Update database connection string in appsettings.json
```
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=EventTicketing;Username=postgres;Password=Yatin@123"
}
```

4. Apply database migrations
```
dotnet ef database update
```

5. Run the application
```
dotnet run
```

6. Open browser and navigate to https://localhost:5000

## Technologies Used
- ASP.NET Core MVC (.NET 8.0)
- C#
- Entity Framework Core
- PostgreSQL
- HTML, CSS, JavaScript
- Bootstrap

## Features Implemented

### Event Management
- Create, Read, Update, Delete (CRUD) operations for events
- Event listing with category filtering
- Event overview dashboard with statistics
- Low-ticket alerts for events with fewer than 5 tickets

### Search and Filtering
- Dynamic search by event title and date
- Filter by category, date range, and ticket availability
- Sort by title, date, or price

### Guest Ticket Purchasing
- Guest users can purchase tickets without authentication
- Ticket quantity selection
- Purchase confirmation page
- Guest contact information collection

### Database
- Normalized database schema
- Three core tables: Events, Categories, Purchases
- Entity Framework Core migrations
- Seed data for testing

### User Interface
- Responsive design for mobile, tablet, and desktop
- Modern, event-themed aesthetics
- Clear navigation and user-friendly interface

## Project Structure
```
GBC_Ticketing_Group_101/
├── Controllers/         # MVC Controllers
├── Models/             # Data models
├── Views/              # Razor views
├── Migrations/         # EF Core migrations
├── wwwroot/           # Static files (CSS, JS, images)
├── Data/              # Database context
├── appsettings.json   # Configuration
└── Program.cs         # Application entry point
```

## Database Schema
- **Events**: Stores event information (title, date, price, available tickets)
- **Categories**: Stores event categories (webinar, concert, workshop, conference)
- **Purchases**: Stores guest purchase records with contact information

## Contributors
This project was developed as part of COMP2139 - Web Application Development (.NET) at George Brown College.

## License
This project is for educational purposes only.