# Real Estate API

REST API for a single real-estate agency, built with ASP.NET Core 10, Clean Architecture, MediatR, FluentValidation, LanguageExt and PostgreSQL.

The API manages apartment listings, their amenities, structured listing attributes (address, area, rooms, price, floor and building details) and uploaded images. Apartment images are stored on the local file system. A notification is sent by email after an apartment is created.

## Domain model

| Role | Domain entity | Table | Notes |
| --- | --- | --- | --- |
| Main entity | `Apartment` | `apartments` | Unique title, description, timestamps, owned attributes |
| Amenity | `Amenity` | `amenities` | Unique name, creation timestamp |
| Link entity | `ApartmentAmenity` | `apartment_amenity` | Composite primary key (`apartment_id`, `amenity_id`), no surrogate key |
| Attributes value object | `ApartmentAttributes` | `apartments.attributes` (`jsonb`) | Nullable Address, Area, Rooms, Price, Floor, TotalFloors, YearBuilt |
| Attachment | `ApartmentImage` | `apartment_images` | Belongs to one apartment; stores the original name, the storage path is derived from ids |

An apartment has many amenities through `ApartmentAmenity` and many images. Deleting an apartment cascades to its links and image rows and also removes the stored image files. Amenities referenced by a link cannot be deleted: the handler returns 409 and the database foreign key is `Restrict`. Sending an update re-synchronizes the amenity links, and `ApartmentAttributes` are replaced as a whole.

## Technology stack

- .NET 10 / ASP.NET Core controllers
- MediatR commands, queries and validation pipeline
- FluentValidation
- LanguageExt `Option<T>` and `Either<L, R>`
- EF Core with Npgsql, code-first migrations, snake_case naming
- PostgreSQL with JSONB attributes
- Swagger UI in Development
- Local file system storage behind `IFileStorage`
- SMTP delivery through `System.Net.Mail`
- xUnit, WebApplicationFactory, Testcontainers for PostgreSQL, FluentAssertions

## Project layout

```
src/
  Domain/            entities, strongly-typed ids, ApartmentAttributes value object
  Application/       commands, handlers, validators, interfaces, errors
  Infrastructure/    EF Core, repositories, local file storage, SMTP notifications
  Api/               controllers, DTOs, filters, error mapping, composition root
tests/
  Api.Tests.Integration/   HTTP integration tests
  Tests.Common/            WebApplicationFactory, base test, test doubles
  Tests.Data/              test data factories
```

Each layer exposes its own DI extension. `Program.cs` calls `AddApplicationServices()` and `AddInfrastructureServices(configuration)`, configures controllers and CORS through `SetupServices()`, and runs `InitialiseDatabaseAsync()` before mapping routes.

## Run locally

Requirements: .NET 10 SDK and a reachable PostgreSQL instance.

The default connection string is in `src/Api/appsettings.Development.json`:

```
Server=localhost;Port=5432;Database=real-estate-db;User Id=postgres;Password=postgres
```

Create that database in your local PostgreSQL, or start one container:

```bash
docker run -d --name real-estate-postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=real-estate-db \
  -p 5432:5432 \
  postgres:latest
```

Override the connection string and mail credentials with user-secrets (never commit them):

```bash
dotnet user-secrets init --project src/Api

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=5432;Database=real-estate-db;User Id=postgres;Password=postgres" --project src/Api

dotnet user-secrets set "Email:Enabled" "true" --project src/Api
dotnet user-secrets set "Email:Host" "smtp.example.com" --project src/Api
dotnet user-secrets set "Email:Port" "587" --project src/Api
dotnet user-secrets set "Email:UseSsl" "true" --project src/Api
dotnet user-secrets set "Email:UserName" "<smtp-user>" --project src/Api
dotnet user-secrets set "Email:Password" "<smtp-password>" --project src/Api
dotnet user-secrets set "Email:FromAddress" "no-reply@example.com" --project src/Api
dotnet user-secrets set "Email:ToAddress" "manager@example.com" --project src/Api
```

Then run:

```bash
dotnet run --project src/Api
```

- API: http://localhost:5090
- Swagger UI: http://localhost:5090/swagger

The API applies EF Core migrations automatically on startup. Uploaded files are written under the `FileStorage:RootPath` directory (default `uploads`), resolved relative to the application base directory.

## Configuration

Settings are bound to strongly-typed classes:

| Section | Class | Purpose |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | — | Npgsql connection string |
| `Email` | `EmailSettings` | SMTP notification delivery |
| `FileStorage` | `FileStorageSettings` | Root directory for uploaded images |

Default values live in `src/Api/appsettings.json`; `appsettings.Development.json` adds the local connection string. Real credentials belong in user-secrets. `uploads/` and `.env` are ignored by Git.

CORS is configured in `SetupModule` as an allow-any-origin policy with any header, any method and credentials, which suits local development only.

## Email

Notifications are disabled by default (`Email:Enabled` is `false`), in which case the handler logs a message and skips sending. When enabled, the service connects to `Email:Host` / `Email:Port`, sets `EnableSsl` from `Email:UseSsl`, and authenticates only when `Email:UserName` is set.

## API

All routes are relative to the API base URL. GUID route values equal to `Guid.Empty` return 400 with a `ValidationProblemDetails` body.

| Method | Route | Description |
| --- | --- | --- |
| POST | `/amenities` | Create an amenity |
| GET | `/amenities` | List amenities |
| GET | `/amenities/{id}` | Amenity details |
| PUT | `/amenities/{id}` | Rename an amenity |
| DELETE | `/amenities/{id}` | Delete an amenity that is not assigned to any apartment |
| GET | `/apartments` | List apartments, including assigned amenities |
| GET | `/apartments/{id}` | Apartment details, including attributes and amenities |
| POST | `/apartments` | Create an apartment with amenity ids and optional attributes |
| PUT | `/apartments/{id}` | Update an apartment and re-sync amenity links |
| DELETE | `/apartments/{id}` | Delete an apartment; links and image rows cascade, stored files are removed |
| GET | `/apartments/{id}/images` | List an apartment's images |
| POST | `/apartments/{id}/images` | Upload an image as `multipart/form-data` |
| GET | `/images/{id}` | Download an image |
| DELETE | `/images/{id}` | Delete an image row and its stored file |

Apartment DTOs do not include images; image metadata is returned by the upload and list endpoints. Downloading returns the stored file with a content type derived from its extension.

## Status codes

| Situation | Status |
| --- | --- |
| Successful read/update | 200 OK |
| Successful create | 201 Created |
| Successful delete | 204 No Content |
| Validation failure | 400 Bad Request (`ValidationProblemDetails`) |
| Missing apartment, amenity or image | 404 Not Found |
| Duplicate apartment title or amenity name | 409 Conflict |
| Amenity still assigned to an apartment | 409 Conflict |
| Unexpected infrastructure failure | 500 Internal Server Error |

Validation failures are turned into `ValidationProblemDetails` by `ValidationExceptionFilter`. Business errors are returned as a plain string body containing the error message, with the status mapped in `Api/Modules/Errors`.

Uniqueness is checked in the command handlers and enforced by unique indexes on `apartments.title` and `amenities.name`. The apartment update command runs inside a database transaction.

## Apartments

- `title` is required, trimmed, unique and 3-255 characters long.
- `description` is required and 3-500 characters long.
- `amenityIds` must be non-empty; every id must exist, otherwise the request fails with 404 and lists the missing ids. Duplicates are ignored.
- `attributes` is optional: `{ "address": "Khreshchatyk 22", "area": 68.5, "rooms": 2, "price": 145000, "floor": 5, "totalFloors": 9, "yearBuilt": 2015 }`, all nullable, stored as JSONB.
- When provided, `area` must be positive, `rooms` and `floor` positive, `price` non-negative, `yearBuilt` between 1800 and the current year, and `address` at most 255 characters.
- On `PUT /apartments/{id}`, omitting `attributes` clears the stored attributes; the title and description are required.

## Amenities

- `name` is required, at most 255 characters, unique and trimmed.
- Renaming checks uniqueness in the handler and returns 409 when another amenity already uses the name.
- Deleting an amenity that is linked to an apartment returns 409; unused amenities are deleted with 204.

## Images

Uploads use `multipart/form-data` with the field name `file`. The controller rejects a missing or empty file with 400; beyond that the upload is not validated by content type, extension or size. The original file name must be at most 255 characters.

The file is stored as `{apartmentId}/{imageId}{extension}`, with the extension taken from the uploaded file name. The file is written before the image row is saved; if saving the row fails, the stored file is removed on a best-effort basis. Integration tests replace the storage with an in-memory store.

The list endpoint returns image ids and original names. `GET /images/{id}` streams the file as `image/jpeg`, `image/png`, `image/webp` or `application/octet-stream` when the extension is unknown, and returns 404 when the row or the stored file is missing. `DELETE /images/{id}` removes both the row and the file.

## Notifications

After an apartment is created, the handler sends a notification email synchronously through `IEmailSendingService`. Delivery is best-effort: a failed email is logged as a warning and does not roll back the apartment. In integration tests the real SMTP service is replaced with an in-memory test double.

## Tests

Requirements: .NET 10 SDK and Docker. No local PostgreSQL instance is needed.

```bash
dotnet test RealEstate.slnx
```

If Docker is exposed through a non-default socket:

```bash
DOCKER_HOST=unix:///var/run/docker.sock dotnet test RealEstate.slnx
```

The integration suite:

- starts PostgreSQL with Testcontainers;
- applies the real EF Core migrations;
- replaces the notification service and file storage with test doubles;
- installs a permissive test authentication scheme (the API itself does not require authentication);
- covers amenity create/list/get/rename/delete, apartment list/create/update/delete, amenity link synchronization, listing attributes persistence and validation, cascade delete with file cleanup, image upload/list/download/delete, the creation notification, duplicate titles/names and missing resources.

The suite currently contains 34 integration tests.

Useful check:

```bash
dotnet ef migrations has-pending-model-changes \
  --project src/Infrastructure \
  --startup-project src/Api
```

## Migrations

Migrations are committed under `src/Infrastructure/Persistence/Migrations` and are applied automatically when the API starts.

To add a migration:

```bash
dotnet ef migrations add <Name> \
  --project src/Infrastructure \
  --startup-project src/Api
```

## Repository rules

- No real secrets are committed.
- `appsettings.json` contains placeholders only, with email notifications disabled.
- Uploaded files are written to `uploads/`, which is ignored by Git.
