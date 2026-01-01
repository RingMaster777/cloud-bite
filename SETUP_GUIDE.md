# CloudBite Setup Guide (Without Docker)

## Prerequisites

1. **.NET 9 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/9.0)
2. **Node.js 20+** - [Download here](https://nodejs.org/)
3. **PostgreSQL** (Already installed locally)
4. **Git** (Optional)

---

## Step 1: Database Setup

### 1.1 Create Database

Open PostgreSQL (pgAdmin or command line):

```sql
-- Create database
CREATE DATABASE cloudbite;

-- Connect to it
\c cloudbite

-- Create shared schema for tenant metadata
CREATE SCHEMA shared;
```

### 1.2 Verify Connection

Test your connection:

```bash
psql -U postgres -d cloudbite
```

---

## Step 2: Backend Setup

### 2.1 Navigate to Backend

```bash
cd "d:\Rashik_Mahmud\VS\SASS PROJECT\backend\CloudBite"
```

### 2.2 Update Connection String

Edit `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=cloudbite;Username=postgres;Password=YOUR_POSTGRES_PASSWORD"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyMustBeAtLeast32CharactersLong!",
    "Issuer": "CloudBite",
    "Audience": "CloudBiteUsers",
    "ExpirationHours": 24
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

**Important:** Replace `YOUR_POSTGRES_PASSWORD` with your actual PostgreSQL password.

### 2.3 Install Dependencies

```bash
dotnet restore
```

### 2.4 Create Database Tables

```bash
# Add migration
dotnet ef migrations add InitialCreate

# Apply to database
dotnet ef database update
```

### 2.5 Run Backend

```bash
dotnet run
```

Or for development with hot reload:

```bash
dotnet watch run
```

✅ **Backend is now running at:**

- HTTP: http://localhost:5000
- Swagger: http://localhost:5000/swagger

---

## Step 3: Frontend Setup

### 3.1 Navigate to Frontend

Open a **NEW terminal** and run:

```bash
cd "d:\Rashik_Mahmud\VS\SASS PROJECT\frontend\cloudbite-web"
```

### 3.2 Install Dependencies

```bash
npm install
```

This will install:

- Angular 19
- TailwindCSS
- SignalR client
- RxJS
- All other dependencies

**Note:** This may take 2-3 minutes.

### 3.3 Run Frontend

```bash
ng serve
```

Or to open browser automatically:

```bash
ng serve --open
```

✅ **Frontend is now running at:** http://localhost:4200

---

## Step 4: Test the Application

### 4.1 Register a Restaurant (Tenant)

1. Go to http://localhost:4200
2. Click "Register"
3. Fill in:
   - Restaurant Name: "Joe's Pizza"
   - Subdomain: "joes-pizza"
   - Email: "owner@joespizza.com"
   - Password: "Test@123"
4. Click "Register"

### 4.2 Login

1. After registration, you'll be redirected to login
2. Use the credentials you just created
3. Click "Login"

### 4.3 Explore Features

- **Dashboard** - View statistics
- **Menu** - Add menu items
- **Orders** - Create and manage orders
- **Tables** - Add tables and track status

---

## Troubleshooting

### Problem: "Cannot connect to database"

**Solution:**

1. Check PostgreSQL is running:

   ```bash
   # Windows (in Services)
   Get-Service postgresql*

   # Or check in pgAdmin
   ```

2. Verify connection string in `appsettings.Development.json`
3. Test connection:
   ```bash
   psql -U postgres -d cloudbite
   ```

### Problem: "Port 5000 already in use"

**Solution:**

```bash
# Windows - Find and kill process
netstat -ano | findstr :5000
taskkill /PID <PID_NUMBER> /F

# Or change port in Properties/launchSettings.json
```

### Problem: "Port 4200 already in use"

**Solution:**

```bash
# Use different port
ng serve --port 4201

# Or kill existing process
netstat -ano | findstr :4200
taskkill /PID <PID_NUMBER> /F
```

### Problem: "npm install fails"

**Solution:**

```bash
# Clear cache and retry
npm cache clean --force
rm -rf node_modules package-lock.json
npm install
```

### Problem: "dotnet ef not found"

**Solution:**

```bash
# Install EF Core tools globally
dotnet tool install --global dotnet-ef
```

### Problem: Angular errors after install

**Solution:**
The TypeScript errors you see are normal until `npm install` completes. Just run:

```bash
cd frontend/cloudbite-web
npm install
```

All errors will disappear after node_modules are installed.

---

## Development Workflow

Keep **two terminals open**:

**Terminal 1 - Backend:**

```bash
cd backend/CloudBite
dotnet watch run
```

**Terminal 2 - Frontend:**

```bash
cd frontend/cloudbite-web
ng serve
```

Now you can:

- Edit code and see changes automatically
- Backend recompiles on save
- Frontend hot-reloads on save

---

## Database Structure

After setup, your PostgreSQL will have:

```
cloudbite (database)
├── shared (schema)
│   └── tenants (table)
│       ├── id
│       ├── name
│       ├── subdomain
│       ├── schema_name
│       └── subscription info
│
└── tenant_joes_pizza (schema - created when tenant registers)
    ├── menu_items
    ├── orders
    ├── order_items
    ├── tables
    └── users
```

Each new restaurant registration creates a new schema automatically!

---

## What's Next?

1. **Add Sample Data** - Create menu items, tables
2. **Test Orders** - Create and track orders
3. **Try Multi-Tenancy** - Register another restaurant
4. **Explore Real-time** - Open two browser windows, create order in one, see it update in the other
5. **Customize** - Modify the code to add your own features

---

## Quick Command Reference

```bash
# Backend
cd backend/CloudBite
dotnet run                    # Run API
dotnet watch run             # Run with hot reload
dotnet ef database update    # Apply migrations

# Frontend
cd frontend/cloudbite-web
npm install                  # Install dependencies
ng serve                     # Run dev server
ng serve --open             # Run and open browser
ng build                    # Build for production

# Database
psql -U postgres -d cloudbite    # Connect to database
\dt shared.*                     # List shared schema tables
\dt tenant_*.*                   # List tenant tables
```

---

## Need Help?

- Check logs in backend terminal
- Check browser console (F12) for frontend errors
- Review `DEVELOPMENT.md` for detailed guides
- Check `API_TESTING.md` for testing endpoints

---

**You're all set! Happy coding! 🚀**
