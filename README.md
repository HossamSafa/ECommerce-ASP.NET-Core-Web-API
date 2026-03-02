# 🛒 E-Commerce Backend API (.NET)

![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20%26%20Onion-blue)
![Status](https://img.shields.io/badge/Status-In%20Progress-orange)
![License](https://img.shields.io/badge/License-MIT-green)

A scalable and production-ready **E-Commerce Backend API** built using **ASP.NET Core Web API**, following **Clean Architecture** and **Onion Architecture** principles to ensure maintainability, scalability, and clear separation of concerns.

The project implements a structured e-commerce workflow including:

- Advanced product querying  
- JWT-based authentication  
- Redis-powered basket caching  
- Order creation endpoints  

---

# 🚀 Features

## 🔐 Authentication & Security

- JWT Authentication (Bearer Token)
- Secure token generation & validation
- Current authenticated user endpoint
- Email existence validation
- Role-based authorization (extensible)
- ASP.NET Core Identity integration
- Protected endpoints using `[Authorize]`

---

## 📸 Swagger Documentation

![Swagger Screenshot](./screenshots/1.png)

---

# 🧾 Product Management

Advanced product querying powered by backend design patterns.

## 🔎 Filtering & Searching

- Filter by `BrandId`
- Filter by `TypeId`
- Search by product name

### Sorting

- Name (ASC / DESC)
- Price (ASC / DESC)

### Pagination

- Configurable page size
- Maximum page size limit enforced

---

## 🧠 Implemented Using

- Specification Pattern
- Repository Pattern
- Generic Repositories
- LINQ Expressions (`Expression<Func<T, bool>>`)

---

# 🛍 Basket System (Redis Powered)

- Shopping basket stored in Redis
- Fast read/write operations
- Persistent per-user basket
- Reduced database load using distributed caching
- Optimized performance layer between API & Database

---

# 📦 Order Processing (Partially Implemented)

## ✅ Implemented

- Create Order endpoint from authenticated user's basket
- Persist:
  - Order Items
  - Delivery Method
  - Subtotal calculation
- Secured via JWT authentication

## 🚧 In Progress

- Full Order lifecycle management:
  - Pending
  - Payment Received
  - Failed
- Retrieve orders:
  - By authenticated user
  - By order ID
- Order status updates
- Payment integration workflow

---

# 🏗 Architecture & Design Patterns

## 🧅 Onion Architecture (Domain-Centric)

The solution enforces the Dependency Rule:

- Domain Layer (Core business logic)
- Application Layer (Services & Interfaces)
- Infrastructure Layer (EF Core, Redis, Identity)
- Presentation Layer (Web API)

### Ensuring

- Loose coupling
- High testability
- Scalability
- Maintainability

---

## 🛠 Implemented Design Patterns

- Repository Pattern
- Unit of Work Pattern
- Specification Pattern
- Result Pattern (Standardized API responses)
- Factory Pattern
- Dependency Injection (Built-in ASP.NET Core DI)
- Global Exception Handling Middleware
- Custom Middleware
- LINQ Expression Trees inside Specifications

---

# 📂 Project Structure

## 📸 Project Structure Screenshots

![Project Structure 1](./screenshots/2.png)
![Project Structure 2](./screenshots/3.png)
![Project Structure 3](./screenshots/4.png)

---

# 📊 Development Status

| Module | Status |
|--------|--------|
| Authentication | ✅ Completed |
| Products | ✅ Completed |
| Basket (Redis) | ✅ Completed |
| Create Order | ✅ Implemented |
| Order Management | 🚧 In Progress |
| Payment Integration | 🚧 Planned |
| Admin Dashboard UI | 🚧 Planned |

---

# 🚀 Future Improvements

- Stripe Payment Integration
- Refresh Token Implementation
- Complete Order Lifecycle Management
- Admin Dashboard (ASP.NET Core MVC UI)
- Admin Reporting & Analytics
- Wishlist Feature
- Product Reviews & Ratings
- Email Notifications
- Unit & Integration Testing Coverage
- Docker Support
- CI/CD Pipeline Integration

---

# 🧠 Technical Stack

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Redis
- ASP.NET Core Identity
- JWT Authentication
- Clean Architecture
- Onion Architecture

---

# 👨‍💻 Author

**Hossam Safa**  
Backend Developer | .NET Enthusiast  

📌 If you find this project useful, feel free to:

- ⭐ Star the repository  
- 🍴 Fork it  
- 🛠 Contribute  
- 📢 Share it  

---

> Built with passion using ASP.NET Core & Clean Architecture principles.
