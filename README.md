# CloudBite - Multi-Tenant Restaurant SaaS Platform

A modern, enterprise-grade SaaS platform for restaurant management featuring complete multi-tenant architecture with schema-per-tenant data isolation, real-time order tracking, and comprehensive analytics.

![.NET 9](https://img.shields.io/badge/.NET-9.0-blue)
![Angular](https://img.shields.io/badge/Angular-19-red)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-blue)
![Finbuckle](https://img.shields.io/badge/Finbuckle-7.0.0-green)

---

## 📑 Table of Contents

- [Features](#-features)
- [Technology Stack](#-technology-stack)
- [Architecture](#-architecture)
- [Business Model](#-business-model)
- [Getting Started](#-getting-started)
- [Development Guide](#-development-guide)
- [Multi-Tenancy](#-multi-tenancy-implementation)
- [API Documentation](#-api-documentation)
- [Testing](#-testing)

---

## 🚀 Features

### Multi-Tenancy (Schema-per-Tenant)

- **Complete Data Isolation** - Each tenant gets a dedicated PostgreSQL schema
- **Finbuckle.MultiTenant** - Industry-standard multi-tenancy framework (v7.0.0)
- **Subdomain Resolution** - Automatic tenant identification (e.g., `joes-pizza.cloudbite.com`)
- **Tenant Self-Service** - Register and provision instantly
- **14-Day Free Trial** - Automatic trial management

### Core Restaurant Management

- 📋 **Menu Management** - Full CRUD operations with categories, pricing, and images
- 🍽️ **Table Management** - Track status, capacity, and real-time availability
- 📦 **Order Management** - Kitchen orders, order tracking, status updates
- 💰 **Billing System** - Invoices with tax, discounts, and multiple payment methods
- 📊 **Analytics Dashboard** - Revenue, order trends, popular items
- 👥 **User Management** - Role-based access (Owner, Manager, Waiter, Kitchen Staff)

### Real-time Features

- 🔔 **Live Order Notifications** - SignalR push notifications to kitchen
- 📱 **Order Status Updates** - Real-time updates to all connected clients
- 🔄 **Table Status Sync** - Instant availability updates
- 📈 **Live Dashboard** - Real-time sales and order metrics

### Security & Authentication

- 🔐 **JWT Authentication** - Stateless token-based auth
- 🛡️ **Role-Based Access Control** - Granular permissions per user role
- 🔒 **Tenant Isolation** - Guaranteed data privacy between tenants
- 📝 **Audit Logging** - Comprehensive Serilog integration

---

## 🛠️ Technology Stack

### Backend (.NET 9 Web API)

- .NET 9 Web API
- Entity Framework Core 9 with PostgreSQL
- **Finbuckle.MultiTenant (v7.0.0)** - Multi-tenancy framework
- MediatR (CQRS pattern)
- FluentValidation
- Serilog (structured logging)
- SignalR (real-time)
- BCrypt.Net (password hashing)
- JWT Bearer authentication

### Frontend (Angular 19)

- Angular 19 (Standalone Components)
- Signals (reactive state)
- TailwindCSS (styling)
- RxJS (reactive programming)
- SignalR Client
- Angular Router (lazy loading)

### Infrastructure

- PostgreSQL 16 (schema-per-tenant)
- Docker & Docker Compose
- GitHub Actions (CI/CD)

---

## 🏗️ Architecture

### Multi-Tenant Database Schema

```
┌─────────────────────────────────────────────────────────────┐
│                    PostgreSQL Database                       │
├─────────────────────────────────────────────────────────────┤
│  Schema: shared                                             │
│  ├── tenants (global tenant registry)                       │
│  ├── users (global authentication)                          │
│                                                              │
│  Schema: tenant_joespizza                                   │
│  ├── menuitems                                              │
│  ├── tables                                                 │
│  ├── orders                                                 │
│  └── orderitems                                             │
│                                                              │
│  Schema: tenant_margherita                                  │
│  ├── menuitems                                              │
│  ├── tables                                                 │
│  ├── orders                                                 │
│  └── orderitems                                             │
└─────────────────────────────────────────────────────────────┘
```

### Request Flow with Finbuckle

```
1. HTTP Request → https://joespizza.cloudbite.com/api/orders
         │
         ↓
2. Finbuckle MultiTenant Middleware
         ├─ Extract subdomain: "joespizza"
         ├─ Query CloudBiteTenantStore
         │    └─ SELECT * FROM shared.tenants WHERE subdomain = 'joespizza'
         ├─ Create MultiTenantContext
         │    └─ TenantInfo { Id, Identifier, SchemaName: "tenant_joespizza" }
         └─ Store in IMultiTenantContextAccessor
         │
         ↓
3. Controller Action
         ├─ DI injects IMultiTenantContextAccessor
         ├─ Get TenantInfo.SchemaName
         │
         ↓
4. TenantDbContext
         ├─ Constructor receives IMultiTenantContextAccessor
         ├─ OnConfiguring: SET search_path = 'tenant_joespizza'
         │
         ↓
5. Query Execution
         └─ All queries automatically scoped to tenant schema
              SELECT * FROM orders → Actually queries tenant_joespizza.orders
```

### CQRS Pattern

All business logic follows Command Query Responsibility Segregation:

- **Commands** (Write Operations) → `Commands/` folder

  - `CreateMenuItemCommand`, `UpdateOrderCommand`, etc.
  - Validated with FluentValidation
  - Return operation results

- **Queries** (Read Operations) → `Queries/` folder
  - `GetMenuItemsQuery`, `GetDashboardStatsQuery`, etc.
  - Optimized projections
  - Cached where appropriate

---

## 💼 Business Model

### Subscription Tiers

| Feature           | **Free Trial** | **Basic** | **Professional** | **Enterprise** |
| ----------------- | -------------- | --------- | ---------------- | -------------- |
| Duration          | 14 days        | $29/month | $79/month        | Custom Pricing |
| Tables            | 5              | 15        | Unlimited        | Unlimited      |
| Menu Items        | 20             | 100       | Unlimited        | Unlimited      |
| Users             | 2              | 5         | 25               | Unlimited      |
| Support           | Email          | Email     | Priority         | Dedicated      |
| Analytics         | Basic          | Standard  | Advanced         | Custom         |
| Real-time Updates | ✅             | ✅        | ✅               | ✅             |

### Registration → First Order Workflow

```
1. Registration
   ├─ User visits: https://cloudbite.com/register
   ├─ Fills form:
   │    ├─ RestaurantName: "Joe's Pizza"
   │    ├─ Subdomain: "joespizza" (becomes joespizza.cloudbite.com)
   │    ├─ Email: joe@example.com
   │    ├─ Password: (hashed with BCrypt)
   │    └─ SubscriptionPlan: FreeTrial
   │
   ↓
2. Tenant Provisioning (Automatic)
   ├─ Create entry in shared.tenants table
   │    ├─ Id: GUID
   │    ├─ Identifier: "joespizza"
   │    ├─ Name: "Joe's Pizza"
   │    ├─ SchemaName: "tenant_joespizza"
   │    ├─ SubscriptionPlan: FreeTrial
   │    ├─ SubscriptionExpiry: DateTime.Now.AddDays(14)
   │    └─ IsActive: true
   ├─ Execute: CREATE SCHEMA tenant_joespizza
   ├─ Run EF migrations in new schema
   │    └─ Creates: menuitems, tables, orders, orderitems
   ├─ Create owner user in shared.users
   │    └─ Links to TenantId
   │
   ↓
3. First Login
   ├─ User visits: https://joespizza.cloudbite.com/login
   ├─ Credentials validated
   ├─ JWT token issued with claims:
   │    ├─ sub: UserId
   │    ├─ tenant: joespizza
   │    └─ role: Owner
   │
   ↓
4. Setup Restaurant
   ├─ Add Tables
   │    POST /api/tables
   │    ├─ TableNumber: 1
   │    ├─ Capacity: 4
   │    └─ Status: Available
   │
   ├─ Add Menu Items
   │    POST /api/menuitems
   │    ├─ Name: "Margherita Pizza"
   │    ├─ Price: 12.99
   │    ├─ Category: "Pizza"
   │    └─ ImageUrl: (uploaded to CDN)
   │
   ↓
5. First Order
   ├─ Waiter selects Table 1
   ├─ Creates order:
   │    POST /api/orders
   │    ├─ TableId: 1
   │    ├─ OrderItems:
   │    │    └─ { MenuItemId: X, Quantity: 2 }
   │    └─ Status: Pending
   │
   ├─ SignalR broadcasts to kitchen
   │    └─ All kitchen staff receive real-time notification
   │
   ├─ Kitchen updates status:
   │    PATCH /api/orders/{id}/status
   │    └─ Status: Preparing → Ready → Served
   │
   ├─ Waiter closes order
   │    POST /api/orders/{id}/complete
   │    └─ Generates invoice
   │
   ↓
6. Analytics
   └─ Owner views dashboard
        ├─ Today's Revenue: $45.97
        ├─ Orders Completed: 3
        ├─ Popular Items: Margherita Pizza
        └─ Revenue Trend Chart
```

---

## 🚀 Getting Started

### Prerequisites

- **Docker & Docker Compose** (recommended)
- **OR Manual Setup:**
  - .NET 9 SDK
  - Node.js 20+ & npm
  - PostgreSQL 16

### Quick Start (Docker)

1. **Clone Repository**

   ```bash
   git clone https://github.com/yourusername/cloudbite.git
   cd cloudbite
   ```

2. **Start All Services**

   ```bash
   docker-compose up -d
   ```

   This starts:

   - PostgreSQL on port 5432
   - Backend API on http://localhost:5000
   - Frontend on http://localhost:4200

3. **Run Migrations**

   ```bash
   cd backend/CloudBite
   dotnet ef database update --context AppDbContext
   ```

4. **Access Application**
   - Frontend: http://localhost:4200
   - API: http://localhost:5000
   - API Docs: http://localhost:5000/swagger

### Manual Setup

#### 1. PostgreSQL Setup

**Windows:**

```powershell
# Download from https://www.postgresql.org/download/windows/
# Run installer and set password

# Connect
psql -U postgres
```

**Mac:**

```bash
brew install postgresql@16
brew services start postgresql@16
psql postgres
```

**Linux (Ubuntu/Debian):**

```bash
sudo apt-get update
sudo apt-get install postgresql-16
sudo systemctl start postgresql
sudo -u postgres psql
```

**Create Database:**

```sql
CREATE DATABASE cloudbite_dev;
\q
```

#### 2. Backend Setup

```bash
cd backend/CloudBite

# Restore packages
dotnet restore

# Update appsettings.Development.json with your connection string

# Run migrations
dotnet ef database update --context AppDbContext

# Run backend
dotnet run
```

**Configuration (appsettings.Development.json)**:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=cloudbite_dev;Username=postgres;Password=yourpassword"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secret-key-min-32-chars-for-production",
    "Issuer": "CloudBiteAPI",
    "Audience": "CloudBiteUsers",
    "TokenExpirationInMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

#### 3. Frontend Setup

```bash
cd frontend/cloudbite-web

# Install dependencies
npm install

# Update environment.ts with backend URL

# Start development server
npm start
```

Application will be available at http://localhost:4200

---

## 💻 Development Guide

### Project Structure

```
backend/CloudBite/
├── Commands/          # CQRS write operations
├── Queries/           # CQRS read operations
├── Controllers/       # API endpoints
├── Data/              # DbContexts (AppDbContext, TenantDbContext)
├── DTOs/              # Data transfer objects
├── Exceptions/        # Custom exceptions
├── Hubs/              # SignalR hubs (OrderHub)
├── Middleware/        # Custom middleware (ErrorHandlingMiddleware)
├── Migrations/        # EF migrations
│   └── TenantDb/      # Tenant schema migrations
├── Models/            # Domain entities
├── Properties/        # Launch settings
└── Services/          # Business services (TenantService, AuthService)

frontend/cloudbite-web/src/
├── app/
│   ├── components/    # Reusable components
│   ├── pages/         # Route pages
│   ├── services/      # API clients
│   ├── guards/        # Route guards (auth, tenant)
│   ├── interceptors/  # HTTP interceptors (auth, tenant)
│   └── models/        # TypeScript interfaces
└── environments/      # Environment configs
```

### Code Standards

**C# Backend:**

- PascalCase for classes, methods, properties
- camelCase for local variables
- Use `async/await` for all I/O operations
- Repository pattern abstracted via EF Core
- CQRS for all business logic
- FluentValidation for input validation
- Serilog for structured logging
- Dependency injection for all services

**TypeScript Frontend:**

- camelCase for variables and functions
- PascalCase for classes and interfaces
- Use standalone components (Angular 19+)
- Signals for reactive state
- RxJS for async operations
- TailwindCSS utility classes
- Strict TypeScript settings

### Running Tests

```bash
# Backend
cd backend/CloudBite.Tests
dotnet test

# Frontend
cd frontend/cloudbite-web
npm test
```

### Building for Production

```bash
# Backend
cd backend/CloudBite
dotnet publish -c Release -o ./publish

# Frontend
cd frontend/cloudbite-web
npm run build --prod
```

---

## 🔐 Multi-Tenancy Implementation

### Finbuckle.MultiTenant Integration

CloudBite uses **Finbuckle.MultiTenant v7.0.0** for enterprise-grade multi-tenancy:

#### 1. Custom Tenant Info Model

```csharp
// Models/CloudBiteTenantInfo.cs
public class CloudBiteTenantInfo : ITenantInfo
{
    public string Id { get; set; }           // GUID
    public string Identifier { get; set; }   // Subdomain (e.g., "joespizza")
    public string Name { get; set; }         // Restaurant name
    public string? ConnectionString { get; set; }  // Optional per-tenant DB
    public string SchemaName { get; set; }   // PostgreSQL schema
    public string SubscriptionPlan { get; set; }
    public DateTime? SubscriptionExpiry { get; set; }
    public bool IsActive { get; set; }
}
```

#### 2. Custom Tenant Store

```csharp
// Services/CloudBiteTenantStore.cs
public class CloudBiteTenantStore : IMultiTenantStore<CloudBiteTenantInfo>
{
    private readonly AppDbContext _context;

    public async Task<CloudBiteTenantInfo?> TryGetAsync(string identifier)
    {
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.Subdomain == identifier && t.IsActive);

        if (tenant == null) return null;

        return new CloudBiteTenantInfo
        {
            Id = tenant.Id.ToString(),
            Identifier = tenant.Subdomain,
            Name = tenant.Name,
            SchemaName = tenant.SchemaName,
            SubscriptionPlan = tenant.SubscriptionPlan,
            SubscriptionExpiry = tenant.SubscriptionExpiry,
            IsActive = tenant.IsActive
        };
    }
}
```

#### 3. Tenant Resolution Strategy

```csharp
// Program.cs
builder.Services.AddMultiTenant<CloudBiteTenantInfo>()
    .WithDelegateStrategy(async context =>
    {
        string? identifier = null;

        // Extract from subdomain (joespizza.cloudbite.com)
        var host = context.Request.Host.Host;
        var parts = host.Split('.');
        if (parts.Length >= 3)
        {
            identifier = parts[0];
        }

        // Fallback: query string (?tenant=joespizza)
        if (string.IsNullOrEmpty(identifier))
        {
            identifier = context.Request.Query["tenant"].FirstOrDefault();
        }

        return identifier;
    })
    .WithStore<CloudBiteTenantStore>();
```

#### 4. Tenant DbContext

```csharp
// Data/TenantDbContext.cs
public class TenantDbContext : DbContext
{
    private readonly CloudBiteTenantInfo? _tenantInfo;

    public TenantDbContext(
        DbContextOptions<TenantDbContext> options,
        IMultiTenantContextAccessor<CloudBiteTenantInfo>? multiTenantContextAccessor)
        : base(options)
    {
        _tenantInfo = multiTenantContextAccessor?.MultiTenantContext?.TenantInfo;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (_tenantInfo?.SchemaName != null)
        {
            // Set PostgreSQL schema for this tenant
            optionsBuilder.UseNpgsql(
                connectionString,
                o => o.MigrationsHistoryTable("__EFMigrationsHistory", _tenantInfo.SchemaName)
            );
        }
    }

    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<Table> Tables { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
}
```

#### 5. Using Tenant Context in Services

```csharp
// Services/TenantService.cs
public class TenantService
{
    private readonly IMultiTenantContextAccessor<CloudBiteTenantInfo> _multiTenantContextAccessor;

    public string? GetCurrentTenantId()
    {
        return _multiTenantContextAccessor.MultiTenantContext?.TenantInfo?.Id;
    }

    public string? GetCurrentSchema()
    {
        return _multiTenantContextAccessor.MultiTenantContext?.TenantInfo?.SchemaName;
    }

    public bool IsSubscriptionActive()
    {
        var tenantInfo = _multiTenantContextAccessor.MultiTenantContext?.TenantInfo;
        return tenantInfo?.SubscriptionExpiry > DateTime.UtcNow;
    }
}
```

### Tenant Provisioning Flow

1. **Registration** - User submits tenant registration form
2. **Validation** - Check subdomain availability
3. **Database Entry** - Insert into `shared.tenants`
4. **Schema Creation** - Execute `CREATE SCHEMA tenant_{subdomain}`
5. **Migrations** - Run EF migrations in new schema
6. **Owner User** - Create first user with Owner role
7. **Activation** - Set `IsActive = true`

---

## 📚 API Documentation

### Authentication

#### Register Tenant

```http
POST /api/auth/register
Content-Type: application/json

{
  "restaurantName": "Joe's Pizza",
  "subdomain": "joespizza",
  "email": "joe@example.com",
  "password": "SecurePass123!",
  "subscriptionPlan": "FreeTrial"
}

Response: 201 Created
{
  "tenantId": "guid",
  "userId": "guid",
  "token": "jwt-token",
  "expiresAt": "2025-01-15T10:00:00Z"
}
```

#### Login

```http
POST /api/auth/login
Content-Type: application/json
Host: joespizza.cloudbite.com

{
  "email": "joe@example.com",
  "password": "SecurePass123!"
}

Response: 200 OK
{
  "userId": "guid",
  "token": "jwt-token",
  "expiresAt": "2025-01-02T10:00:00Z",
  "role": "Owner"
}
```

### Menu Items

#### Get All Menu Items

```http
GET /api/menuitems
Authorization: Bearer {token}
Host: joespizza.cloudbite.com

Response: 200 OK
[
  {
    "id": "guid",
    "name": "Margherita Pizza",
    "description": "Classic tomato and mozzarella",
    "price": 12.99,
    "category": "Pizza",
    "imageUrl": "https://cdn.example.com/pizza.jpg",
    "isAvailable": true
  }
]
```

#### Create Menu Item

```http
POST /api/menuitems
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Pepperoni Pizza",
  "description": "Spicy pepperoni with cheese",
  "price": 14.99,
  "category": "Pizza",
  "imageUrl": "https://cdn.example.com/pepperoni.jpg"
}

Response: 201 Created
```

### Tables

#### Get All Tables

```http
GET /api/tables
Authorization: Bearer {token}

Response: 200 OK
[
  {
    "id": "guid",
    "tableNumber": 1,
    "capacity": 4,
    "status": "Available"
  }
]
```

#### Update Table Status

```http
PATCH /api/tables/{id}/status
Authorization: Bearer {token}
Content-Type: application/json

{
  "status": "Occupied"
}

Response: 200 OK
```

### Orders

#### Create Order

```http
POST /api/orders
Authorization: Bearer {token}
Content-Type: application/json

{
  "tableId": "guid",
  "orderItems": [
    {
      "menuItemId": "guid",
      "quantity": 2,
      "notes": "Extra cheese"
    }
  ]
}

Response: 201 Created
{
  "id": "guid",
  "orderNumber": "ORD-001",
  "tableId": "guid",
  "status": "Pending",
  "totalAmount": 25.98,
  "createdAt": "2025-01-01T12:00:00Z"
}
```

#### Update Order Status

```http
PATCH /api/orders/{id}/status
Authorization: Bearer {token}
Content-Type: application/json

{
  "status": "Preparing"
}

Response: 200 OK
```

### Dashboard

#### Get Dashboard Stats

```http
GET /api/dashboard/stats?date=2025-01-01
Authorization: Bearer {token}

Response: 200 OK
{
  "totalRevenue": 1234.56,
  "ordersCompleted": 45,
  "averageOrderValue": 27.43,
  "popularItems": [
    {
      "name": "Margherita Pizza",
      "orderCount": 15
    }
  ],
  "revenueByHour": [
    { "hour": 12, "revenue": 150.00 },
    { "hour": 13, "revenue": 200.00 }
  ]
}
```

### Tenants (Admin Only)

#### Get All Tenants

```http
GET /api/tenants
Authorization: Bearer {admin-token}

Response: 200 OK
[
  {
    "id": "guid",
    "subdomain": "joespizza",
    "name": "Joe's Pizza",
    "subscriptionPlan": "Professional",
    "subscriptionExpiry": "2025-12-31T23:59:59Z",
    "isActive": true
  }
]
```

---

## 🧪 Testing

### Testing with Postman

1. **Import Collection**: Use `API_TESTING.md` examples
2. **Set Environment Variables**:

   - `baseUrl`: http://localhost:5000
   - `tenant`: joespizza
   - `token`: (set after login)

3. **Test Flow**:
   ```
   1. Register Tenant → Save tenantId
   2. Login → Save token
   3. Create Table → Save tableId
   4. Create Menu Item → Save menuItemId
   5. Create Order with orderItems
   6. Update Order Status
   7. Get Dashboard Stats
   ```

### Manual Testing

#### 1. Register New Tenant

```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "restaurantName": "Test Restaurant",
    "subdomain": "testrest",
    "email": "test@example.com",
    "password": "Test123!",
    "subscriptionPlan": "FreeTrial"
  }'
```

#### 2. Login

```bash
curl -X POST http://testrest.localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Test123!"
  }'
```

#### 3. Test Tenant Isolation

Create data in tenant1:

```bash
curl -X POST http://tenant1.localhost:5000/api/menuitems \
  -H "Authorization: Bearer {tenant1-token}" \
  -H "Content-Type: application/json" \
  -d '{"name": "Tenant1 Item", "price": 10.00}'
```

Verify NOT visible in tenant2:

```bash
curl http://tenant2.localhost:5000/api/menuitems \
  -H "Authorization: Bearer {tenant2-token}"
```

Should return empty array or different items.

---

## 🚢 Deployment

### Docker Production Deployment

1. **Build Images**

   ```bash
   docker-compose -f docker-compose.prod.yml build
   ```

2. **Set Environment Variables**

   ```bash
   export DB_PASSWORD=secure_password
   export JWT_SECRET=your_production_secret_min_32_chars
   ```

3. **Deploy**
   ```bash
   docker-compose -f docker-compose.prod.yml up -d
   ```

### Cloud Deployment (AWS/Azure)

1. **Database**: Use managed PostgreSQL (RDS/Azure Database)
2. **Backend**: Deploy to ECS/AKS or App Service
3. **Frontend**: Host on S3+CloudFront or Azure Static Web Apps
4. **DNS**: Configure wildcard DNS (\*.yourdomain.com)
5. **SSL**: Use AWS Certificate Manager or Let's Encrypt

### Environment Variables (Production)

```env
# Database
ConnectionStrings__DefaultConnection=Host=prod-db;Database=cloudbite;...

# JWT
JwtSettings__SecretKey={secure-key-min-32-chars}
JwtSettings__Issuer=CloudBiteAPI
JwtSettings__Audience=CloudBiteUsers
JwtSettings__TokenExpirationInMinutes=60

# CORS
CORS__AllowedOrigins=https://yourdomain.com,https://*.yourdomain.com

# Logging
Serilog__MinimumLevel__Default=Warning
Serilog__MinimumLevel__Override__CloudBite=Information
```

---

## 📝 Logging

CloudBite uses **Serilog** for structured logging with multiple sinks:

- **Console**: Development debugging
- **File**: Persistent logs in `logs/` directory
- **PostgreSQL**: Queryable audit logs (optional)

### Log Levels

- **Information**: Normal operations (tenant creation, user login)
- **Warning**: Recoverable issues (validation failures, expired subscriptions)
- **Error**: Application errors (DB connection failures, unhandled exceptions)
- **Critical**: System failures requiring immediate attention

### Example Logs

```csharp
_logger.LogInformation(
    "Tenant {TenantId} created successfully with subdomain {Subdomain}",
    tenantId,
    subdomain
);

_logger.LogWarning(
    "Subscription expired for tenant {TenantId}. Expiry: {ExpiryDate}",
    tenantId,
    expiryDate
);

_logger.LogError(
    exception,
    "Failed to create order for tenant {TenantId}",
    tenantId
);
```

---

## 🤝 Contributing

1. Fork the repository
2. Create feature branch (`git checkout -b feature/amazing-feature`)
3. Commit changes (`git commit -m 'Add amazing feature'`)
4. Push to branch (`git push origin feature/amazing-feature`)
5. Open Pull Request

---

## 📄 License

This project is licensed under the MIT License - see [LICENSE](LICENSE) file.

---

## 📧 Contact & Support

- **Email**: support@cloudbite.com
- **Documentation**: https://docs.cloudbite.com
- **Issues**: GitHub Issues

---

## 🎯 Roadmap

- [ ] Mobile app (React Native)
- [ ] QR code table ordering
- [ ] Inventory management
- [ ] Employee scheduling
- [ ] Customer loyalty program
- [ ] Multi-location support
- [ ] Advanced analytics with ML insights

---

**Built with ❤️ by the CloudBite Team**
