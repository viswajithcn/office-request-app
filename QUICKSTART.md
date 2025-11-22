# OfficeRequest - Quick Start Guide

## 🚀 Getting Started in 5 Minutes

This guide will help you get the OfficeRequest application up and running quickly.

## Prerequisites Check

Before starting, make sure you have:

- [ ] .NET SDK 8.0 or later installed
- [ ] Node.js 18+ and npm installed
- [ ] A code editor (VS Code recommended)
- [ ] PowerShell or Command Prompt

### Quick Prerequisites Verification

```powershell
# Check .NET version
dotnet --version
# Expected: 8.0.x or higher

# Check Node.js version
node --version
# Expected: v18.x.x or higher

# Check npm version
npm --version
# Expected: 9.x.x or higher
```

## Step 1: Start the Backend (2 minutes)

1. Open PowerShell and navigate to the backend folder:
   ```powershell
   cd "d:\Projects\Training\Demo App 2\Backend\OfficeRequest.API"
   ```

2. Restore dependencies and run:
   ```powershell
   dotnet restore
   dotnet run
   ```

3. Wait for the message:
   ```
   Now listening on: http://localhost:5000
   ```

4. **Test the API**: Open browser to http://localhost:5000/swagger
   - You should see the Swagger API documentation page

✅ **Backend is running!**

## Step 2: Start the Frontend (3 minutes)

1. Open a **NEW** PowerShell window and navigate to the frontend folder:
   ```powershell
   cd "d:\Projects\Training\Demo App 2\Frontend\office-request-app"
   ```

2. Install dependencies (first time only):
   ```powershell
   npm install
   ```
   ⏱️ This may take 1-2 minutes

3. Start the development server:
   ```powershell
   npm start
   ```

4. Wait for the message:
   ```
   ** Angular Live Development Server is listening on localhost:4200 **
   ```

5. **Open the application**: http://localhost:4200

✅ **Frontend is running!**

## Step 3: Login and Test (1 minute)

### Login as Regular User

1. Go to http://localhost:4200
2. Enter credentials:
   - **Username**: `john.doe`
   - **Password**: `User@123`
3. Click **Login**
4. You'll see the User Dashboard
5. Click **+ New Request** to create a request

### Login as Administrator

1. Logout (or use an incognito window)
2. Go to http://localhost:4200
3. Enter credentials:
   - **Username**: `admin`
   - **Password**: `Admin@123`
4. Click **Login**
5. You'll see the Admin Dashboard
6. Click **Approve** or **Reject** on pending requests

## 🎉 You're All Set!

The application is now fully functional. Try these features:

### As a User:
- ✅ Create a new office supply request
- ✅ View your request history
- ✅ Check request status (Pending/Approved/Rejected)

### As an Admin:
- ✅ View all user requests
- ✅ Filter by status (All/Pending/Approved/Rejected)
- ✅ Approve requests
- ✅ Reject requests with comments

## 📍 Important URLs

| Service | URL | Description |
|---------|-----|-------------|
| Frontend | http://localhost:4200 | Angular application |
| Backend API | http://localhost:5000 | REST API |
| Swagger UI | http://localhost:5000/swagger | API documentation |

## 🛑 Stopping the Application

### Stop Backend:
- Press `Ctrl + C` in the backend PowerShell window
- Type `Y` and press Enter

### Stop Frontend:
- Press `Ctrl + C` in the frontend PowerShell window
- Type `Y` and press Enter

## 🔄 Restarting

### Restart Backend:
```powershell
cd "d:\Projects\Training\Demo App 2\Backend\OfficeRequest.API"
dotnet run
```

### Restart Frontend:
```powershell
cd "d:\Projects\Training\Demo App 2\Frontend\office-request-app"
npm start
```

## 🐛 Common Issues & Solutions

### Issue: "Port 5000 is already in use"

**Solution:**
```powershell
# Find and kill the process using port 5000
Get-Process -Id (Get-NetTCPConnection -LocalPort 5000).OwningProcess | Stop-Process -Force

# Or change the port in Backend/OfficeRequest.API/Properties/launchSettings.json
```

### Issue: "Port 4200 is already in use"

**Solution:**
```powershell
# Kill the process using port 4200
Get-Process -Id (Get-NetTCPConnection -LocalPort 4200).OwningProcess | Stop-Process -Force

# Or run on a different port
ng serve --port 4201
```

### Issue: "npm install" fails

**Solution:**
```powershell
# Clear npm cache
npm cache clean --force

# Delete node_modules and package-lock.json
Remove-Item -Recurse -Force node_modules
Remove-Item package-lock.json

# Try again
npm install
```

### Issue: Database doesn't exist

**Solution:**
- The database is created automatically on first run
- If issues persist, delete `officerequest.db` and restart the backend
- The database will be recreated with seed data

### Issue: "Cannot connect to API"

**Solutions:**
1. Verify backend is running (check http://localhost:5000/swagger)
2. Check CORS settings in `appsettings.json`
3. Verify API URL in `Frontend/office-request-app/src/environments/environment.ts`

### Issue: Login doesn't work

**Solution:**
1. Check browser console for errors (F12)
2. Verify credentials:
   - Admin: `admin` / `Admin@123`
   - User: `john.doe` / `User@123`
3. Check backend logs in PowerShell window
4. Try clearing browser cache and localStorage

## 📝 Next Steps

After testing the basic functionality:

1. **Read the Full Documentation**: See [README.md](README.md) for detailed features
2. **Explore the API**: Use Swagger UI at http://localhost:5000/swagger
3. **Review the Architecture**: See [ARCHITECTURE.md](ARCHITECTURE.md) for system design
4. **Check the Database Schema**: See [DATABASE_SCHEMA.md](DATABASE_SCHEMA.md)

## 💡 Tips for Development

### Backend Development:
- Use `dotnet watch run` for hot reload
- Check logs in PowerShell window for errors
- Use Swagger UI for API testing

### Frontend Development:
- Changes auto-reload in browser
- Check browser console (F12) for errors
- Use Angular DevTools browser extension

### Database Inspection:
- Use DB Browser for SQLite to view the database
- Database file: `Backend/OfficeRequest.API/officerequest.db`
- Download from: https://sqlitebrowser.org/

## 🔐 Test User Accounts

| Username | Password | Role | Description |
|----------|----------|------|-------------|
| admin | Admin@123 | Admin | Full access, can review requests |
| john.doe | User@123 | User | Regular user, can create requests |

## 📊 Sample Data

The database comes pre-seeded with:
- 2 users (1 admin, 1 regular user)
- 2 sample requests:
  - 1 Pending request (New Monitor)
  - 1 Approved request (Office Chair)

## 🎯 Test Scenarios

### Scenario 1: Create and Approve a Request
1. Login as `john.doe`
2. Create a new request for "Wireless Mouse"
3. Logout
4. Login as `admin`
5. Approve the request
6. Logout
7. Login as `john.doe`
8. Verify the request shows as "Approved"

### Scenario 2: Reject a Request
1. Login as `john.doe`
2. Create a new request for "Standing Desk"
3. Logout
4. Login as `admin`
5. Reject the request with comment "Budget constraints"
6. Logout
7. Login as `john.doe`
8. View the rejection comments

## 🆘 Getting Help

If you encounter issues not covered here:

1. Check the full [README.md](README.md) for detailed troubleshooting
2. Review [ARCHITECTURE.md](ARCHITECTURE.md) for system understanding
3. Check backend logs in PowerShell window
4. Check browser console (F12) for frontend errors
5. Verify all prerequisites are correctly installed

## ✅ Verification Checklist

Before reporting issues, verify:

- [ ] .NET SDK 8.0+ is installed
- [ ] Node.js 18+ is installed
- [ ] Backend is running on port 5000
- [ ] Frontend is running on port 4200
- [ ] No firewall blocking localhost
- [ ] Browser is up to date
- [ ] No other applications using ports 4200 or 5000

---

**Happy coding! 🎉**

For more details, see the complete [README.md](README.md) documentation.
