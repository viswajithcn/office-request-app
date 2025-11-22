# OfficeRequest - Architecture Overview

## System Components

### 1. Three-Tier Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                     PRESENTATION LAYER                          │
│                                                                 │
│  ┌────────────────────────────────────────────────────────┐   │
│  │             Angular SPA (Port 4200)                    │   │
│  │                                                        │   │
│  │  Components:                                          │   │
│  │  - LoginComponent          - RequestFormComponent    │   │
│  │  - UserDashboardComponent  - AdminDashboardComponent │   │
│  │                                                        │   │
│  │  Services:                                            │   │
│  │  - AuthService            - RequestService           │   │
│  │                                                        │   │
│  │  Guards & Interceptors:                              │   │
│  │  - AuthGuard              - AdminGuard               │   │
│  │  - AuthInterceptor (JWT)                             │   │
│  └────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
                              ↕ HTTP/REST (JSON)
┌─────────────────────────────────────────────────────────────────┐
│                      BUSINESS LOGIC LAYER                       │
│                                                                 │
│  ┌────────────────────────────────────────────────────────┐   │
│  │        ASP.NET Core Web API (Port 5000/5001)          │   │
│  │                                                        │   │
│  │  Controllers:                                         │   │
│  │  - AuthController                                     │   │
│  │    • POST /api/auth/login                            │   │
│  │    • POST /api/auth/register                         │   │
│  │    • GET  /api/auth/me                               │   │
│  │                                                        │   │
│  │  - RequestsController                                 │   │
│  │    • GET    /api/requests                            │   │
│  │    • GET    /api/requests/{id}                       │   │
│  │    • POST   /api/requests                            │   │
│  │    • PUT    /api/requests/{id}                       │   │
│  │    • DELETE /api/requests/{id}                       │   │
│  │    • POST   /api/requests/{id}/review                │   │
│  │                                                        │   │
│  │  Services:                                            │   │
│  │  - AuthService (JWT, Password hashing)               │   │
│  │  - RequestService (Business logic)                   │   │
│  │                                                        │   │
│  │  Middleware:                                          │   │
│  │  - JWT Authentication                                 │   │
│  │  - CORS Policy                                        │   │
│  │  - Exception Handling                                 │   │
│  └────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
                              ↕ Entity Framework Core
┌─────────────────────────────────────────────────────────────────┐
│                       DATA ACCESS LAYER                         │
│                                                                 │
│  ┌────────────────────────────────────────────────────────┐   │
│  │              ApplicationDbContext (EF Core)            │   │
│  │                                                        │   │
│  │  DbSets:                                              │   │
│  │  - Users                                              │   │
│  │  - Requests                                           │   │
│  │  - AuditLogs                                          │   │
│  └────────────────────────────────────────────────────────┘   │
│                              ↕                                  │
│  ┌────────────────────────────────────────────────────────┐   │
│  │           SQLite Database (officerequest.db)          │   │
│  │                                                        │   │
│  │  Tables:                                              │   │
│  │  - Users (PK: Id)                                     │   │
│  │  - Requests (PK: Id, FK: UserId, ReviewedBy)         │   │
│  │  - AuditLogs (PK: Id, FK: UserId)                    │   │
│  └────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
```

## 2. Data Flow Diagrams

### User Login Flow

```
┌──────┐          ┌─────────┐          ┌─────────┐          ┌──────────┐
│User  │          │Angular  │          │API      │          │Database  │
└──┬───┘          └────┬────┘          └────┬────┘          └────┬─────┘
   │                   │                    │                     │
   │ 1. Enter creds    │                    │                     │
   ├──────────────────>│                    │                     │
   │                   │ 2. POST /auth/login│                     │
   │                   ├───────────────────>│                     │
   │                   │                    │ 3. Query user       │
   │                   │                    ├────────────────────>│
   │                   │                    │ 4. User data        │
   │                   │                    │<────────────────────┤
   │                   │                    │ 5. Verify password  │
   │                   │                    │     (BCrypt)        │
   │                   │                    │ 6. Generate JWT     │
   │                   │ 7. Token + User    │                     │
   │                   │<───────────────────┤                     │
   │ 8. Store token    │                    │                     │
   │    in localStorage│                    │                     │
   │ 9. Redirect to    │                    │                     │
   │    dashboard      │                    │                     │
   │<──────────────────┤                    │                     │
```

### Create Request Flow (User)

```
┌──────┐          ┌─────────┐          ┌─────────┐          ┌──────────┐
│User  │          │Angular  │          │API      │          │Database  │
└──┬───┘          └────┬────┘          └────┬────┘          └────┬─────┘
   │                   │                    │                     │
   │ 1. Fill form      │                    │                     │
   ├──────────────────>│                    │                     │
   │ 2. Submit         │                    │                     │
   ├──────────────────>│                    │                     │
   │                   │ 3. POST /requests  │                     │
   │                   │    (with JWT)      │                     │
   │                   ├───────────────────>│                     │
   │                   │                    │ 4. Validate token   │
   │                   │                    │ 5. Extract userId   │
   │                   │                    │ 6. Create request   │
   │                   │                    ├────────────────────>│
   │                   │                    │ 7. Request saved    │
   │                   │                    │<────────────────────┤
   │                   │ 8. Return request  │                     │
   │                   │<───────────────────┤                     │
   │ 9. Navigate to    │                    │                     │
   │    dashboard      │                    │                     │
   │<──────────────────┤                    │                     │
```

### Review Request Flow (Admin)

```
┌──────┐          ┌─────────┐          ┌─────────┐          ┌──────────┐
│Admin │          │Angular  │          │API      │          │Database  │
└──┬───┘          └────┬────┘          └────┬────┘          └────┬─────┘
   │                   │                    │                     │
   │ 1. Click Approve/ │                    │                     │
   │    Reject         │                    │                     │
   ├──────────────────>│                    │                     │
   │ 2. Enter comments │                    │                     │
   ├──────────────────>│                    │                     │
   │                   │ 3. POST /requests/ │                     │
   │                   │    {id}/review     │                     │
   │                   │    (with JWT)      │                     │
   │                   ├───────────────────>│                     │
   │                   │                    │ 4. Verify admin role│
   │                   │                    │ 5. Find request     │
   │                   │                    ├────────────────────>│
   │                   │                    │ 6. Request data     │
   │                   │                    │<────────────────────┤
   │                   │                    │ 7. Update status,   │
   │                   │                    │    reviewedBy, etc. │
   │                   │                    ├────────────────────>│
   │                   │                    │ 8. Updated          │
   │                   │                    │<────────────────────┤
   │                   │ 9. Return updated  │                     │
   │                   │    request         │                     │
   │                   │<───────────────────┤                     │
   │ 10. Refresh list  │                    │                     │
   │<──────────────────┤                    │                     │
```

## 3. Security Architecture

### Authentication & Authorization Flow

```
┌─────────────────────────────────────────────────────────────────┐
│                      Security Layers                            │
└─────────────────────────────────────────────────────────────────┘

1. Frontend Guard Layer
   ├─ AuthGuard: Checks if user is authenticated
   ├─ AdminGuard: Checks if user has Admin role
   └─ AuthInterceptor: Adds JWT to all HTTP requests

2. Backend Authentication Middleware
   ├─ JWT Validation
   │  ├─ Token signature verification
   │  ├─ Token expiration check
   │  ├─ Issuer and Audience validation
   │  └─ Extract user claims (Id, Role, Username)
   └─ Authorization
      ├─ [Authorize] attribute on controllers
      └─ [Authorize(Roles = "Admin")] for admin-only endpoints

3. Data Layer Security
   ├─ Password Hashing: BCrypt with automatic salt
   ├─ Parameterized Queries: Entity Framework (prevents SQL injection)
   └─ Row-level Security: Users can only access their own data
```

### JWT Token Structure

```json
{
  "header": {
    "alg": "HS256",
    "typ": "JWT"
  },
  "payload": {
    "nameid": "1",
    "unique_name": "admin",
    "email": "admin@officerequest.com",
    "role": "Admin",
    "nbf": 1234567890,
    "exp": 1234654290,
    "iat": 1234567890,
    "iss": "OfficeRequestAPI",
    "aud": "OfficeRequestClient"
  },
  "signature": "..."
}
```

## 4. Database Entity Relationships

```
┌─────────────────────┐
│       Users         │
│─────────────────────│
│ • Id (PK)          │
│ • Username         │◄────────┐
│ • Email            │         │
│ • PasswordHash     │         │
│ • FullName         │         │
│ • Role             │         │ 1
│ • IsActive         │         │
│ • CreatedAt        │         │
│ • UpdatedAt        │         │
└─────────────────────┘         │
         ▲                      │
         │ 1                    │
         │                      │
         │ N                    │
         │                      │
┌─────────────────────┐         │
│     Requests        │         │
│─────────────────────│         │
│ • Id (PK)          │         │
│ • UserId (FK)      │─────────┘
│ • Title            │
│ • Description      │         ┌─ Created By (UserId)
│ • Category         │         │
│ • Quantity         │         └─ Reviewed By (ReviewedBy)
│ • Status           │
│ • RequestedAt      │
│ • ReviewedAt       │
│ • ReviewedBy (FK)  │─────────┐
│ • ReviewComments   │         │ N
│ • UpdatedAt        │         │
└─────────────────────┘         │
                                │ 1
                                │
                         ┌──────┘
                         │
                         └──────────> Users (as Reviewer)
```

## 5. Component Interaction Flow

### Frontend Component Hierarchy

```
AppComponent (Root)
│
├─ RouterOutlet
   │
   ├─ LoginComponent
   │  │
   │  └─ Uses: AuthService
   │
   ├─ UserDashboardComponent (Protected by AuthGuard)
   │  │
   │  ├─ Uses: AuthService, RequestService
   │  └─ Displays: User's requests
   │
   ├─ AdminDashboardComponent (Protected by AuthGuard + AdminGuard)
   │  │
   │  ├─ Uses: AuthService, RequestService
   │  └─ Displays: All requests with review actions
   │
   └─ RequestFormComponent (Protected by AuthGuard)
      │
      ├─ Uses: RequestService
      └─ Creates: New request
```

## 6. API Request/Response Flow

### Standard Request Pattern

```
Client Request:
┌──────────────────────────────────────┐
│ HTTP Method: GET/POST/PUT/DELETE     │
│ URL: /api/controller/action          │
│ Headers:                             │
│   - Authorization: Bearer {token}    │
│   - Content-Type: application/json   │
│ Body: (for POST/PUT)                 │
│   { "property": "value" }            │
└──────────────────────────────────────┘
             ↓
┌──────────────────────────────────────┐
│      API Processing Pipeline         │
├──────────────────────────────────────┤
│ 1. CORS Middleware                   │
│ 2. Authentication Middleware         │
│ 3. Authorization Check               │
│ 4. Model Validation                  │
│ 5. Controller Action                 │
│ 6. Service Layer                     │
│ 7. Data Access Layer                 │
│ 8. Response Formatting               │
└──────────────────────────────────────┘
             ↓
Server Response:
┌──────────────────────────────────────┐
│ Status Code: 200/201/400/401/404/500│
│ Headers:                             │
│   - Content-Type: application/json   │
│ Body:                                │
│   { "data": {...} }                  │
│   or                                 │
│   { "message": "Error description" } │
└──────────────────────────────────────┘
```

## 7. State Management (Frontend)

```
┌───────────────────────────────────────────────────────────┐
│                   AuthService State                       │
├───────────────────────────────────────────────────────────┤
│                                                           │
│  currentUserSubject: BehaviorSubject<User | null>        │
│       │                                                   │
│       ├─ Stores: Current logged-in user                  │
│       ├─ Source: localStorage (persisted)                │
│       └─ Updates: On login, logout, token refresh        │
│                                                           │
│  currentUser: Observable<User | null>                    │
│       │                                                   │
│       └─ Exposed to components for subscription          │
│                                                           │
│  Token Storage: localStorage.getItem('token')            │
│       │                                                   │
│       ├─ Set: On successful login                        │
│       └─ Cleared: On logout or 401 error                 │
│                                                           │
└───────────────────────────────────────────────────────────┘
```

## 8. Error Handling Strategy

```
┌─────────────────────────────────────────────────────────────┐
│                    Error Handling Flow                      │
└─────────────────────────────────────────────────────────────┘

Frontend:
  ├─ HTTP Interceptor catches errors
  ├─ 401 Unauthorized → Logout and redirect to login
  ├─ Other errors → Display user-friendly message
  └─ Log error to console (dev mode)

Backend:
  ├─ Try-Catch in controller actions
  ├─ Model validation errors → 400 Bad Request
  ├─ Authorization failures → 403 Forbidden
  ├─ Not found → 404 Not Found
  ├─ Unhandled exceptions → 500 Internal Server Error
  └─ Return consistent error format:
      {
        "message": "Error description",
        "errors": ["Detail 1", "Detail 2"]
      }
```

## 9. Deployment Architecture

```
Development Environment:
┌──────────────────────────────────────────┐
│ Localhost                                │
├──────────────────────────────────────────┤
│ • Frontend: http://localhost:4200       │
│ • Backend:  http://localhost:5000       │
│ • Database: ./officerequest.db (local)  │
└──────────────────────────────────────────┘

Production Environment (Recommended):
┌──────────────────────────────────────────┐
│ Web Server (IIS/Nginx)                   │
├──────────────────────────────────────────┤
│ • Frontend: Static files (dist/)         │
│   → Served by web server                 │
│                                          │
│ • Backend: ASP.NET Core Kestrel          │
│   → Reverse proxy to web server          │
│                                          │
│ • Database: SQLite (or migrate to SQL   │
│   Server/PostgreSQL for production)      │
└──────────────────────────────────────────┘
```

## 10. Performance Considerations

### Backend Optimizations
- Entity Framework query optimization with `.Include()`
- Async/await for all I/O operations
- JWT token caching in memory
- Database indexes on frequently queried columns

### Frontend Optimizations
- Lazy loading of routes (can be implemented)
- OnPush change detection strategy (can be implemented)
- RxJS operators for efficient data handling
- HTTP response caching (can be implemented)

### Database Optimizations
- Indexes on UserId, Status, RequestedAt
- Unique constraints on Username, Email
- Foreign key relationships for referential integrity
- Cascading deletes for related records

## 11. Scalability Path

For future scaling considerations:

1. **Database Migration**
   - SQLite → PostgreSQL/SQL Server/MySQL
   - Add connection pooling
   - Implement read replicas

2. **Caching Layer**
   - Add Redis for token/session caching
   - Cache frequently accessed data

3. **Load Balancing**
   - Multiple API instances behind load balancer
   - Sticky sessions or distributed session state

4. **Microservices**
   - Split into Auth Service + Request Service
   - Message queue for async operations

5. **CDN Integration**
   - Serve static Angular files via CDN
   - Reduce server load
