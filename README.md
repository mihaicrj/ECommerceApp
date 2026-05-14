# ECommerceApp

A simple and functional "vertical slice" of the [Automation Exercise](https://automationexercise.com/) platform built with **.NET 8** (Web API) and **Angular 18**.

---

## Prerequisites

Make sure the following are installed before continuing:

| Tool                                | Version                                       | Download                                                        |
| ----------------------------------- | --------------------------------------------- | --------------------------------------------------------------- |
| .NET SDK                            | 8.0+                                          | https://dotnet.microsoft.com/download                           |
| SQL Server                          | Any edition (Express / LocalDB is sufficient) | https://www.microsoft.com/en-us/sql-server/sql-server-downloads |
| SQL Server Management Studio (SSMS) | Latest                                        | https://aka.ms/ssmsfullsetup                                    |
| Node.js                             | 18 LTS+                                       | https://nodejs.org                                              |
| Angular CLI                         | 18.x                                          | `npm install -g @angular/cli@18`                                |

---

## 1. Restore the Database

The database backup is located at `Database/ECommerceDb.bak`.

### Option A — Using SSMS

1. Open **SQL Server Management Studio** and connect to `(localdb)\MSSQLLocalDB` (or your SQL Server instance).
2. Right-click **Databases** → **Restore Database…**
3. Select **Device** as the source, click **…** and add `Database/ECommerceDb.bak`.
4. Set the destination database name to **ECommerceDb** and click **OK**.

### Option B — Using the command line (sqlcmd)

```bash
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "RESTORE DATABASE [ECommerceDb] FROM DISK = N'<absolute-path-to>\Database\ECommerceDb.bak' WITH REPLACE"
```

Replace `<absolute-path-to>` with the full path to the repository root.

---

## 2. Configure the Backend

Open `E-Commerce-API/appsettings.json` and verify the connection string matches your SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

If you are using a named SQL Server instance instead of LocalDB, update `Server=` accordingly (e.g. `Server=.\\SQLEXPRESS`).

---

## 3. Run the .NET Backend

```bash
# From the repository root
cd E-Commerce-API

# Restore NuGet packages
dotnet restore

# Start the API (Development environment)
dotnet run
```

The API will be available at **https://localhost:7179**.  
Swagger UI: **https://localhost:7179/swagger**

---

## 4. Install Angular Dependencies

```bash
# From the repository root
cd E-commerce-Client

npm install
```

---

## 5. Start the Angular Frontend

```bash
# Still inside E-commerce-Client/
ng serve
```

The application will be available at **http://localhost:4200**.

> **Note:** The Angular dev server proxies API requests to `https://localhost:7179`. Make sure the .NET backend is running before using the frontend.

---

## Running Tests

### Backend (xUnit)

```bash
cd E-Commerce-API.Tests
dotnet test
```

### Frontend (Karma)

```bash
cd E-commerce-Client
ng test
```
