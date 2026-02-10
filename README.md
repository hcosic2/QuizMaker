# QuizMaker API

QuizMaker is a REST API for creating, managing and exporting quizzes.
The API is intended to be consumed by a frontend application.
Solving quizzes is out of scope.

The solution follows Clean Architecture principles and is split into
Domain, Application, Application.Contracts, Infrastructure and
Presentation.Api layers.

Domain contains business entities and domain logic only.
Application implements use cases using CQRS and MediatR.
Application.Contracts defines DTOs, repository interfaces and exporter
contracts.
Infrastructure contains technical implementations such as
Entity Framework Core, SQL Server persistence, repositories and quiz
exporters.
Presentation.Api is the ASP.NET Core Web API responsible for
configuration, dependency injection and Swagger.

The application uses SQL Server with Entity Framework Core (Code First).
Soft deletes are implemented using an IsDeleted flag and global query
filters.
Migrations are applied by setting QuizMaker.Presentation.Api as the
startup project and running Update-Database.

Swagger is enabled by default and available at /swagger when the API is
running.

Quizzes can be created, updated, deleted and queried through the API.
Questions can either be reused by referencing an existing question ID
or created inline by providing question text and answer.
This allows sharing questions between multiple quizzes.

Quiz export is implemented using a plugin-based architecture.
Exporters are loaded dynamically at runtime using MEF
(Managed Extensibility Framework).
The API scans the Exporters folder and loads all DLLs that implement the
quiz exporter contract.

Adding a new exporter does not require changes to the core API.
A new class library implementing the exporter interface is built and
its DLL is dropped into the Exporters folder.
The exporter automatically becomes available through the export
endpoints.

Error handling is centralized.
When a resource is not found, the API returns 404 Not Found.
Validation errors return 400 Bad Request.
Exceptions may be visible in debug mode but do not crash the
application.

The project is designed to be extendable, testable and production-ready,
with clear separation of concerns and support for adding new export
formats in the future.
