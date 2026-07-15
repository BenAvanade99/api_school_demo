---
description: Practical guidance for building ASP.NET Core endpoints with clean routing, validation, and tests
metadata:
    github-path: skills/aspnet-core-endpoint
name: aspnet-core-endpoint
---

# ASP.NET Core Endpoint Builder

Use this skill when creating or updating an endpoint in an ASP.NET Core API.

## Goal

Create endpoints that are consistent, testable, and predictable.

## Checklist

- Prefer async controller actions.
- Use `ActionResult<T>` for endpoints that return data.
- Return the right HTTP status code: `200`, `201`, `204`, `400`, `404`, `409`.
- Keep business logic out of the controller.
- Use DTOs for input/output when the domain model should not be exposed directly.
- Validate input before saving or querying.
- Use `AsNoTracking()` for read-only EF Core queries.
- Add unit tests for success and failure cases.

## Common patterns

### GET collection

- Return `IEnumerable<T>` or a DTO list.
- Use `AsNoTracking()`.
- Keep filtering, sorting, and paging explicit.

### GET by id

- Return `NotFound()` when the entity does not exist.
- Return the entity with `ActionResult<T>` when found.

### POST

- Validate the payload.
- Return `CreatedAtAction(...)` when creation succeeds.

### PUT/PATCH

- Check route id and body id consistency.
- Return `BadRequest()` for invalid input.
- Return `NotFound()` if the target does not exist.

### DELETE

- Return `NotFound()` if the target does not exist.
- Return `NoContent()` after successful deletion.

## Testing guidance

- Create tests for:
  - valid request
  - empty result
  - missing entity
  - invalid payload
- Use xUnit and an in-memory EF Core context when appropriate.
- Keep each test focused on one behavior.

