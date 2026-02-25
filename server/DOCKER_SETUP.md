# Docker Setup Guide

## Prerequisites
- Docker Desktop installed and running
- Docker Compose installed

## Quick Start

### 1. Configure Environment Variables

Copy the example environment file and update with your actual values:

```bash
cp .env.example .env
```

Edit `.env` and update the following values:
- `DB_SA_PASSWORD`: Strong password for SQL Server (min 8 chars, uppercase, lowercase, numbers, and symbols)
- `JWT_SECRET_KEY`: Long random string for JWT token signing (min 32 chars recommended)
- `EMAIL_SENDER`: Your Gmail address
- `EMAIL_PASSWORD`: Gmail app-specific password (not your regular password)

### 2. Build and Run

Build and start all services:

```bash
docker-compose up --build
```

Or run in detached mode (background):

```bash
docker-compose up -d --build
```

### 3. Apply Database Migrations

After the containers are running, apply migrations:

```bash
docker-compose exec api dotnet ef database update
```

Or manually:

```bash
# Connect to the API container
docker exec -it chinese-sale-api bash

# Inside the container, run migrations
dotnet ef database update
```

### 4. Access the Application

- **API**: http://localhost:5000
- **Swagger UI**: http://localhost:5000/swagger
- **SQL Server**: localhost:1433 (connect with SQL Server Management Studio or Azure Data Studio)
  - Username: `sa`
  - Password: The value of `DB_SA_PASSWORD` from your `.env` file

## Useful Commands

### View Logs
```bash
# All services
docker-compose logs -f

# Specific service
docker-compose logs -f api
docker-compose logs -f sqlserver
```

### Stop Services
```bash
docker-compose down
```

### Stop and Remove Volumes (⚠️ This deletes the database!)
```bash
docker-compose down -v
```

### Rebuild Specific Service
```bash
docker-compose up -d --build api
```

### Access SQL Server
```bash
docker exec -it chinese-sale-db /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P 'YourPassword'
```

## Production Deployment

For production, consider:

1. **Secrets Management**: Use Docker Secrets or external secret managers (Azure Key Vault, AWS Secrets Manager, etc.)
2. **Reverse Proxy**: Add Nginx or Traefik for HTTPS termination
3. **Database**: Use managed database service (Azure SQL, AWS RDS) instead of containerized SQL Server
4. **Monitoring**: Add health checks and logging aggregation
5. **Backup**: Configure automated database backups

## Troubleshooting

### SQL Server Won't Start
- Ensure password meets complexity requirements (8+ chars, mixed case, numbers, symbols)
- Check Docker has enough memory allocated (minimum 2GB for SQL Server)

### Cannot Connect to Database
- Wait for SQL Server to be fully initialized (check logs: `docker-compose logs sqlserver`)
- Verify the connection string matches the `DB_SA_PASSWORD` in `.env`

### Port Already in Use
Edit `docker-compose.yml` and change the external port:
```yaml
ports:
  - "5001:80"  # Change 5000 to 5001 or any available port
```

### Email Not Sending
- For Gmail, you must use an App Password (not your regular password)
- Enable 2-factor authentication on your Google account
- Generate an App Password: https://myaccount.google.com/apppasswords
