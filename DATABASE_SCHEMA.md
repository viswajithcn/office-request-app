# OfficeRequest Database Schema (SQLite)

## Tables

### 1. Users
Stores user information and credentials.

```sql
CREATE TABLE Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Role VARCHAR(20) NOT NULL, -- 'Admin' or 'User'
    IsActive BOOLEAN NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX IX_Users_Username ON Users(Username);
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_Role ON Users(Role);
```

### 2. Requests
Stores office supply requests.

```sql
CREATE TABLE Requests (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    Title VARCHAR(200) NOT NULL,
    Description TEXT,
    Category VARCHAR(50), -- 'Electronics', 'Furniture', 'Stationery', 'Other'
    Quantity INTEGER NOT NULL DEFAULT 1,
    Status VARCHAR(20) NOT NULL DEFAULT 'Pending', -- 'Pending', 'Approved', 'Rejected'
    RequestedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ReviewedAt DATETIME,
    ReviewedBy INTEGER, -- UserId of admin who reviewed
    ReviewComments TEXT,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (ReviewedBy) REFERENCES Users(Id) ON DELETE SET NULL
);

CREATE INDEX IX_Requests_UserId ON Requests(UserId);
CREATE INDEX IX_Requests_Status ON Requests(Status);
CREATE INDEX IX_Requests_RequestedAt ON Requests(RequestedAt DESC);
```

### 3. AuditLogs (Optional - for tracking changes)
Stores audit trail of important actions.

```sql
CREATE TABLE AuditLogs (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER,
    Action VARCHAR(100) NOT NULL,
    EntityType VARCHAR(50) NOT NULL, -- 'Request', 'User'
    EntityId INTEGER NOT NULL,
    Details TEXT,
    IpAddress VARCHAR(45),
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE SET NULL
);

CREATE INDEX IX_AuditLogs_UserId ON AuditLogs(UserId);
CREATE INDEX IX_AuditLogs_CreatedAt ON AuditLogs(CreatedAt DESC);
CREATE INDEX IX_AuditLogs_EntityType_EntityId ON AuditLogs(EntityType, EntityId);
```

## Relationships

- **Users → Requests**: One-to-Many (One user can create many requests)
- **Users → Requests**: One-to-Many (One admin can review many requests via ReviewedBy)
- **Users → AuditLogs**: One-to-Many (One user can have many audit log entries)

## Seed Data

### Default Users

```sql
-- Admin User
-- Username: admin, Password: Admin@123
INSERT INTO Users (Username, Email, PasswordHash, FullName, Role, IsActive) 
VALUES ('admin', 'admin@officerequest.com', '[HASHED_PASSWORD]', 'System Administrator', 'Admin', 1);

-- Regular User
-- Username: john.doe, Password: User@123
INSERT INTO Users (Username, Email, PasswordHash, FullName, Role, IsActive) 
VALUES ('john.doe', 'john.doe@officerequest.com', '[HASHED_PASSWORD]', 'John Doe', 'User', 1);
```

## Enumerations

### UserRole
- Admin
- User

### RequestStatus
- Pending
- Approved
- Rejected

### RequestCategory
- Electronics
- Furniture
- Stationery
- Other
