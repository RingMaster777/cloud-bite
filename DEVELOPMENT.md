# CloudBite Development Guide

## Local Development Setup

### Prerequisites Installation

#### Windows

1. Install [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
2. Install [Node.js 20 LTS](https://nodejs.org/)
3. Install [PostgreSQL 16](https://www.postgresql.org/download/windows/)
4. Install [Docker Desktop](https://www.docker.com/products/docker-desktop)
5. Install [Visual Studio Code](https://code.visualstudio.com/)

#### Mac

```bash
# Using Homebrew
brew install dotnet@9
brew install node@20
brew install postgresql@16
brew install --cask docker
brew install --cask visual-studio-code
```

#### Linux (Ubuntu/Debian)

```bash
# .NET 9
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 9.0

# Node.js 20
curl -fsSL https://deb.nodesource.com/setup_20.x | sudo -E bash -
sudo apt-get install -y nodejs

# PostgreSQL 16
sudo sh -c 'echo "deb http://apt.postgresql.org/pub/repos/apt $(lsb_release -cs)-pgdg main" > /etc/apt/sources.list.d/pgdg.list'
wget --quiet -O - https://www.postgresql.org/media/keys/ACCC4CF8.asc | sudo apt-key add -
sudo apt-get update
sudo apt-get install postgresql-16

# Docker
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh
```

### Database Setup

1. **Create Database**

   ```sql
   CREATE DATABASE cloudbite;
   ```

2. **Create Shared Schema**

   ```sql
   CREATE SCHEMA shared;
   ```

3. **Update Connection String**
   Edit `backend/CloudBite/appsettings.Development.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=cloudbite;Username=postgres;Password=your_password"
     }
   }
   ```

### Running the Backend

```bash
cd backend/CloudBite

# Restore packages
dotnet restore

# Apply migrations
dotnet ef migrations add InitialCreate
dotnet ef database update

# Run the API
dotnet run

# Or with hot reload
dotnet watch run
```

The API will be available at:

- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger: http://localhost:5000/swagger

### Running the Frontend

```bash
cd frontend/cloudbite-web

# Install dependencies
npm install

# Start development server
ng serve

# Or with specific port
ng serve --port 4200 --open
```

The frontend will be available at http://localhost:4200

### VS Code Extensions (Recommended)

Install these extensions for the best development experience:

#### Backend (.NET)

- C# Dev Kit
- C# Extensions
- NuGet Package Manager
- REST Client

#### Frontend (Angular)

- Angular Language Service
- Angular Snippets
- Tailwind CSS IntelliSense
- ESLint
- Prettier

#### General

- Docker
- GitLens
- Thunder Client (API testing)

## Development Workflow

### Creating a New Feature

1. **Backend (API Endpoint)**

   ```bash
   cd backend/CloudBite
   ```

   a. Create Model (if needed)

   ```csharp
   // Models/YourModel.cs
   public class YourModel
   {
       public Guid Id { get; set; }
       public string Name { get; set; } = string.Empty;
   }
   ```

   b. Create DTO

   ```csharp
   // DTOs/YourDtos.cs
   public record CreateYourModelDto(string Name);
   public record YourModelResponse(Guid Id, string Name);
   ```

   c. Create Command/Query

   ```csharp
   // Commands/CreateYourModelCommand.cs
   public record CreateYourModelCommand(string Name) : IRequest<YourModelResponse>;

   public class CreateYourModelCommandHandler : IRequestHandler<CreateYourModelCommand, YourModelResponse>
   {
       // Implementation
   }
   ```

   d. Create Controller

   ```csharp
   // Controllers/YourController.cs
   [ApiController]
   [Route("api/[controller]")]
   public class YourController : ControllerBase
   {
       private readonly IMediator _mediator;

       [HttpPost]
       public async Task<ActionResult<YourModelResponse>> Create(CreateYourModelCommand command)
       {
           var result = await _mediator.Send(command);
           return Ok(result);
       }
   }
   ```

2. **Frontend (Angular Component)**

   ```bash
   cd frontend/cloudbite-web
   ```

   a. Generate component

   ```bash
   ng generate component features/your-feature/your-component --standalone
   ```

   b. Create service

   ```bash
   ng generate service features/your-feature/your-feature
   ```

   c. Implement service

   ```typescript
   @Injectable({ providedIn: "root" })
   export class YourFeatureService {
     private items = signal<YourModel[]>([]);

     constructor(private apiService: ApiService) {}

     loadItems() {
       this.apiService
         .get<YourModel[]>("/api/your-endpoint")
         .subscribe((data) => this.items.set(data));
     }
   }
   ```

   d. Implement component

   ```typescript
   @Component({
     selector: "app-your-component",
     standalone: true,
     imports: [CommonModule, FormsModule],
     template: `...`,
   })
   export class YourComponent implements OnInit {
     items = signal<YourModel[]>([]);

     constructor(private service: YourFeatureService) {}

     ngOnInit() {
       this.service.loadItems();
     }
   }
   ```

### Adding Database Migration

```bash
cd backend/CloudBite

# Add migration
dotnet ef migrations add YourMigrationName

# Apply migration
dotnet ef database update

# Rollback migration
dotnet ef database update PreviousMigrationName

# Remove last migration (if not applied)
dotnet ef migrations remove
```

### Testing Multi-Tenancy Locally

1. **Edit hosts file**

   Windows: `C:\Windows\System32\drivers\etc\hosts`
   Mac/Linux: `/etc/hosts`

   Add:

   ```
   127.0.0.1 tenant1.localhost
   127.0.0.1 tenant2.localhost
   ```

2. **Register tenants**

   ```bash
   # Tenant 1
   curl -X POST http://localhost:5000/api/tenants/register \
     -H "Content-Type: application/json" \
     -d '{"name":"Tenant 1","subdomain":"tenant1","ownerEmail":"owner1@test.com","ownerPassword":"Test@123"}'

   # Tenant 2
   curl -X POST http://localhost:5000/api/tenants/register \
     -H "Content-Type: application/json" \
     -d '{"name":"Tenant 2","subdomain":"tenant2","ownerEmail":"owner2@test.com","ownerPassword":"Test@123"}'
   ```

3. **Access tenants**
   - http://tenant1.localhost:4200
   - http://tenant2.localhost:4200

## Debugging

### Backend Debugging in VS Code

1. Create `.vscode/launch.json`:

   ```json
   {
     "version": "0.2.0",
     "configurations": [
       {
         "name": ".NET Core Launch (web)",
         "type": "coreclr",
         "request": "launch",
         "preLaunchTask": "build",
         "program": "${workspaceFolder}/backend/CloudBite/bin/Debug/net9.0/CloudBite.dll",
         "args": [],
         "cwd": "${workspaceFolder}/backend/CloudBite",
         "stopAtEntry": false,
         "serverReadyAction": {
           "action": "openExternally",
           "pattern": "\\bNow listening on:\\s+(https?://\\S+)"
         },
         "env": {
           "ASPNETCORE_ENVIRONMENT": "Development"
         }
       }
     ]
   }
   ```

2. Set breakpoints in your code
3. Press F5 to start debugging

### Frontend Debugging in Browser

1. Open Chrome DevTools (F12)
2. Go to Sources tab
3. Find your TypeScript files under `webpack://`
4. Set breakpoints
5. Interact with the app

### SignalR Debugging

Enable detailed logging in browser console:

```typescript
this.hubConnection = new signalR.HubConnectionBuilder()
  .withUrl(`${environment.apiUrl}/hubs/orders`)
  .configureLogging(signalR.LogLevel.Debug) // Add this
  .build();
```

## Common Issues

### Port Already in Use

**Backend (5000)**

```bash
# Windows
netstat -ano | findstr :5000
taskkill /PID <PID> /F

# Mac/Linux
lsof -ti:5000 | xargs kill -9
```

**Frontend (4200)**

```bash
# Windows
netstat -ano | findstr :4200
taskkill /PID <PID> /F

# Mac/Linux
lsof -ti:4200 | xargs kill -9
```

### Database Connection Issues

1. Check PostgreSQL is running:

   ```bash
   # Windows
   Get-Service postgresql*

   # Mac
   brew services list

   # Linux
   sudo systemctl status postgresql
   ```

2. Test connection:

   ```bash
   psql -h localhost -U postgres -d cloudbite
   ```

3. Check connection string in `appsettings.json`

### CORS Issues

If you see CORS errors, check:

1. API is running on correct port (5000)
2. Frontend environment.ts has correct API URL
3. CORS policy in Program.cs allows your frontend URL

### Angular Build Issues

```bash
# Clear Angular cache
rm -rf .angular

# Clear node_modules and reinstall
rm -rf node_modules package-lock.json
npm install

# Clear npm cache
npm cache clean --force
```

## Code Style Guidelines

### Backend (C#)

- Use PascalCase for classes, methods, properties
- Use camelCase for local variables and parameters
- Use async/await for all async operations
- Keep controllers thin, logic in handlers
- Use records for DTOs
- Follow SOLID principles

### Frontend (TypeScript/Angular)

- Use camelCase for variables, functions
- Use PascalCase for classes, interfaces, components
- Use kebab-case for file names
- Use signals for reactive state
- Keep components focused and small
- Use standalone components

### Database

- Use snake_case for table and column names
- Use singular names for tables
- Always use Guid/UUID for IDs
- Add indexes for foreign keys and frequently queried fields

## Performance Tips

### Backend

- Use AsNoTracking() for read-only queries
- Implement pagination for large result sets
- Use select projections instead of loading entire entities
- Cache frequently accessed data
- Use background jobs for heavy operations

### Frontend

- Use OnPush change detection strategy
- Lazy load feature modules
- Use trackBy in \*ngFor loops
- Optimize images and assets
- Use production build for deployment

## Security Checklist

- [ ] All passwords are hashed with BCrypt
- [ ] JWT tokens have reasonable expiration
- [ ] All API endpoints are protected with [Authorize]
- [ ] Input validation on all endpoints
- [ ] SQL injection protected by EF Core parameterization
- [ ] XSS protected by Angular's built-in sanitization
- [ ] HTTPS enabled in production
- [ ] Secrets stored in environment variables
- [ ] CORS properly configured
- [ ] Rate limiting implemented

## Useful Commands

### Docker

```bash
# View logs
docker-compose logs -f

# Rebuild specific service
docker-compose up -d --build api

# Enter container shell
docker exec -it cloudbite-api bash

# View database
docker exec -it cloudbite-postgres psql -U postgres -d cloudbite
```

### Git

```bash
# Create feature branch
git checkout -b feature/your-feature-name

# Commit changes
git add .
git commit -m "feat: add your feature"

# Push to remote
git push origin feature/your-feature-name
```

### Testing

```bash
# Backend tests
cd backend/CloudBite
dotnet test

# Frontend tests
cd frontend/cloudbite-web
ng test

# E2E tests
ng e2e
```

## Resources

- [.NET Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Angular Documentation](https://angular.io/docs)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [MediatR Documentation](https://github.com/jbogard/MediatR)
- [SignalR Documentation](https://docs.microsoft.com/en-us/aspnet/core/signalr/)
- [TailwindCSS Documentation](https://tailwindcss.com/docs)
