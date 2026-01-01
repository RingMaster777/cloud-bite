# CloudBite - Project Architecture

## Overview

CloudBite is a multi-tenant SaaS platform built with .NET 9 and Angular 19. The architecture follows clean code principles with a focus on maintainability, scalability, and security.

## Multi-Tenancy Architecture

### Schema-per-Tenant Model

Each tenant (restaurant) gets its own PostgreSQL schema, providing complete data isolation:

```
cloudbite (database)
├── shared (schema)
│   └── tenants (table)
├── tenant_joes_pizza (schema)
│   ├── menu_items
│   ├── orders
│   ├── tables
│   └── users
└── tenant_burger_king (schema)
    ├── menu_items
    ├── orders
    ├── tables
    └── users
```

### Tenant Identification Flow

1. HTTP request arrives with subdomain (e.g., `joes-pizza.cloudbite.com`)
2. **Finbuckle MultiTenant** middleware extracts subdomain via delegate strategy
3. `CloudBiteTenantStore` looks up tenant in `shared.tenants` table
4. Tenant info stored in `IMultiTenantContext` (accessible via DI)
5. `TenantDbContext` automatically uses correct schema from tenant info

```
┌─────────────┐
│   Request   │
│ Subdomain   │
└──────┬──────┘
       │
       ▼
┌──────────────────┐
│   Finbuckle      │
│   Middleware     │
│ (Auto-injected)  │
└───────┬──────────┘
        │
        ▼
┌─────────────────┐     ┌──────────────┐
│CloudBiteTenant  │────▶│ AppDbContext │
│     Store       │     │   (shared)   │
└───────┬─────────┘     └──────────────┘
        │
        ▼
┌─────────────────┐
│IMultiTenant     │
│Context Populated│
└───────┬─────────┘
        │
        ▼
┌───────────────┐     ┌──────────────┐
│  Controller   │────▶│TenantDbContext│
│    Action     │     │ (tenant_xxx) │
└───────────────┘     └──────────────┘
```

## Backend Architecture

### CQRS Pattern with MediatR

Commands and Queries are separated for better organization:

**Commands** (Write Operations)

- CreateOrderCommand
- UpdateOrderStatusCommand
- CreateMenuItemCommand

**Queries** (Read Operations)

- GetOrdersQuery
- GetDashboardStatsQuery
- GetMenuItemsQuery

### Request Flow

```
┌──────────┐     ┌────────────┐     ┌─────────┐     ┌─────────┐
│ Angular  │────▶│ Controller │────▶│ MediatR │────▶│ Handler │
│  Client  │     │            │     │         │     │         │
└──────────┘     └────────────┘     └─────────┘     └────┬────┘
                                                          │
                                                          ▼
                                                   ┌──────────────┐
                                                   │TenantDbContext│
                                                   │  (Schema:    │
                                                   │ tenant_xxx)  │
                                                   └──────────────┘
```

### Middleware Pipeline

```
Request
  │
  ▼
┌──────────────────────┐
│ Finbuckle.MultiTenant│  ← Identifies tenant (auto-injected)
│  Middleware          │     Sets IMultiTenantContext via DI
└────────┬─────────────┘
         │
         ▼
┌──────────────────────┐
│ErrorHandlingMiddleware│ ← Catches exceptions
└────────┬─────────────┘
         │
         ▼
┌──────────────────┐
│  Authentication  │  ← JWT validation
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│  Authorization   │  ← Role-based access
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│   Controller     │
└──────────────────┘
```

### Database Context Hierarchy

```
┌────────────────┐
│  DbContext     │  (Base EF Core)
└───────┬────────┘
        │
        ├──────────────────────┐
        │                      │
┌───────▼────────┐    ┌────────▼────────┐
│ AppDbContext   │    │TenantDbContext  │
│  (shared)      │    │ (tenant_xxx)    │
│                │    │                 │
│ - Tenants      │    │ - MenuItems     │
└────────────────┘    │ - Orders        │
                      │ - Tables        │
                      │ - Users         │
                      └─────────────────┘
```

## Frontend Architecture

### Angular 19 with Signals

State management using Angular Signals for reactive updates:

```typescript
// Service with signal
export class OrdersService {
  private ordersSignal = signal<Order[]>([]);
  orders = this.ordersSignal.asReadonly();

  // Computed values
  pendingOrders = computed(() =>
    this.ordersSignal().filter((o) => o.status === "Pending")
  );
}

// Component consuming signal
export class OrderListComponent {
  orders = this.ordersService.orders;

  // Template automatically updates when signal changes
}
```

### Component Architecture

```
┌────────────────────────────────────────┐
│          App Component                  │
│         (Router Outlet)                 │
└────────────┬───────────────────────────┘
             │
             ├── Auth Module (Lazy)
             │   ├── Login Component
             │   └── Register Component
             │
             ├── Dashboard (Lazy)
             │   └── Dashboard Component
             │
             ├── Menu (Lazy)
             │   └── Menu List Component
             │
             ├── Orders (Lazy)
             │   └── Order List Component
             │
             └── Tables (Lazy)
                 └── Table List Component
```

### HTTP Interceptors

```
HTTP Request
     │
     ▼
┌──────────────┐
│    Auth      │  ← Adds JWT token
│ Interceptor  │
└──────┬───────┘
       │
       ▼
┌──────────────┐
│    Error     │  ← Handles errors globally
│ Interceptor  │
└──────┬───────┘
       │
       ▼
   API Server
```

## Real-time Communication (SignalR)

### SignalR Flow

```
┌──────────────┐                    ┌──────────────┐
│   Angular    │◄───────────────────│  OrderHub    │
│   Client 1   │  (WebSocket)       │  (SignalR)   │
└──────────────┘                    └──────┬───────┘
                                           │
┌──────────────┐                           │
│   Angular    │◄──────────────────────────┤
│   Client 2   │  (WebSocket)              │
└──────────────┘                           │
                                           │
                                    ┌──────▼───────┐
                                    │   Order      │
                                    │  Command     │
                                    │  Handler     │
                                    └──────────────┘
```

### SignalR Groups

Each tenant has its own group for isolated notifications:

```csharp
// Join tenant group on connection
await Groups.AddToGroupAsync(Context.ConnectionId, $"tenant_{tenantId}");

// Send to specific tenant
await Clients.Group($"tenant_{tenantId}")
    .SendAsync("NewOrder", order);
```

## Security Architecture

### Authentication Flow

```
┌──────────┐         ┌──────────┐         ┌──────────┐
│  Login   │────────▶│   Auth   │────────▶│  JWT     │
│  Form    │         │ Service  │         │  Token   │
└──────────┘         └──────────┘         └────┬─────┘
                                                │
                                                ▼
                                         ┌─────────────┐
                                         │localStorage │
                                         └─────────────┘
```

### JWT Token Structure

```json
{
  "header": {
    "alg": "HS256",
    "typ": "JWT"
  },
  "payload": {
    "nameid": "user-guid",
    "email": "user@example.com",
    "name": "John Doe",
    "role": "Owner",
    "nbf": 1234567890,
    "exp": 1234654290,
    "iss": "CloudBite",
    "aud": "CloudBiteUsers"
  }
}
```

### Data Isolation

```
┌─────────────────────────────────────┐
│          Request Context            │
│  TenantId: xyz                      │
│  Schema: tenant_joes_pizza          │
└──────────────┬──────────────────────┘
               │
               ▼
     ┌─────────────────┐
     │ All DB queries  │
     │ automatically   │
     │ use this schema │
     └─────────────────┘
               │
               ▼
┌──────────────────────────────────────┐
│ SELECT * FROM                        │
│   tenant_joes_pizza.menu_items       │
│                                      │
│ ❌ Can NEVER access                  │
│    tenant_burger_king.menu_items    │
└──────────────────────────────────────┘
```

## Scalability Considerations

### Database Scaling

**Current: Single PostgreSQL Instance**

```
┌─────────────────┐
│   PostgreSQL    │
│                 │
│ - shared        │
│ - tenant_1      │
│ - tenant_2      │
│ - tenant_N      │
└─────────────────┘
```

**Future: Sharded Architecture**

```
┌─────────────────┐     ┌─────────────────┐
│   Shard 1       │     │   Shard 2       │
│ - tenants 1-100 │     │ - tenants 101+  │
└─────────────────┘     └─────────────────┘
         ▲                       ▲
         └───────────┬───────────┘
                     │
              ┌──────▼──────┐
              │  Routing    │
              │   Layer     │
              └─────────────┘
```

### Application Scaling

**Horizontal Scaling with Load Balancer**

```
                 ┌──────────────┐
                 │Load Balancer │
                 └──────┬───────┘
                        │
        ┌───────────────┼───────────────┐
        │               │               │
   ┌────▼───┐     ┌────▼───┐     ┌────▼───┐
   │ API 1  │     │ API 2  │     │ API 3  │
   └────┬───┘     └────┬───┘     └────┬───┘
        │               │               │
        └───────────────┼───────────────┘
                        │
                 ┌──────▼───────┐
                 │  PostgreSQL  │
                 └──────────────┘
```

### Caching Strategy

```
┌──────────┐
│ Request  │
└────┬─────┘
     │
     ▼
┌─────────────┐
│ Redis Cache │  ← Menu items, tenant config
└────┬────────┘
     │ miss
     ▼
┌─────────────┐
│  Database   │
└─────────────┘
```

## Deployment Architecture

### Docker Containers

```
┌──────────────────────────────────────┐
│         Docker Compose               │
│                                      │
│  ┌──────────┐  ┌──────────┐        │
│  │   Web    │  │   API    │        │
│  │ (nginx)  │  │ (.NET 9) │        │
│  │  :4200   │  │  :5000   │        │
│  └─────┬────┘  └─────┬────┘        │
│        │             │              │
│        │      ┌──────▼──────┐      │
│        │      │ PostgreSQL  │      │
│        │      │    :5432    │      │
│        │      └─────────────┘      │
│        │                            │
│        └────────────────────────────┤
│                                     │
│  Network: cloudbite-network         │
└─────────────────────────────────────┘
```

### Production Deployment

```
┌─────────────┐
│   CloudFlare │
│     (CDN)    │
└──────┬───────┘
       │
┌──────▼───────┐
│ Load Balancer│
└──────┬───────┘
       │
       ├───────────────────┐
       │                   │
┌──────▼───────┐   ┌───────▼──────┐
│   Web App    │   │   API Servers│
│   (Static)   │   │  (Multiple)  │
└──────────────┘   └───────┬──────┘
                           │
                   ┌───────▼──────┐
                   │  PostgreSQL  │
                   │  (Primary +  │
                   │   Replicas)  │
                   └──────────────┘
```

## Performance Optimizations

### Backend

1. **AsNoTracking** for read-only queries
2. **Projection** - Select only needed fields
3. **Pagination** - Limit result sets
4. **Eager Loading** - Include related entities when needed
5. **Caching** - Redis for frequently accessed data

### Frontend

1. **OnPush** change detection
2. **Lazy Loading** - Route-based code splitting
3. **TrackBy** functions in ngFor
4. **Image Optimization** - WebP format, lazy loading
5. **Bundle Size** - Tree shaking, minification

### Database

1. **Indexes** on foreign keys and query columns
2. **Connection Pooling**
3. **Query Optimization** - Analyze slow queries
4. **Partitioning** - For large tables (future)

## Monitoring & Logging

### Structured Logging (Serilog)

```csharp
Log.Information("Order created: {OrderId} for {TenantId}",
    order.Id, tenantId);
```

### Log Levels

- **Trace**: Very detailed, development only
- **Debug**: Detailed information for debugging
- **Information**: General informational messages
- **Warning**: Unexpected but handled situations
- **Error**: Errors and exceptions
- **Fatal**: Critical failures

### Metrics to Track

- Request/response times
- Database query performance
- SignalR connection count
- Error rates by tenant
- Memory and CPU usage

## Testing Strategy

### Backend Tests

```
Unit Tests
├── Command/Query Handlers
├── Services
└── Validators

Integration Tests
├── Controllers
├── Database operations
└── Multi-tenancy

End-to-End Tests
└── Full user workflows
```

### Frontend Tests

```
Unit Tests
├── Services
├── Components
└── Pipes

Integration Tests
├── Component interactions
└── API integration

E2E Tests
└── User workflows
```

## Future Enhancements

1. **Payment Integration** - Stripe/SSL Commerz
2. **Email Notifications** - Order confirmations
3. **SMS Integration** - Order alerts
4. **Mobile App** - React Native/Flutter
5. **Analytics Dashboard** - Advanced reporting
6. **API Rate Limiting** - Prevent abuse
7. **Backup & Recovery** - Automated backups
8. **Multi-language Support** - i18n
9. **Dark Mode** - UI theme switching
10. **Advanced Permissions** - Granular access control
