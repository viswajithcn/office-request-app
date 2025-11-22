# OfficeRequest - Office Supply Request Management System

A full-stack web application for managing office supply requests with role-based access control. Built with Angular, ASP.NET Core, and SQLite.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Setup Instructions](#setup-instructions)
- [API Documentation](#api-documentation)
- [User Guide](#user-guide)
- [Development](#development)

## 🎯 Overview

OfficeRequest is an internal portal designed to streamline the process of requesting and managing office supplies. The system supports two types of users:

- **Users**: Can create and view their own supply requests
- **Admins**: Can view all requests and approve or reject them

## ✨ Features

### User Features
- 🔐 Secure authentication with JWT tokens
- ➕ Create new supply requests with details (title, description, category, quantity)
- 📋 View personal request history
- 📊 Track request status (Pending, Approved, Rejected)
- 💬 View admin review comments

### Admin Features
- 🔐 Secure authentication with JWT tokens
- 📊 Dashboard with request statistics
- 👀 View all user requests
- ✅ Approve requests
- ❌ Reject requests with comments
- 🔍 Filter requests by status
- 📈 Real-time request counts

## 🏗️ Architecture

### System Architecture

```
┌─────────────────┐         ┌──────────────────┐         ┌─────────────┐
│                 │         │                  │         │             │
│  Angular SPA    │ ←HTTP→  │  ASP.NET Core    │ ←EF→    │   SQLite    │
│  (Port 4200)    │  REST   │  Web API         │  Core   │  Database   │
│                 │         │  (Port 5000)     │         │             │
└─────────────────┘         └──────────────────┘         └─────────────┘
```

### Component Architecture

#### Backend (ASP.NET Core Web API)

```
Backend/OfficeRequest.API/
│
├── Controllers/          # API Endpoints
│   ├── AuthController    # Authentication (Login, Register)
│   └── RequestsController # Request CRUD & Review
│
├── Services/             # Business Logic
│   ├── AuthService       # JWT generation, user auth
│   └── RequestService    # Request operations
│
├── Models/               # Entity Models
│   ├── User             # User entity
│   ├── Request          # Request entity
│   └── AuditLog         # Audit trail
│
├── DTOs/                # Data Transfer Objects
│   ├── UserDtos         # User-related DTOs
│   └── RequestDtos      # Request-related DTOs
│
├── Data/                # Database Context
│   └── ApplicationDbContext # EF Core DbContext
│
├── Helpers/             # Utility Classes
│   └── JwtSettings      # JWT configuration
│
└── Middleware/          # Custom Middleware
```

#### Frontend (Angular)

```
Frontend/office-request-app/src/app/
│
├── components/          # UI Components
│   ├── login/          # Login page
│   ├── user-dashboard/ # User dashboard
│   ├── admin-dashboard/# Admin dashboard
│   └── request-form/   # Request creation form
│
├── services/           # API Services
│   ├── auth.service    # Authentication
│   └── request.service # Request operations
│
├── models/             # TypeScript Models
│   ├── user.model      # User interfaces
│   └── request.model   # Request interfaces
│
├── guards/             # Route Guards
│   ├── auth.guard      # Authentication guard
│   └── auth.interceptor# JWT interceptor
│
└── environments/       # Configuration
    ├── environment.ts  # Development config
    └── environment.prod.ts # Production config
```

### Database Schema

```sql
Users Table
├── Id (PK)
├── Username (Unique)
├── Email (Unique)
├── PasswordHash
├── FullName
├── Role (Admin/User)
├── IsActive
├── CreatedAt
└── UpdatedAt

Requests Table
├── Id (PK)
├── UserId (FK → Users.Id)
├── Title
├── Description
├── Category
├── Quantity
├── Status (Pending/Approved/Rejected)
├── RequestedAt
├── ReviewedAt
├── ReviewedBy (FK → Users.Id)
├── ReviewComments
└── UpdatedAt

AuditLogs Table
├── Id (PK)
├── UserId (FK → Users.Id)
├── Action
├── EntityType
├── EntityId
├── Details
├── IpAddress
└── CreatedAt
```

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0
- **Database**: SQLite with Entity Framework Core
- **Authentication**: JWT Bearer tokens
- **Password Hashing**: BCrypt
- **API Documentation**: Swagger/OpenAPI

### Frontend
- **Framework**: Angular 18
- **HTTP Client**: Angular HttpClient
- **Routing**: Angular Router
- **Forms**: Reactive Forms
- **State Management**: RxJS BehaviorSubject
- **Styling**: CSS3

### Development Tools
- **.NET SDK**: 8.0+
- **Node.js**: 18+
- **npm**: 9+

## 📁 Project Structure

```
Demo App 2/
│
├── Backend/
│   └── OfficeRequest.API/
│       ├── Controllers/
│       ├── Services/
│       ├── Models/
│       ├── DTOs/
│       ├── Data/
│       ├── Helpers/
│       ├── Middleware/
│       ├── Properties/
│       ├── Program.cs
│       ├── appsettings.json
│       └── OfficeRequest.API.csproj
│
├── Frontend/
│   └── office-request-app/
│       ├── src/
│       │   ├── app/
│       │   │   ├── components/
│       │   │   ├── services/
│       │   │   ├── models/
│       │   │   ├── guards/
│       │   │   ├── app.component.ts
│       │   │   ├── app.config.ts
│       │   │   └── app.routes.ts
│       │   ├── environments/
│       │   ├── index.html
│       │   ├── main.ts
│       │   └── styles.css
│       ├── angular.json
│       ├── package.json
│       └── tsconfig.json
│
├── DATABASE_SCHEMA.md
└── README.md
```

## 🚀 Setup Instructions

### Prerequisites

1. Install **.NET SDK 8.0** or later
   - Download from: https://dotnet.microsoft.com/download
   - Verify: `dotnet --version`

2. Install **Node.js 18+** and **npm**
   - Download from: https://nodejs.org/
   - Verify: `node --version` and `npm --version`

### Backend Setup

1. **Navigate to the backend directory:**
   ```powershell
   cd "d:\Projects\Training\Demo App 2\Backend\OfficeRequest.API"
   ```

2. **Restore NuGet packages:**
   ```powershell
   dotnet restore
   ```

3. **Build the project:**
   ```powershell
   dotnet build
   ```

4. **Run the application:**
   ```powershell
   dotnet run
   ```

   The API will start at:
   - HTTP: `http://localhost:5000`
   - HTTPS: `https://localhost:5001`
   - Swagger UI: `http://localhost:5000/swagger`

5. **Database Setup:**
   - The SQLite database is automatically created on first run
   - Database file: `officerequest.db`
   - Seeded with test users (see below)

### Frontend Setup

1. **Navigate to the frontend directory:**
   ```powershell
   cd "d:\Projects\Training\Demo App 2\Frontend\office-request-app"
   ```

2. **Install npm packages:**
   ```powershell
   npm install
   ```

3. **Start the development server:**
   ```powershell
   npm start
   ```

   The application will start at: `http://localhost:4200`

4. **Build for production:**
   ```powershell
   npm run build
   ```

## 🔐 Test Credentials

The system comes pre-seeded with test users:

### Admin User
- **Username**: `admin`
- **Password**: `Admin@123`
- **Role**: Admin
- **Access**: Full access to all requests and admin dashboard

### Regular User
- **Username**: `john.doe`
- **Password**: `User@123`
- **Role**: User
- **Access**: Can create and view own requests

## 📚 API Documentation

### Base URL
```
http://localhost:5000/api
```

### Authentication Endpoints

#### POST /api/auth/login
Login to the system.

**Request:**
```json
{
  "username": "admin",
  "password": "Admin@123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": 1,
    "username": "admin",
    "email": "admin@officerequest.com",
    "fullName": "System Administrator",
    "role": "Admin",
    "isActive": true,
    "createdAt": "2024-01-01T00:00:00Z"
  }
}
```

#### POST /api/auth/register
Register a new user.

**Request:**
```json
{
  "username": "newuser",
  "email": "newuser@example.com",
  "password": "Password@123",
  "fullName": "New User"
}
```

#### GET /api/auth/me
Get current user details (requires authentication).

**Headers:**
```
Authorization: Bearer {token}
```

### Request Endpoints

#### GET /api/requests
Get all requests (admins see all, users see only their own).

**Headers:**
```
Authorization: Bearer {token}
```

**Response:**
```json
[
  {
    "id": 1,
    "userId": 2,
    "userName": "john.doe",
    "userFullName": "John Doe",
    "title": "New Monitor",
    "description": "Need a 27-inch monitor",
    "category": "Electronics",
    "quantity": 1,
    "status": "Pending",
    "requestedAt": "2024-01-15T10:00:00Z",
    "reviewedAt": null,
    "reviewedBy": null,
    "reviewerName": null,
    "reviewComments": null,
    "updatedAt": "2024-01-15T10:00:00Z"
  }
]
```

#### GET /api/requests/{id}
Get a specific request by ID.

#### POST /api/requests
Create a new request.

**Request:**
```json
{
  "title": "Office Chair",
  "description": "Ergonomic chair needed",
  "category": "Furniture",
  "quantity": 1
}
```

#### PUT /api/requests/{id}
Update a pending request (only the requester can update).

**Request:**
```json
{
  "title": "Updated Title",
  "description": "Updated description",
  "quantity": 2
}
```

#### DELETE /api/requests/{id}
Delete a request (users can delete their pending requests, admins can delete any).

#### POST /api/requests/{id}/review
Review a request (admin only).

**Request:**
```json
{
  "status": "Approved",
  "reviewComments": "Approved for purchase"
}
```

### Status Codes

- **200 OK**: Successful request
- **201 Created**: Resource created successfully
- **204 No Content**: Successful deletion
- **400 Bad Request**: Invalid request data
- **401 Unauthorized**: Authentication required or failed
- **403 Forbidden**: Insufficient permissions
- **404 Not Found**: Resource not found
- **500 Internal Server Error**: Server error

## 📖 User Guide

### For Regular Users

1. **Login**
   - Navigate to `http://localhost:4200`
   - Enter your username and password
   - Click "Login"

2. **View Your Requests**
   - After login, you'll see your dashboard
   - All your requests are displayed as cards
   - Each card shows title, description, category, quantity, and status

3. **Create a New Request**
   - Click the "+ New Request" button
   - Fill in the form:
     - Title (required)
     - Description (optional)
     - Category (optional: Electronics, Furniture, Stationery, Other)
     - Quantity (required, 1-1000)
   - Click "Create Request"

4. **View Request Status**
   - **Pending**: Request is awaiting admin review
   - **Approved**: Request has been approved
   - **Rejected**: Request was rejected (review comments shown)

### For Administrators

1. **Login**
   - Use admin credentials
   - You'll be redirected to the admin dashboard

2. **Dashboard Overview**
   - View statistics: Total, Pending, Approved, Rejected requests
   - See all requests from all users

3. **Filter Requests**
   - Use filter buttons to view:
     - All requests
     - Pending requests
     - Approved requests
     - Rejected requests

4. **Review Requests**
   - For pending requests:
     - Click "Approve" to approve
     - Click "Reject" to reject (you'll be prompted for comments)
   - Reviewed requests show review date and comments

5. **Logout**
   - Click "Logout" in the header

## 🔧 Development

### Running in Development Mode

**Backend:**
```powershell
cd Backend/OfficeRequest.API
dotnet watch run
```
Hot reload enabled for C# code changes.

**Frontend:**
```powershell
cd Frontend/office-request-app
npm start
```
Hot reload enabled for Angular code changes.

### Database Migrations

If you modify the database models:

```powershell
cd Backend/OfficeRequest.API
dotnet ef migrations add MigrationName
dotnet ef database update
```

### API Testing

Use Swagger UI at `http://localhost:5000/swagger` for interactive API testing.

### Configuration

**Backend Configuration** (`appsettings.json`):
- Database connection string
- JWT settings (secret, issuer, audience, expiration)
- CORS allowed origins

**Frontend Configuration** (`src/environments/environment.ts`):
- API base URL

## 🔒 Security Features

1. **Password Hashing**: BCrypt with salt
2. **JWT Authentication**: Secure token-based authentication
3. **Role-Based Authorization**: Admin and User roles
4. **CORS Protection**: Configured allowed origins
5. **Input Validation**: Server-side and client-side validation
6. **SQL Injection Protection**: Entity Framework parameterized queries
7. **HTTPS Support**: Enabled by default

## 📝 Notes

- The SQLite database file (`officerequest.db`) will be created in the backend project directory
- JWT tokens expire after 24 hours (configurable in `appsettings.json`)
- All dates are stored in UTC
- The application uses standalone Angular components (Angular 18+ style)

## 🎨 Customization

### Changing Colors
Edit the CSS files in each component's folder to customize the color scheme.

### Adding New Request Categories
Update `RequestCategory` enum in:
- Backend: `Models/Request.cs`
- Frontend: `models/request.model.ts`

### Modifying Token Expiration
Edit `JwtSettings.ExpirationInMinutes` in `appsettings.json`.

## 🐛 Troubleshooting

### Backend Issues

**Database not created:**
- Ensure the application has write permissions in the directory
- Check the connection string in `appsettings.json`

**Port conflicts:**
- Change ports in `Properties/launchSettings.json`

### Frontend Issues

**npm install fails:**
- Clear npm cache: `npm cache clean --force`
- Delete `node_modules` and retry

**API connection errors:**
- Verify backend is running at `http://localhost:5000`
- Check CORS configuration in backend
- Verify API URL in `environments/environment.ts`

## 📄 License

This is a demo application created for training purposes.

## 👥 Support

For questions or issues, please refer to the project documentation or contact your development team.

---

**Built with ❤️ using Angular, ASP.NET Core, and SQLite**
