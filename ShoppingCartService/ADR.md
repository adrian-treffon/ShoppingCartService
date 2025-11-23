# Architectural Decision Records (ADR)

This file contains a list of architectural decisions made during the development of the Shopping Cart Service project.

---

## ADR-001: Using SQLite for Local Database

**Status:** Accepted  
**Date:** 2024-11-23  
**Deciders:** Development Team

### Context

The application needs a way to persist the state of shopping carts. We needed to choose a database solution that balances simplicity for development with functionality for the application's requirements.

### Decision

We will use a **local SQLite database file** for data persistence.

### Rationale

- **Simplicity**: No separate database server required
- **Easy Setup**: Database file is automatically created on first run
- **Development Speed**: Immediate development without infrastructure setup
- **Portability**: Single-file database easy to share and version
- **Sufficient for MVP**: Meets current requirements for cart persistence
- **EF Core Support**: Full Entity Framework Core compatibility

### Consequences

**Positive:**
- Zero configuration for developers to get started
- Fast local development experience
- Easy to reset/delete database during development
- Works seamlessly with EF Core migrations
- Perfect for demos and prototypes

**Negative:**
- Not suitable for production at scale
- No built-in concurrency handling for multiple instances
- Limited to single-server deployments
- No built-in backup/replication features

**Migration Path:**
For production, migrate to PostgreSQL, SQL Server, or MySQL by simply changing the connection string and provider in `Program.cs`.

---

## ADR-002: Repository + Service Pattern Architecture

**Status:** Accepted  
**Date:** 2024-11-23  
**Deciders:** Development Team

### Context

We needed to decide on the architectural pattern for organizing business logic and data access. The application could use various approaches: direct DbContext usage in controllers, repository pattern, CQRS, or service-oriented architecture.

### Decision

We will implement a **layered architecture using Repository Pattern for data access and Service Pattern for business logic**.

### Architecture Layers

1. **Controllers** - HTTP/API layer
2. **Services** - Business logic layer
3. **Repositories** - Data access layer
4. **Models** - Entities (database) and DTOs (API contracts)

### Rationale

- **Separation of Concerns**: Each layer has a single responsibility
- **Testability**: Easy to mock repositories and services
- **Maintainability**: Changes in one layer don't affect others
- **Industry Standard**: Well-understood pattern by most developers
- **Flexibility**: Easy to swap data access implementations

### Consequences

**Positive:**
- Clean, maintainable codebase
- Easy to write unit tests with mocking
- Business logic isolated from data access
- Controllers remain thin and focused on HTTP concerns
- Can switch databases without touching business logic

**Negative:**
- More files and interfaces to manage
- Slight overhead for simple CRUD operations
- Learning curve for developers new to the pattern

**Example Flow:**
```
Request ? Controller ? Service ? Repository ? Database
Response ? Controller ? Service ? Repository ? Database
```

---

## ADR-003: Using DTOs Instead of Exposing Entities

**Status:** Accepted  
**Date:** 2024-11-23  
**Deciders:** Development Team

### Context

We needed to decide whether to return Entity Framework entities directly from API endpoints or use Data Transfer Objects (DTOs). Direct entity exposure can lead to circular reference issues, over-posting vulnerabilities, and tight coupling between API contracts and database schema.

### Decision

We will use **DTOs for all API requests and responses**, never exposing EF Core entities directly.

### DTO Types Implemented

- `CartResponse` - Cart data returned by API
- `CartItemResponse` - Individual cart item data
- `AddCartItemRequest` - Request to add item to cart
- `CartSummary` - Cart summary information

### Rationale

- **Prevents Circular References**: EF navigation properties cause JSON serialization issues
- **API Contract Independence**: Database changes don't break API
- **Security**: Control exactly what data is exposed
- **Validation**: Clear input validation boundaries
- **Performance**: Return only necessary data
- **Versioning**: Easier to version APIs

### Consequences

**Positive:**
- No JSON serialization errors from circular references
- Clean API contracts
- Database refactoring doesn't break API clients
- Better security (no accidental data leaks)
- Explicit mapping shows data flow

**Negative:**
- Additional mapping code required
- More files and classes to maintain
- Slight performance overhead for mapping

**Implementation:**
```csharp
// Service maps Entity ? DTO
private static CartResponse MapToCartResponse(CartEntity cart)
{
    return new CartResponse
    {
        Id = cart.Id,
        Items = cart.Items.Select(MapToCartItemResponse).ToList()
    };
}
```

---

## ADR-004: Dependency Injection for All Dependencies

**Status:** Accepted  
**Date:** 2024-11-23  
**Deciders:** Development Team

### Context

We needed to decide how to manage dependencies between components (controllers, services, repositories). Options included manual instantiation, static classes, service locator pattern, or dependency injection.

### Decision

We will use **ASP.NET Core's built-in Dependency Injection container** for all component dependencies.

### Registered Services

```csharp
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddHttpClient(); // For ProductsController
```

### Rationale

- **Loose Coupling**: Components depend on abstractions (interfaces)
- **Testability**: Easy to inject mocks for unit testing
- **Lifetime Management**: Framework handles object lifecycle
- **Built-in**: No additional libraries needed
- **Best Practice**: Standard approach in .NET applications

### Consequences

**Positive:**
- Controllers automatically receive dependencies
- Easy to swap implementations (e.g., mock for testing)
- No manual object creation needed
- Thread-safe singleton/scoped instances
- Constructor injection makes dependencies explicit

**Negative:**
- Runtime errors if registration is missing
- Slight learning curve for DI concepts
- All dependencies must be registered

**Scopes Used:**
- `Scoped` - Cart services/repositories (per HTTP request)
- `Singleton` - Would be used for caching, logging (shared)
- `Transient` - Not used currently

---

## ADR-005: Primary Constructors and Modern C# Features

**Status:** Accepted  
**Date:** 2024-11-23  
**Deciders:** Development Team

### Context

C# 13 and .NET 9 introduce new language features. We needed to decide whether to adopt these modern features or stick with traditional syntax.

### Decision

We will **embrace modern C# features** where they improve code readability and reduce boilerplate.

### Features Adopted

1. **Primary Constructors** (C# 12)
   ```csharp
   public class CartService(ICartRepository repository) : ICartService
   ```

2. **Collection Expressions** (C# 12)
   ```csharp
   Items = [.. cart.Items.Select(MapToItem)]
   Items = [] // Empty collection
   ```

3. **Record Types** (C# 9)
   ```csharp
   public record CartSummary
   {
  public int TotalItems { get; init; }
       public decimal TotalPrice { get; init; }
   }
   ```

4. **Pattern Matching**
   ```csharp
   if (cart is null) return null;
   if (existingItem is not null) { ... }
   ```

5. **Target-Typed New**
   ```csharp
   var item = new CartItem { ... }; // Type inferred
   ```

### Rationale

- **Less Boilerplate**: Primary constructors eliminate field declarations
- **Immutability**: Records encourage immutable DTOs
- **Readability**: Collection expressions are clearer
- **Type Safety**: Pattern matching catches more bugs at compile time
- **Modern Standards**: Align with current .NET best practices

### Consequences

**Positive:**
- More concise, readable code
- Fewer lines of boilerplate
- Compile-time safety improvements
- DTOs are immutable by default
- Modern codebase easier for new .NET developers

**Negative:**
- Requires .NET 9 and C# 13
- Team must learn new syntax
- Some developers may prefer traditional syntax

---

## ADR-006: No ActionResult in Controllers - Direct Type Returns

**Status:** Accepted  
**Date:** 2024-11-23  
**Deciders:** Development Team

### Context

Traditional ASP.NET MVC controllers return `ActionResult<T>` or `IActionResult`. We needed to decide whether to continue this pattern or use direct type returns.

### Decision

Controllers will **return concrete types directly** and manually set HTTP status codes via `HttpContext.Response.StatusCode`.

### Rationale

- **Simplicity**: Clearer return types
- **Modern API Design**: Less MVC, more Web API
- **Explicit Status Codes**: Visible in method body
- **Better Swagger Documentation**: With `[ProducesResponseType]`

### Consequences

**Positive:**
- Cleaner method signatures
- Explicit status code handling
- Better API documentation
- Less "framework magic"

**Negative:**
- Manual status code management
- More verbose than `return NotFound()`
- Need to remember to set status codes

**Example:**
```csharp
[HttpGet("{id}")]
[ProducesResponseType<CartResponse>(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<CartResponse?> GetCart(int id)
{
var cart = await _cartService.GetCartByIdAsync(id);
    
    if (cart is null)
    {
 HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
        return null;
    }

    return cart;
}
```

---

## ADR-007: Automatic Database Creation with EnsureCreated()

**Status:** Accepted (Development Only)  
**Date:** 2024-11-23  
**Deciders:** Development Team

### Context

We needed to decide how to handle database initialization. Options included manual migration execution, automatic migrations, or `EnsureCreated()`.

### Decision

Use **`db.Database.EnsureCreated()`** in development for automatic database creation on startup.

### Implementation

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShoppingCartContext>();
    db.Database.EnsureCreated();
}
```

### Rationale

- **Zero Setup**: Developers don't need to run migrations manually
- **Fast Iteration**: Database recreated automatically on schema changes
- **Demo Friendly**: Easy to reset database
- **Prototyping**: Perfect for MVP and POC

### Consequences

**Positive:**
- No manual migration commands needed
- Database always matches current model
- Easy for new developers to get started
- Great for demos and testing

**Negative:**
- **NOT for production**: Doesn't respect migrations
- **Data loss on schema change**: Recreates database
- No migration history
- No way to rollback schema changes

**Production Strategy:**
Replace with proper migrations:
```csharp
// Production: Use migrations
await db.Database.MigrateAsync();
```

---

## ADR-008: Swagger/OpenAPI for API Documentation

**Status:** Accepted
**Date:** 2024-11-23  
**Deciders:** Development Team

### Context

We needed to provide API documentation for developers consuming the API. Options included manual documentation, Postman collections, or Swagger/OpenAPI.

### Decision

Use **Swagger UI with ASP.NET Core OpenAPI** for interactive API documentation.

### Implementation

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

### Rationale

- **Interactive Documentation**: Try APIs directly in browser
- **Auto-Generated**: Reflects current API state
- **Industry Standard**: OpenAPI specification
- **Developer Experience**: Easy to explore and test APIs
- **Type Safety**: Generated from code, always up-to-date

### Consequences

**Positive:**
- Always up-to-date documentation
- Interactive testing interface
- No manual documentation maintenance
- Client SDK generation possible
- Industry-standard format

**Negative:**
- Only available in development by default
- Exposes API structure (secure production instance)
- Additional package dependency

**Access:**
- Swagger UI: `https://localhost:7248/swagger`
- OpenAPI JSON: `https://localhost:7248/swagger/v1/swagger.json`

---

## Summary

These ADRs document the key architectural decisions that shape the Shopping Cart Service. They serve as a reference for:

- Understanding why certain patterns were chosen
- Onboarding new team members
- Evaluating future architectural changes
- Maintaining consistency across the codebase

For questions or proposed changes to these decisions, please open a discussion with the development team.
