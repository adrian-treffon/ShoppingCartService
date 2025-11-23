# Shopping Cart Service

This is a backend service for a shopping cart that integrates with an external product API (Platzi Fake Store API).

## Technology Stack

- **.NET 9** - Target framework
- **C# 13** - Programming language
- **ASP.NET Core Web API** - Web framework
- **Entity Framework Core 9** - ORM
- **SQLite** - Local database
- **Swagger/OpenAPI** - API documentation
- **NUnit + FluentAssertions + Moq** - Testing framework

## Architecture

The project follows **Clean Architecture** principles with clear separation of concerns:

### Project Structure

```
ShoppingCartService/
??? Features/
?   ??? Cart/
?   ?   ??? Services/
?   ?   ?   ??? ICartService.cs    # Service interface
?   ?   ?   ??? CartService.cs           # Business logic
?   ?   ??? Models/
?   ?   ?   ??? CartResponse.cs          # DTO for cart data
?   ?   ?   ??? CartItemResponse.cs      # DTO for cart items
?   ?   ?   ??? AddCartItemRequest.cs    # DTO for adding items
?   ?   ?   ??? CartSummary.cs    # DTO for cart summary
?   ?   ??? CartController.cs       # HTTP endpoints
?   ??? Products/
?    ??? ProductsController.cs        # External API integration
??? Infrastructure/
?   ??? Database/
?       ??? Models/
?    ?   ??? Cart.cs     # Entity model
?       ?   ??? CartItem.cs          # Entity model
?       ??? Repositories/
?     ?   ??? ICartRepository.cs       # Repository interface
?       ?   ??? CartRepository.cs        # Data access layer
?       ??? Migrations/        # EF Core migrations
?  ??? ShoppingCartContext.cs   # DbContext
??? Program.cs   # Application entry point
```

### Architectural Layers

1. **Controllers** (Presentation Layer)
   - Handle HTTP requests/responses
   - Return appropriate status codes
 - No business logic

2. **Services** (Business Logic Layer)
   - Contain business rules and validations
   - Orchestrate operations
   - Map between entities and DTOs

3. **Repositories** (Data Access Layer)
   - Handle database operations (CRUD)
   - Work with Entity Framework Core
   - Return entity models

4. **Models**
   - **DTOs** (`Features/Cart/Models/`) - Data Transfer Objects for API
   - **Entities** (`Infrastructure/Database/Models/`) - Database models

### Design Patterns Used

- **Repository Pattern** - Abstraction over data access
- **Service Pattern** - Business logic separation
- **Dependency Injection** - Loose coupling
- **DTO Pattern** - Separation of API contracts from domain models

## Running the Solution

### Prerequisites

- .NET 9 SDK
- Visual Studio 2022 or JetBrains Rider (optional)

### Steps

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd "Shopping Cart Service"
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Configure connection string (optional):
   - Default: SQLite database `shoppingcart.db` in output directory
   - Override in `appsettings.json` or User Secrets

4. Run the project:
   ```bash
   dotnet run --project ShoppingCartService
   ```

5. Access the API:
   - **HTTPS**: `https://localhost:7248`
   - **HTTP**: `http://localhost:5094`
   - **Swagger UI**: `https://localhost:7248/swagger`

### Database

The SQLite database file (`shoppingcart.db`) will be automatically created in the project's output directory on first run using `EnsureCreated()`.

For production deployments, use EF Core migrations:
```bash
dotnet ef migrations add InitialCreate --project ShoppingCartService
dotnet ef database update --project ShoppingCartService
```

## API Endpoints

### Products

- **GET** `/products` - Browse available products from Platzi Fake Store API
  - Returns: `200 OK` with product list (JSON string)
  - Returns: `500 Internal Server Error` on external API failure

### Cart Management

- **POST** `/cart` - Create a new shopping cart
  - Returns: `201 Created` with `CartResponse`
  - Location header: `/Cart/{id}`

- **GET** `/cart/{id}` - View the contents of a specific cart
  - Returns: `200 OK` with `CartResponse`
  - Returns: `404 Not Found` if cart doesn't exist

- **POST** `/cart/{id}/items` - Add a product to the cart
  - Request body: `AddCartItemRequest`
    ```json
    {
      "productId": 123,
      "productName": "Product Name",
      "quantity": 2,
      "price": 29.99
    }
    ```
  - Returns: `204 No Content` on success
  - Returns: `404 Not Found` if cart doesn't exist
  - **Note**: If product already exists in cart, quantity is incremented

- **GET** `/cart/{id}/summary` - Display a summary of the current order
  - Returns: `200 OK` with `CartSummary`
    ```json
    {
      "totalItems": 5,
      "totalPrice": 149.95
    }
    ```
  - Returns: `404 Not Found` if cart doesn't exist

## Testing

The project includes comprehensive unit tests using:
- **NUnit** - Test framework
- **FluentAssertions** - Fluent assertion library
- **Moq** - Mocking framework

Run tests:
```bash
dotnet test
```

### Test Coverage

- `CartServiceTests` - 100% coverage of `CartService` business logic
  - Cart retrieval (exists/not exists)
  - Cart creation
  - Adding items (new/existing products)
  - Cart summary calculation

## Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=shoppingcart.db"
  },
  "Logging": {
  "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### User Secrets (Development)

For sensitive configuration:
```bash
dotnet user-secrets init --project ShoppingCartService
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your-connection-string"
```

## Key Features

? **Clean Architecture** - Separation of concerns  
? **Repository + Service Pattern** - Maintainable codebase  
? **DTO Pattern** - API contracts separated from entities  
? **Automatic Database Creation** - No manual setup required  
? **Swagger Documentation** - Interactive API explorer  
? **Comprehensive Unit Tests** - High code quality  
? **Modern C# Features** - Primary constructors, collection expressions, record types  
? **Dependency Injection** - Loosely coupled components  

## Development Guidelines

- **Controllers**: Only HTTP concerns (routing, status codes)
- **Services**: Business logic and orchestration
- **Repositories**: Data access only (CRUD operations)
- **DTOs**: Use for all API requests/responses
- **Entities**: Never expose directly through API
- **Testing**: Mock services, not repositories, in controller tests

## Future Improvements

- [ ] Add authentication/authorization
- [ ] Implement CQRS pattern for complex operations
- [ ] Add caching layer (Redis)
- [ ] Implement soft delete for carts
- [ ] Add cart expiration policy
- [ ] Product price validation against external API
- [ ] Implement event sourcing for cart state changes
- [ ] Add background jobs for abandoned cart cleanup

## License

[Your License Here]

## Contributing

[Your Contributing Guidelines Here]
