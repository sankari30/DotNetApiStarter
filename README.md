# 🚀 .NET 8 Web API Starter Template  
A production-ready starter template for building secure, scalable APIs using **.NET 8**, **Entity Framework Core**, **JWT Authentication**, **Refresh Tokens**, **Serilog Logging**, and **Clean Folder Architecture**.

This template is ideal for:
- Developers building new SaaS/API projects  
- Students learning real-world API structure  
- Teams who want a strong boilerplate foundation  
- Anyone who wants a clean, secure starting point  

---

## 🔥 Features Included

### 🔐 Authentication & Security
- JWT Authentication (Access Tokens)
- Secure Refresh Token System (Token Rotation)
- BCrypt Password Hashing
- Role-Based Authorization Ready
- Secure Auth Flow with DTOs

### 🧱 Architecture
- Clean folder structure (Controllers, Services, DTOs, Entities)
- EF Core with Code-First Migrations
- Repository-friendly design
- Strong separation of concerns

### 📊 Logging
- Serilog configured with Console + File sinks
- Structured logging best practices

### 🗄 Database
- EF Core 8
- LocalDB connection (easily switch to SQL Server/Azure SQL)

### 🛠 Developer Friendly
- Swagger UI ready
- Simple configuration in `appsettings.json`
- Clean startup pipeline
- Includes Postman Collection (optional)

---

## 📁 Project Structure

```
/Controllers
/Services
/DTOs
/Models
    /Entities
/Data
/Helpers
```

---

## 🚀 Getting Started

### 1. Clone the repo
```
git clone https://github.com/<yourusername>/dotnet-api-starter-template.git
```

### 2. Install dependencies
Open the solution in Visual Studio or VS Code.

### 3. Update your connection string (optional)
In `appsettings.json`:
```json
"ConnectionStrings": {
  "Default": "Server=(localdb)\\MSSQLLocalDB;Database=ApiStarter;Trusted_Connection=True;"
}
```

### 4. Run Migrations
```
Update-Database
```

### 5. Run the API
```
dotnet run
```

The API will launch at:  
`https://localhost:5001/swagger`

---

## 🔑 Authentication Endpoints

### Register  
POST `/api/auth/register`

### Login  
POST `/api/auth/login`

### Refresh Token  
POST `/api/auth/refresh`

### Logout / Revoke  
POST `/api/auth/logout`

---

## 🧪 Test via Swagger or Postman

Swagger UI supports:
✔ Login  
✔ Protected endpoints  
✔ Token input

---

## 📜 License
This project uses MIT License — free for personal and commercial use.

---

## ❤️ Support This Project
If you like it, give the repo a ⭐ on GitHub.  
You can also sponsor or buy the extended premium version.

---
