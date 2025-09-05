# URL Shortener (Microservices with .NET 8 + Docker)

This project is a microservice-based URL shortener and analytics application built with .NET 8 and Docker Compose.  
Users can create short links, get redirected through them, and track detailed click analytics.

## Features

### Link Service
- Create short URLs
- Redirect to the original URL
- Handle link expiration and active/inactive state

### Analytics Service
- Record click events (shortCode, timestamp, referrer, IP hash, user agent)
- Provide summaries of total clicks and daily breakdowns

### Gateway
- Central entry point with YARP Reverse Proxy
- Routes traffic to LinkService and AnalyticsService

### Docker Compose
- Spins up PostgreSQL, LinkService, AnalyticsService, and Gateway containers
- Automatic database migrations on startup

## Technologies
- .NET 8 (ASP.NET Core Minimal APIs)
- Entity Framework Core (Code-First Migrations)
- PostgreSQL
- YARP Reverse Proxy
- Docker and Docker Compose
- Swagger / OpenAPI

## Getting Started

### 1. Clone the repository
```bash
git clone https://github.com/<muraterginn>/urlshortener.git
cd urlshortener
```

### 2. Create a `.env` file in the project root
```env
POSTGRES_USER=postgres
POSTGRES_PASSWORD=postgres
POSTGRES_DB=urlshort

LINKSERVICE_DB=Host=postgres;Database=urlshort;Username=postgres;Password=postgres
ANALYTICSSERVICE_DB=Host=postgres;Database=urlshort;Username=postgres;Password=postgres
ANALYTICS_BASEURL=http://analytics-service:8082
```

### 3. Build and run with Docker Compose
```bash
docker compose build
docker compose up -d
```

### 4. Access services
- Gateway: [http://localhost:8080](http://localhost:8080)
- LinkService Swagger: [http://localhost:8081/swagger](http://localhost:8081/swagger)
- AnalyticsService Swagger: [http://localhost:8082/swagger](http://localhost:8082/swagger)
- PostgreSQL: `localhost:5432`
