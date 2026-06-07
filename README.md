# 🛒 E-Commerce API

A full-featured E-Commerce RESTful API built with **ASP.NET Core 8** following clean architecture principles. The system supports user authentication, product browsing, cart management, and order processing.

---

## 📋 Table of Contents

- [Architecture](#architecture)
- [Tech Stack](#tech-stack)
- [Getting Started](#getting-started)
- [API Endpoints](#api-endpoints)
- [Authentication](#authentication)
- [Default Admin Account](#default-admin-account)
- [Project Structure](#project-structure)
- [Testing Video](#testing-video)

---

## 🏗️ Architecture

The project follows **N-Tier Architecture** with 3 layers + Common:

```
┌──────────────────────────────────┐
│      ECommerceAPI.API            │  ← Presentation Layer (Controllers, Middlewares)
├──────────────────────────────────┤
│      ECommerceAPI.BLL            │  ← Business Logic Layer (Services, Validators, Mapping)
├──────────────────────────────────┤
│      ECommerceAPI.DAL            │  ← Data Access Layer (Entities, Repositories, UoW, EF Core)
├──────────────────────────────────┤
│      ECommerceAPI.Common         │  ← Shared Layer (DTOs, Responses, Constants)
└──────────────────────────────────┘
```

### Design Patterns Used
- **Repository Pattern** (Generic & Non-Generic)
- **Unit of Work**
- **DTOs** (Data Transfer Objects)
- **Result Pattern** (General Response Wrapper — `ApiResponse<T>`)

---

## 🛠️ Tech Stack

| Technology | Purpose |
|---|---|
| ASP.NET Core 8 | Web API Framework |
| Entity Framework Core 8 | ORM / Data Access |
| Microsoft Identity | User Management |
| JWT Bearer | Authentication |
| Policy-Based Authorization | Authorization |
| FluentValidation | Request Validation |
| AutoMapper | Object Mapping |
| SQL Server (LocalDB) | Database |
| Swagger / Swashbuckle | API Documentation |

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server) (LocalDB or full instance)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/<your-username>/ECommerceAPI.git
   cd ECommerceAPI
   ```

2. **Update the connection string** in `ECommerceAPI.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ECommerceDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Run the application**
   ```bash
   dotnet run --project ECommerceAPI.API
   ```

4. **Access Swagger UI**  
   Navigate to: `https://localhost:5001/swagger` or `http://localhost:5000/swagger`

> **Note:** The database is created and seeded automatically on first run using `EnsureCreatedAsync()`. Roles (Admin, User) and a default Admin account are seeded automatically.

---

## 🔐 Authentication

- Uses **JWT Bearer Token** authentication
- Uses **Policy-Based Authorization** with 3 policies:
  - `AdminOnly` — Admin role required
  - `UserOnly` — User role required
  - `AdminOrUser` — Either role accepted
- **UserId is extracted from JWT Claims** (`ClaimTypes.NameIdentifier`) — never passed in the request body

### How to Authenticate

1. Register or Login via the Auth endpoints
2. Copy the JWT token from the response
3. In Swagger, click **Authorize** and enter: `Bearer <your-token>`

---

## 👤 Default Admin Account

| Field | Value |
|---|---|
| Email | `admin@ecommerce.com` |
| Password | `Admin@123` |
| Role | Admin |

---

## 📡 API Endpoints

### Authentication (`/api/auth`)

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| POST | `/api/auth/register` | Register a new user | ❌ |
| POST | `/api/auth/login` | Login and get JWT token | ❌ |

### Categories (`/api/categories`)

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| GET | `/api/categories` | Get all categories | ❌ |
| GET | `/api/categories/{id}` | Get category details | ❌ |
| POST | `/api/categories` | Create category | 🔒 Admin |
| PUT | `/api/categories/{id}` | Update category | 🔒 Admin |
| DELETE | `/api/categories/{id}` | Delete category | 🔒 Admin |
| POST | `/api/categories/{id}/image` | Upload category image | 🔒 Admin |

### Products (`/api/products`)

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| GET | `/api/products?categoryId=&name=&pageNumber=&pageSize=` | Get products (filter + search + pagination) | ❌ |
| GET | `/api/products/{id}` | Get product details | ❌ |
| POST | `/api/products` | Create product | 🔒 Admin |
| PUT | `/api/products/{id}` | Update product | 🔒 Admin |
| DELETE | `/api/products/{id}` | Delete product | 🔒 Admin |
| POST | `/api/products/{id}/image` | Upload product image | 🔒 Admin |

### Cart (`/api/cart`)

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| GET | `/api/cart` | Get user cart | 🔒 User |
| POST | `/api/cart` | Add item to cart | 🔒 User |
| PUT | `/api/cart` | Update cart item quantity | 🔒 User |
| DELETE | `/api/cart/{productId}` | Remove item from cart | 🔒 User |

### Orders (`/api/orders`)

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| POST | `/api/orders` | Place an order | 🔒 User |
| GET | `/api/orders` | View orders history | 🔒 User |
| GET | `/api/orders/{id}` | Get order details | 🔒 User |

### Image Upload (`/api/image`)

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| POST | `/api/image/upload` | Upload an image | 🔒 Admin |

---

## 📁 Project Structure

```
ECommerceAPI/
├── ECommerceAPI.API/                  # Presentation Layer
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── ProductsController.cs
│   │   ├── CartController.cs
│   │   ├── OrdersController.cs
│   │   └── ImageController.cs
│   ├── Middlewares/
│   │   └── ExceptionHandlingMiddleware.cs
│   ├── Program.cs
│   └── appsettings.json
│
├── ECommerceAPI.BLL/                  # Business Logic Layer
│   ├── Services/
│   │   ├── Interfaces/
│   │   ├── AuthService.cs
│   │   ├── CategoryService.cs
│   │   ├── ProductService.cs
│   │   ├── CartService.cs
│   │   ├── OrderService.cs
│   │   └── ImageService.cs
│   ├── Validators/
│   │   ├── Auth/
│   │   ├── Cart/
│   │   ├── Category/
│   │   ├── Order/
│   │   └── Product/
│   ├── MappingProfiles/
│   │   └── MappingProfile.cs
│   └── DependencyInjection.cs
│
├── ECommerceAPI.DAL/                  # Data Access Layer
│   ├── Context/
│   │   └── ApplicationDbContext.cs
│   ├── Entities/
│   │   ├── ApplicationUser.cs
│   │   ├── Product.cs
│   │   ├── Category.cs
│   │   ├── Cart.cs
│   │   ├── CartItem.cs
│   │   ├── Order.cs
│   │   └── OrderItem.cs
│   ├── Configurations/
│   ├── Repositories/
│   │   ├── Interfaces/
│   │   ├── GenericRepository.cs
│   │   ├── ProductRepository.cs
│   │   ├── CategoryRepository.cs
│   │   ├── CartRepository.cs
│   │   └── OrderRepository.cs
│   ├── UnitOfWork/
│   │   ├── IUnitOfWork.cs
│   │   └── UnitOfWork.cs
│   └── DependencyInjection.cs
│
├── ECommerceAPI.Common/               # Shared Layer
│   ├── DTOs/
│   │   ├── Auth/
│   │   ├── Cart/
│   │   ├── Category/
│   │   ├── Order/
│   │   └── Product/
│   ├── Responses/
│   │   ├── ApiResponse.cs
│   │   └── PaginatedResponse.cs
│   └── Constants/
│       ├── Roles.cs
│       └── Policies.cs
│
├── .gitignore
├── ECommerceAPI.slnx
└── README.md
```

---

## 🎥 Testing Video

> 📹 **Postman Testing Video:** [Add your Postman testing video link here]

---

## 📝 Key Features

- ✅ **JWT Authentication** with role-based authorization
- ✅ **Policy-Based Authorization** (AdminOnly, UserOnly, AdminOrUser)
- ✅ **Generic Repository Pattern** with specialized repositories
- ✅ **Unit of Work** for transaction management
- ✅ **FluentValidation** for input validation
- ✅ **AutoMapper** for DTO mapping
- ✅ **Result Pattern** (`ApiResponse<T>`) for consistent API responses
- ✅ **Pagination** support for product listing
- ✅ **Search & Filter** products by name and category
- ✅ **Image Upload** for products and categories
- ✅ **Global Exception Handling** middleware
- ✅ **CORS** enabled
- ✅ **Swagger** documentation with JWT authentication support
- ✅ **Async Programming** throughout all layers
- ✅ **Stock Management** with automatic deduction on order placement
- ✅ **Auto Database Seeding** (roles + admin user)

---

## 📄 License

This project is for educational purposes.
