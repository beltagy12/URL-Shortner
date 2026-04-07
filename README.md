

#  URL Shortener - .NET Core (Three-Tier Architecture)

##  Project Overview

This project is a simple **URL Shortener Web API** built using **ASP.NET Core** and **ADO.NET** with a **Three-Tier Architecture**.

It allows users to:

* Convert long URLs into short, unique codes
* Retrieve the original URL 
* Avoid duplication 

---

##  Architecture (Three-Tier)

The project is divided into 3 main layers:

### 1️⃣ Presentation Layer (API)

* Handles HTTP requests & responses
* Contains Controllers
* Example: `UrlController.cs`

### 2️⃣ Business Logic Layer (BLL)

* Contains the core logic of the application
* Generates short codes
* Validates input data
* Prevents duplicate URLs

### 3️⃣ Data Access Layer (DAL)

* Handles communication with SQL Server
* Executes SQL queries using ADO.NET
* Responsible for:

  * Insert 
  * Retrieve 

---

##  Project Structure

```
Project Root
│
├── Controllers
│   └── UrlController.cs
│
├── BLL
│   └── UrlManager.cs
│
├── DAL
│   └── UrlDAL.cs
│
├── Models
│   └── UrlRequest.cs
│
├── wwwroot
│   └── index.html   (Simple Frontend)
│
├── database.sql
└── Program.cs
```

---

##  Technologies Used

* ASP.NET Core Web API
* ADO.NET
* SQL Server
* HTML, CSS, JavaScript (Frontend)

---

## Database Setup

1. Open **SQL Server Management Studio (SSMS)**
2. Run the following script:

```sql
CREATE DATABASE ShortURL;
GO

USE ShortURL;
GO

CREATE TABLE URLs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    LongURL NVARCHAR(MAX) NOT NULL,
    ShortCode NVARCHAR(10) NOT NULL UNIQUE,
    CreatedAt DATETIME DEFAULT GETDATE(),
    Clicks INT DEFAULT 0
);
```

---

##  Connection String

Update the connection string in:

`clsDataAccessSettings.cs`

```csharp
public static string ConnectionString = 
"Server=.\\SQLEXPRESS;Database=ShortURL;User Id=sa;Password=123456;TrustServerCertificate=True;";
```

---

##  How to Run the Project

1. Run the SQL script (`database.sql`)
2. Open the project in Visual Studio
3. Build & Run (F5)
4. Open Swagger:

```
https://localhost:7052/swagger
```

---

##  API Endpoints

###  Shorten URL

**POST** `/api/url/shorten`

```json
{
  "longUrl": "https://www.facebook.com/?locale=ar_AR"
```

Response:

```json
{
  "shortUrl": " https://localhost:7052/api/Url/kwyL71"
}
```

---


##  Frontend

A simple frontend is included inside:

```
wwwroot/index.html
```

Features:

* Input long URL
* Generate short URL
* Display clickable result

Access it via:

```
https://localhost:7052/index.html
```

---

##  Features

* Unique short code generation
* Duplicate URL detection
* SQL Server integration
* Clean Three-Tier architecture
* Simple responsive frontend

---

##  Future Improvements

* Add URL expiration
* Track click analytics
* User authentication
* Deploy to cloud

---

##  Author

Ahmed Beltagy
Faculty of Computers and Information

---

## ⭐ Notes

This project was built for learning purposes to practice:

* .NET Core Web API
* Three-Tier Architecture
* ADO.NET
* Database integration

---
