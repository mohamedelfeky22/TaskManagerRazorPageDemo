# TaskManagerRazorPageDemo

A professional task management application built with ASP.NET Core Razor Pages demonstrating modern web development practices.

## 🎯 Project Overview

This is a fully functional task management system that demonstrates proficiency in:
- **ASP.NET Core 8.0** with Razor Pages
- **Entity Framework Core** with SQL Server database
- **Clean Architecture** and separation of concerns
- **CRUD operations** with proper validation
- **Responsive UI** using Bootstrap 5
- **Search and filtering** functionality
- **Data modeling** with proper relationships

## ✨ Key Features

- ✅ **Full CRUD Operations** - Create, Read, Update, Delete tasks
- ✅ **Task Properties** - Title, description, due date, priority, status
- ✅ **Priority Levels** - Low, Medium, High
- ✅ **Status Tracking** - Not Started, In Progress, Completed
- 🔍 **Search Functionality** - Search tasks by title or description
- 🎯 **Advanced Filtering** - Filter by priority and status
- ⚠️ **Overdue Detection** - Automatic highlighting of overdue tasks
- 📊 **Statistics Dashboard** - Visual overview with task metrics
- 📱 **Responsive Design** - Mobile-friendly Bootstrap interface

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 8.0
- **Pattern**: Razor Pages (MVVM)
- **Database**: SQL Server with Entity Framework Core 8.0
- **ORM**: Entity Framework Core
- **UI Framework**: Bootstrap 5
- **Icons**: Bootstrap Icons
- **Validation**: Data Annotations

## 📋 Prerequisites

Before running this project, ensure you have the following installed:

1. **.NET 8.0 SDK or later**
   - Download from: https://dotnet.microsoft.com/download
   - Verify installation: `dotnet --version`

2. **SQL Server or SQL Server Express**
   - SQL Server Express (free): https://www.microsoft.com/en-us/sql-server/sql-server-downloads
   - Or use SQL Server LocalDB (comes with Visual Studio)
   - Default instance name used: `.\SQLEXPRESS`

3. **A modern web browser** (Chrome, Firefox, Edge, Safari)

## 🚀 How to Run the Project

### Step 1: Clone the Repository

```bash
git clone https://github.com/mohamedelfeky22/TaskManagerRazorPageDemo.git
cd TaskManagerRazorPageDemo
```

### Step 2: Configure Database Connection (Optional)

The project is configured to use SQL Server Express by default. If you're using a different SQL Server instance, update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=TaskManagerDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `.\SQLEXPRESS` with your SQL Server instance name if different.

### Step 3: Restore Dependencies

```bash
dotnet restore
```

### Step 4: Apply Database Migrations

The database will be created automatically when you run the application. Alternatively, you can manually apply migrations:

```bash
dotnet ef database update
```

### Step 5: Build the Project

```bash
dotnet build
```

### Step 6: Run the Application

```bash
dotnet run
```

The application will start and display the URL (typically `http://localhost:5117`)

### Step 7: Open in Browser

Open your web browser and navigate to:
```
http://localhost:5117
```

The database will be automatically created with sample data on first run.

## 📁 Project Structure

```
TaskManagerRazorPageDemo/
├── Data/
│   └── ApplicationDbContext.cs      # Database context and seed data
├── Models/
│   └── TaskItem.cs                  # Task entity with validation
├── Pages/
│   ├── Tasks/
│   │   ├── Index.cshtml/.cs         # List all tasks
│   │   ├── Create.cshtml/.cs        # Create new task
│   │   ├── Edit.cshtml/.cs          # Edit existing task
│   │   ├── Details.cshtml/.cs       # View task details
│   │   └── Delete.cshtml/.cs        # Delete confirmation
│   ├── Shared/
│   │   └── _Layout.cshtml           # Main layout template
│   └── Index.cshtml/.cs             # Home page
├── Migrations/                       # EF Core migrations
├── wwwroot/                          # Static files (CSS, JS)
├── Program.cs                        # Application configuration
└── appsettings.json                 # Configuration settings
```

## 📝 Database Schema

**TaskItem Table:**
- `Id` (int) - Primary key, auto-increment
- `Title` (nvarchar(100)) - Required
- `Description` (nvarchar(500)) - Optional
- `DueDate` (datetime2) - Required
- `Priority` (int) - Enum: Low(0), Medium(1), High(2)
- `Status` (int) - Enum: NotStarted(0), InProgress(1), Completed(2)
- `CreatedAt` (datetime2) - Automatically set
- `UpdatedAt` (datetime2) - Optional, updated on edit

## 🔧 Troubleshooting

### Issue: Cannot connect to SQL Server

**Solution**: 
- Verify SQL Server is running: Open "SQL Server Configuration Manager" and check the service status
- Verify instance name: Use SQL Server Management Studio (SSMS) to confirm your instance name
- Update connection string in `appsettings.json` with correct server name

### Issue: Migration errors

**Solution**:
```bash
# Remove existing migrations
dotnet ef migrations remove

# Create new migration
dotnet ef migrations add InitialCreate

# Apply migration
dotnet ef database update
```

### Issue: Port already in use

**Solution**: The application will automatically select an available port. Check the terminal output for the actual URL.

## 💡 Technical Highlights

- **Separation of Concerns**: Models, Views, and PageModels are properly separated
- **Async/Await**: All database operations are asynchronous
- **Data Validation**: Server-side and client-side validation
- **Error Handling**: Proper null checks and not found handling
- **Clean Code**: Readable code with meaningful variable names
- **LINQ Queries**: Efficient database filtering
- **Migrations**: Code-first database approach

## 📦 Deployment

This project can be deployed to:
- Azure App Service
- IIS
- Docker containers
- Any hosting platform supporting .NET 8.0

## 👤 Author

Created as a demonstration project for showcasing ASP.NET Core development skills.

## 📄 License

This project is created for educational and demonstration purposes.
