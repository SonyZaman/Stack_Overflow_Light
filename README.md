# StackOverflow Lite

A simple Question & Answer platform RESTful API built with ASP.NET Core, Clean Architecture, CQRS (MediatR), Entity Framework Core (PostgreSQL), and Redis.

## Features
- JWT-based authentication
- Question & Answer CRUD with Tagging
- Reputation System (upvotes/downvotes, accepting answers)
- Redis View Tracking

## How to run locally

### Prerequisites
- Docker & Docker Compose

### Running the App
1. Open a terminal in the root of the project (where `docker-compose.yml` is located).
2. Run the following command:
   ```bash
   docker compose up --build
   ```
3. The API will start on port `8080`.
4. Open your browser and navigate to the Swagger UI to explore and test the endpoints:
   `http://localhost:8080/swagger`

### Notes on Database Migrations
Migrations are applied automatically upon application startup. The `DefaultConnection` string points to the `db` container.
