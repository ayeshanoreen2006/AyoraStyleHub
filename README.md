# AyoraStyleHub

AyoraStyleHub is an ASP.NET Core MVC fashion e-commerce website for women's and men's clothing, shoes, bags, watches, sunglasses, jewelry, accessories, and fragrance.

## Features

- Guest product browsing
- Customer registration, login, and logout
- Admin and Customer role-based authorization
- Fashion categories for women, men, shoes, bags, watches, sunglasses, jewelry, and accessories
- Product search and filters by category, audience, season, occasion, product type, fit, size, color, and price
- Sale and new-arrival collections
- Size and color product variants with separate stock
- Product details with size guide, fabric/material, and care instructions
- Shopping bag with quantity update and free-delivery progress
- Buy Now direct checkout
- Style wishlist with priority and sale alerts
- Complete outfit bundles
- Cash on Delivery checkout
- Saved delivery addresses
- Order history, tracking, and cancellation with stock restoration
- Customer profile with Choose File profile-picture upload
- Preferred clothing size, shoe size, style preference, and favorite colors
- Product reviews with rating, quality rating, fit feedback, and size purchased
- Customer and admin notifications
- Admin dashboard
- Product, category, and variant management with image upload
- Order status management
- Customer lock and unlock
- Review moderation
- Product-wise, category-wise, audience-wise, and order-status reports
- Automated xUnit tests
- Docker and Docker Compose support
- GitHub Actions CI/CD workflow

## Technology Stack

- ASP.NET Core MVC 10
- C#
- Entity Framework Core
- Microsoft SQL Server
- ASP.NET Core Identity
- HTML5
- CSS3
- JavaScript
- Bootstrap 5
- Bootstrap Icons
- xUnit
- Docker
- GitHub Actions

## Project Structure

```text
AyoraStyleHub
├── Areas/Identity
├── Controllers
├── Data
├── Models
├── Services
├── ViewComponents
├── ViewModels
├── Views
├── wwwroot
├── docs
├── AyoraStyleHub.Tests
├── Dockerfile
├── docker-compose.yml
└── .github/workflows/ci-cd.yml