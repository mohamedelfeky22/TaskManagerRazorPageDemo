# TaskManagerRazorPageDemo

A professional task management application built with ASP.NET Core Razor Pages demonstrating modern web development practices.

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
