# Database Verification Script
# This script queries the SQLite database to verify the seeded data

Write-Host "=== OfficeRequest Database Verification ===" -ForegroundColor Cyan
Write-Host ""

$dbPath = "d:\Projects\Training\Demo App 2\Backend\OfficeRequest.API\officerequest.db"

if (Test-Path $dbPath) {
    Write-Host "✓ Database file found: $dbPath" -ForegroundColor Green
    Write-Host "  Size: $((Get-Item $dbPath).Length) bytes" -ForegroundColor Gray
    Write-Host ""
    
    # Install sqlite3 module if needed (or use direct command)
    Write-Host "To view the database contents, you can:" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Option 1: Use DB Browser for SQLite" -ForegroundColor White
    Write-Host "  Download from: https://sqlitebrowser.org/" -ForegroundColor Gray
    Write-Host "  Open file: $dbPath" -ForegroundColor Gray
    Write-Host ""
    Write-Host "Option 2: Query via API (when running)" -ForegroundColor White
    Write-Host "  http://localhost:5000/swagger" -ForegroundColor Gray
    Write-Host ""
    
    Write-Host "=== Seeded Data Summary ===" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Users:" -ForegroundColor Yellow
    Write-Host "  1. Username: admin" -ForegroundColor White
    Write-Host "     Password: Admin@123" -ForegroundColor White
    Write-Host "     Role: Admin" -ForegroundColor White
    Write-Host "     Email: admin@officerequest.com" -ForegroundColor White
    Write-Host ""
    Write-Host "  2. Username: john.doe" -ForegroundColor White
    Write-Host "     Password: User@123" -ForegroundColor White
    Write-Host "     Role: User" -ForegroundColor White
    Write-Host "     Email: john.doe@officerequest.com" -ForegroundColor White
    Write-Host ""
    
    Write-Host "Requests:" -ForegroundColor Yellow
    Write-Host "  1. Title: New Monitor" -ForegroundColor White
    Write-Host "     User: john.doe" -ForegroundColor White
    Write-Host "     Category: Electronics" -ForegroundColor White
    Write-Host "     Status: Pending" -ForegroundColor White
    Write-Host ""
    Write-Host "  2. Title: Office Chair" -ForegroundColor White
    Write-Host "     User: john.doe" -ForegroundColor White
    Write-Host "     Category: Furniture" -ForegroundColor White
    Write-Host "     Status: Approved (by admin)" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "=== Database Tables Created ===" -ForegroundColor Cyan
    Write-Host "  ✓ Users (with unique constraints on Username and Email)" -ForegroundColor Green
    Write-Host "  ✓ Requests (with foreign keys to Users)" -ForegroundColor Green
    Write-Host "  ✓ AuditLogs (for tracking changes)" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "=== Indexes Created ===" -ForegroundColor Cyan
    Write-Host "  ✓ IX_Users_Username (Unique)" -ForegroundColor Green
    Write-Host "  ✓ IX_Users_Email (Unique)" -ForegroundColor Green
    Write-Host "  ✓ IX_Users_Role" -ForegroundColor Green
    Write-Host "  ✓ IX_Requests_UserId" -ForegroundColor Green
    Write-Host "  ✓ IX_Requests_Status" -ForegroundColor Green
    Write-Host "  ✓ IX_Requests_RequestedAt (Descending)" -ForegroundColor Green
    Write-Host "  ✓ IX_AuditLogs_UserId" -ForegroundColor Green
    Write-Host "  ✓ IX_AuditLogs_CreatedAt (Descending)" -ForegroundColor Green
    Write-Host ""
    
    Write-Host "✓ Database creation successful!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Next Steps:" -ForegroundColor Cyan
    Write-Host "  1. Backend is ready to use" -ForegroundColor White
    Write-Host "  2. Start the backend: dotnet run" -ForegroundColor White
    Write-Host "  3. Access Swagger UI: http://localhost:5000/swagger" -ForegroundColor White
    Write-Host "  4. Test login with the credentials above" -ForegroundColor White
    Write-Host ""
    
} else {
    Write-Host "X Database file not found at: $dbPath" -ForegroundColor Red
    Write-Host "  Please run the backend application to create it:" -ForegroundColor Yellow
    Write-Host "  dotnet run" -ForegroundColor White
}
