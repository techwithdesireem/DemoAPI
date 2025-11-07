# DemoAPI - CRUD Web API with Vertical Slice Architecture

A simple CRUD Web API built with ASP.NET Core, Dapper ORM, and vertical slice architecture, fully containerized with Docker.

## Learning Journey
This project demonstrates:
- **Part 1**: Building a clean Web API with vertical slice architecture and Dapper
- **Part 2**: Containerization with Docker and automatic database setup
- **Part 3**: Deploy to ECS

## Features

- **Vertical Slice Architecture**: Features organized by functionality rather than technical layers
- **Dapper ORM**: Lightweight micro-ORM for database operations
- **CRUD Operations**: Complete Create, Read, Update, Delete operations for Products
- **Containerized**: Full Docker setup with SQL Server and automatic database initialization
- **Swagger/OpenAPI**: Interactive API documentation
- **Clean Code**: Simple, maintainable structure

## Project Structure

```
DemoAPI/
├── .docker/
│   ├── Dockerfile                 # Multi-stage Docker build
│   └── docker-compose.yml         # Container orchestration
├── Features/
│   └── Products/
│       ├── ProductModels.cs      # Product entity and DTOs
│       ├── ProductRepository.cs   # Data access layer
│       └── ProductsController.cs  # API endpoints
├── Infrastructure/
│   ├── ProductContext.cs         # Database connection factory
│   └── DatabaseInitializer.cs    # Database & table creation
├── Program.cs                     # Application entry point
├── appsettings.json              # Configuration
└── .dockerignore                 # Docker build exclusions
```

## Getting Started

### Option 1: Docker (Recommended)

**Prerequisites:**
- Docker Desktop

**Quick Start:**
```bash
# Navigate to docker folder
cd .docker

# Start all services (API + SQL Server)
docker-compose up --build -d

# Access the API
# Swagger UI: http://localhost:5000/swagger
# API Base: http://localhost:5000/api/products
```

**Docker Services:**
- **API**: Runs on port 5000
- **SQL Server**: Runs on port 1433 (sa/MyStrong@Passw0rd)
- **Database**: "Demos" created automatically
- **Volume**: Data persists between restarts

### Option 2: Local Development

**Prerequisites:**
- .NET 9.0 SDK
- SQL Server LocalDB

**Steps:**
1. **Build the project:**
   ```bash
   dotnet build DemoAPI.sln
   ```

2. **Run the application:**
   ```bash
   dotnet run --project . --launch-profile https
   ```

3. **Access Swagger UI:**
   Open your browser and navigate to `https://localhost:7XXX/swagger`

**Note:** Update connection string in `appsettings.json` for LocalDB

## API Endpoints

### Products

- **GET** `/api/products` - Get all products
- **GET** `/api/products/{id}` - Get product by ID
- **POST** `/api/products` - Create new product
- **PUT** `/api/products/{id}` - Update existing product
- **DELETE** `/api/products/{id}` - Delete product

### Example Product JSON

```json
{
  "name": "Sample Product",
  "description": "A sample product description",
  "price": 29.99
}
```

## Architecture

### Vertical Slice Architecture
This project follows vertical slice architecture where:
- Each feature is self-contained in its own folder
- All related code (models, repository, controller) for a feature lives together
- Easy to add new features without affecting existing ones
- Clear separation of concerns within each feature

### Database Design
- **Connection**: Uses `ProductContext` connection string
- **Database**: "Demos" database created automatically
- **Initialization**: `DatabaseInitializer` creates database and tables on startup
- **ORM**: Dapper for lightweight data access

## Dependencies

- **Dapper**: Micro-ORM for database operations
- **Microsoft.Data.SqlClient**: SQL Server data provider
- **Swashbuckle.AspNetCore**: Swagger/OpenAPI documentation

## Containerization Learning Notes

### Docker Setup
- **Multi-stage Dockerfile**: Optimizes image size using build + runtime stages
- **Docker Compose**: Orchestrates API + SQL Server containers
- **Health Checks**: Ensures SQL Server is ready before API starts
- **Persistent Storage**: Database data survives container restarts

### Key Troubleshooting Lessons

**1. Build Context Issues**
- **Problem**: `failed to compute cache key: "/DemoAPI.csproj": not found`
- **Cause**: Dockerfile in `.docker/` folder using wrong relative paths
- **Solution**: Updated COPY commands to use `../` for parent directory access
- **Learning**: Always verify build context when organizing Docker files in subdirectories


**3. Database Initialization Timing**
- **Problem**: "Login failed for user SA" - database didn't exist
- **Cause**: API endpoints hit before database creation completed
- **Solution**: Moved `DatabaseInitializer` to run immediately after `app.Build()`
- **Learning**: Database initialization must complete before HTTP pipeline starts

### Docker Commands Reference

```bash
# Start services
docker-compose up --build -d

# View logs
docker-compose logs -f demoapi
docker-compose logs -f sqlserver

# Stop services
docker-compose down

# Stop and remove data
docker-compose down -v

# Check container health
docker-compose ps
```

## Deployment to AWS ECS

### Prerequisites
- AWS CLI installed and configured
- AWS account with appropriate permissions
- Docker Desktop running

### Step 1: Push Docker Image to Amazon ECR

**1. Create an ECR Repository**
- Navigate to AWS Console → Elastic Container Registry (ECR)
- Click "Create repository"
- Repository name: `<your-repo-name>`
- Note your AWS account ID and region

**2. Authenticate Docker to ECR**
```bash
# Login to ECR (replace <AWS_ACCOUNT_ID> and <REGION> with your values)
aws ecr get-login-password --region <REGION> | docker login --username AWS --password-stdin <AWS_ACCOUNT_ID>.dkr.ecr.<REGION>.amazonaws.com
```

**3. Build the Docker Image**
```bash
# Navigate to the .docker directory
cd .docker

# Build using docker-compose (creates image: docker-demoapi)
docker-compose build

# Or build directly from Dockerfile
docker build -t docker-demoapi -f Dockerfile ..
```

**4. Tag the Image for ECR**
```bash
# Tag the local image with your ECR repository URI
docker tag docker-demoapi <AWS_ACCOUNT_ID>.dkr.ecr.<REGION>.amazonaws.com/<REPOSITORY_NAME>
```

**5. Push to ECR**
```bash
# Push the image to ECR
docker push <AWS_ACCOUNT_ID>.dkr.ecr.<REGION>.amazonaws.com/<REPOSITORY_NAME>
```

**6. Verify Upload**
- Go to ECR in AWS Console
- Check your repository for the uploaded image
- Note the image URI for ECS deployment

### AWS Deployment Commands Reference

```bash
# View local Docker images
docker images | findstr demoapi

# Check ECR repositories
aws ecr describe-repositories --region <REGION>

# List images in ECR repository
aws ecr describe-images --repository-name <REPOSITORY_NAME> --region <REGION>

# Re-authenticate (tokens expire after 12 hours)
aws ecr get-login-password --region <REGION> | docker login --username AWS --password-stdin <AWS_ACCOUNT_ID>.dkr.ecr.<REGION>.amazonaws.com
```

### Key Learning Notes

**Image Naming Convention:**
- **Local image**: `docker-demoapi` (created by docker-compose)
- **ECR image**: `<AWS_ACCOUNT_ID>.dkr.ecr.<REGION>.amazonaws.com/<REPOSITORY_NAME>`
- Format: `<account-id>.dkr.ecr.<region>.amazonaws.com/<repository-name>`

**Important:**
- ECR login tokens expire after 12 hours
- Always ensure you're in the correct AWS region
- Tag and push must use the full ECR URI
- The local image name (`docker-demoapi`) is determined by the docker-compose folder and service name

## License

This project is a demonstration/template and is provided as-is.