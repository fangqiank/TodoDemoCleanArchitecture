# CleanArchtecture-Todo

## Project Overview

This is an ASP.NET Core Web API project built using **Clean Architecture** and **Domain-Driven Design (DDD)** principles. It targets **.NET 10.0**.

The project implements a Todo management system where the `Todo` entity acts as an Aggregate Root, managing its own invariants and sub-entities like `TodoItem`, `TodoComment`, and `TodoAttachment`.

### Architecture

The project structure (currently contained within a single project file for simplicity, but logically separated) follows strict layer dependencies:

*   **Domain:** Contains the core business logic, Entities (`Todo`), Value Objects, Enums, and Domain Events. It has no dependencies on other layers.
*   **Application:** Contains interfaces (`ITodoRepository`) and application logic. It depends only on the Domain.
*   **API:** Contains the REST API controllers (`TodosController`) and DTOs. It depends on the Application and Domain layers.
*   **Infrastructure (Implicit):** Currently implemented as in-memory services (`InMemoryTodoRepository`) directly registered in `Program.cs`.

### Key Technologies

*   **Framework:** .NET 10.0 (ASP.NET Core)
*   **Mediator:** MediatR (configured in `Program.cs`)
*   **Documentation:** OpenAPI / Scalar
*   **Persistence:** In-Memory (currently)

## Building and Running

### Prerequisites

*   .NET 10.0 SDK

### Commands

Run the following commands from the project root (`D:\dotnetcore\CleanArchtecture-Todo`):

*   **Build:**
    ```bash
    dotnet build
    ```

*   **Run:**
    ```bash
    dotnet run --project CleanArchtecture-Todo
    ```
    The API will likely be available at `https://localhost:7197` or `http://localhost:5272` (check console output).
    API Documentation (Scalar) is available at `/scalar/v1` in Development environment.

*   **Test:**
    ```bash
    dotnet test
    ```

## Development Conventions

### Domain Modeling
*   **Rich Domain Model:** Entities are not just data holders. Business logic (e.g., `Archive`, `Complete`) is encapsulated within the Entity classes (e.g., `Todo.cs`).
*   **Aggregate Roots:** `Todo` is the Aggregate Root. Access to sub-entities (`TodoItem`, etc.) should go through the Aggregate Root.
*   **Domain Events:** Side effects and cross-boundary communication are handled via Domain Events (e.g., `TodoCreatedDomainEvent`, `TodoCompletedDomainEvent`).
*   **Value Objects:** Use Value Objects for complex attributes (e.g., `TodoMetadata`).

### API Design
*   **Controllers:** Thin controllers that delegate to the Application layer (Repositories/Mediator).
*   **DTOs:** Use specific DTOs (Data Transfer Objects) for requests and responses to decouple the API contract from the Domain model.
*   **Routes:** RESTful conventions (e.g., `POST /api/todos/{id}/archive`).

### Folder Structure
*   `API/`: Controllers, DTOs.
*   `Application/`: Interfaces, Services/Implementations.
*   `Domain/`: Entities, Common, Enums, Events, ValueObjects.
