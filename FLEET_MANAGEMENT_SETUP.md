# Fleet Management Implementation Setup Guide

## Overview
This guide provides step-by-step instructions to set up and test the Fleet Management System in the Admin Service.

## What Was Implemented

### 1. **Core Models**
   - ✅ `Driver` Entity: Represents a delivery driver with name, phone, vehicle details, and status
   - ✅ `ShipmentDriver` Entity: Tracks driver-shipment assignments with timestamps

### 2. **DTOs (Data Transfer Objects)**
   - ✅ `DriverDto`: For driver management operations
   - ✅ `AssignDriverRequest`: For assignment requests
   - ✅ `DriverAssignmentDto`: For assignment responses
   - ✅ `ShipmentDriverResponseDto`: For customer view with driver details

### 3. **Services**
   - ✅ `IDriverService` & `DriverService`: Business logic for driver management and assignments
   - ✅ `IDriverRepository` & `DriverRepository`: Data access layer
   - ✅ `IExternalServicesClient`: Extended with notification support

### 4. **API Endpoints**
   - ✅ `POST /api/driver` - Create driver
   - ✅ `GET /api/driver` - List all drivers
   - ✅ `GET /api/driver/{id}` - Get driver details
   - ✅ `PUT /api/driver/{id}` - Update driver
   - ✅ `DELETE /api/driver/{id}` - Delete driver
   - ✅ `POST /api/driver/assign` - Assign driver to shipment
   - ✅ `GET /api/driver/shipment/{shipmentId}` - Customer view of driver
   - ✅ `DELETE /api/driver/unassign/{shipmentId}` - Unassign driver

### 5. **Features**
   - ✅ Manual driver assignment by admins
   - ✅ Automatic driver status management (Available → Busy → Available)
   - ✅ Customer notification on driver assignment
   - ✅ Public endpoint for customers to view assigned driver
   - ✅ Database indexes for performance optimization

## Setup Instructions

### Step 1: Update Configuration

Add the following to `appsettings.json` in AdminService.API:

```json
{
  "ConnectionStrings": {
    "AdminDb": "Server=YOUR_SERVER;Database=AdminServiceDb;User Id=sa;Password=YOUR_PASSWORD;"
  },
  "Services": {
    "Shipment": "http://localhost:5002",
    "Payment": "http://localhost:5003",
    "Identity": "http://localhost:5001",
    "Notification": "http://localhost:5006"
  },
  "Jwt": {
    "Key": "your-secret-key-here-minimum-32-characters",
    "Issuer": "your-issuer",
    "Audience": "your-audience"
  }
}
```

### Step 2: Run Database Migrations

```bash
# Navigate to the AdminService.API directory
cd src/backend/AdminService/AdminService.API

# Apply migrations
dotnet ef database update -p ../AdminService.Infrastructure -s .

# Or run the SQL migration script directly:
# Execute the file: src/backend/AdminService/AdminService.Infrastructure/Migrations/FleetManagementMigration.sql
```

### Step 3: Build and Run

```bash
# Build the solution
dotnet build

# Run AdminService
dotnet run --project src/backend/AdminService/AdminService.API/AdminService.API.csproj
```

The service should start at `http://localhost:5007`

### Step 4: Access Swagger Documentation

Navigate to: `http://localhost:5007/swagger`

You'll see all the Fleet Management endpoints documented.

## Testing the Implementation

### Prerequisites
- Valid JWT admin token from IdentityService
- A shipment ID from ShipmentService
- NotificationService running for notifications

### Test Flow

#### 1. Create a Driver
```bash
curl -X POST http://localhost:5007/api/driver \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Rahul Kumar",
    "phoneNumber": "9876543210",
    "vehicleNumber": "MH01AB1234",
    "vehicleType": "Bike",
    "status": "Available"
  }'
```

Response (note the DriverId):
```json
{
  "driverId": "650e8400-e29b-41d4-a716-446655440001",
  "name": "Rahul Kumar",
  "phoneNumber": "9876543210",
  "vehicleNumber": "MH01AB1234",
  "vehicleType": "Bike",
  "status": "Available"
}
```

#### 2. Assign Driver to Shipment
```bash
curl -X POST http://localhost:5007/api/driver/assign \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "shipmentId": "550e8400-e29b-41d4-a716-446655440000",
    "driverId": "650e8400-e29b-41d4-a716-446655440001"
  }'
```

Expected Response:
```json
{
  "id": "750e8400-e29b-41d4-a716-446655440002",
  "shipmentId": "550e8400-e29b-41d4-a716-446655440000",
  "driverId": "650e8400-e29b-41d4-a716-446655440001",
  "assignedAtUtc": "2024-04-27T10:30:00Z",
  "status": "Active"
}
```

**Behind the scenes:**
- Driver status changed to "Busy"
- ShipmentDriver record created
- Notification sent to customer: "Your delivery agent Rahul Kumar is assigned. Contact: 9876543210"

#### 3. Customer Views Assigned Driver
```bash
curl -X GET http://localhost:5007/api/driver/shipment/550e8400-e29b-41d4-a716-446655440000
```

Response (customer gets all driver details):
```json
{
  "shipmentId": "550e8400-e29b-41d4-a716-446655440000",
  "driverId": "650e8400-e29b-41d4-a716-446655440001",
  "driverName": "Rahul Kumar",
  "phoneNumber": "9876543210",
  "vehicleNumber": "MH01AB1234",
  "vehicleType": "Bike",
  "status": "Busy",
  "assignedAtUtc": "2024-04-27T10:30:00Z"
}
```

#### 4. Unassign Driver
```bash
curl -X DELETE http://localhost:5007/api/driver/unassign/550e8400-e29b-41d4-a716-446655440000 \
  -H "Authorization: Bearer YOUR_ADMIN_TOKEN"
```

Expected Response: `204 No Content`

**Behind the scenes:**
- Assignment marked as "Cancelled"
- Driver status changed back to "Available"

## Integration with Other Services

### Notification Service Integration

When a driver is assigned:

1. **AdminService** calls:
```
POST http://localhost:5006/notifications/shipment
{
  "shipmentId": "...",
  "message": "Your delivery agent Rahul is assigned. Contact: 9876543210",
  "type": "DriverAssignment"
}
```

2. **NotificationService** processes and sends the message to the customer

### ShipmentService Integration

The ShipmentService can:
- Display driver information in shipment details using the public endpoint
- Show "Your delivery agent [Name] - [Phone]" to customers
- Track driver assignments in shipment history

## File Structure

```
AdminService/
├── AdminService.API/
│   ├── Controllers/
│   │   └── DriverController.cs (NEW ENDPOINTS)
│   ├── Program.cs (UPDATED - Added registrations)
│   └── fleet-management.http (NEW - Test file)
├── AdminService.Application/
│   ├── DTOs/
│   │   ├── AssignmentDtos.cs (NEW)
│   │   └── DriverDto.cs (EXISTING)
│   ├── Interfaces/
│   │   ├── IDriverService.cs (UPDATED)
│   │   ├── IDriverRepository.cs (NEW)
│   │   └── IExternalServicesClient.cs (UPDATED)
│   └── Services/
│       └── DriverService.cs (UPDATED)
├── AdminService.Core/
│   └── Entities/
│       ├── Driver.cs (EXISTING)
│       └── ShipmentDriver.cs (NEW)
├── AdminService.Infrastructure/
│   ├── Data/
│   │   └── AdminDbContext.cs (UPDATED)
│   ├── ExternalClients/
│   │   └── ExternalServicesClient.cs (UPDATED)
│   ├── Repositories/
│   │   └── DriverRepository.cs (NEW)
│   └── Migrations/
│       └── FleetManagementMigration.sql (NEW)
└── FLEET_MANAGEMENT.md (NEW - Documentation)
```

## Verification Checklist

- [ ] Database migrations applied successfully
- [ ] AdminService builds without errors
- [ ] Swagger documentation loads at /swagger
- [ ] Can create a driver via API
- [ ] Can assign driver to shipment
- [ ] Driver status changes to "Busy"
- [ ] Notification is sent (check logs)
- [ ] Customer can view driver details
- [ ] Can unassign driver
- [ ] Driver status returns to "Available"

## Troubleshooting

### Migration Fails
**Error**: "Table 'Drivers' already exists"
- The table may already exist from previous implementation
- You can either:
  1. Drop and recreate: `dotnet ef database drop` then `dotnet ef database update`
  2. Run the manual SQL migration only for new tables

### Notification Not Sent
**Check**:
1. Is NotificationService running on port 5006?
2. Is the endpoint `/notifications/shipment` available?
3. Check logs in DriverService - it won't fail the assignment if notification fails

### Driver Not Found Error
**Check**:
1. Verify the DriverId exists in the database
2. Ensure you're using the DriverId (UUID), not the name
3. Check authorization - use valid admin token

### Unauthorized 401 Response
**Check**:
1. Include the Authorization header: `Authorization: Bearer {token}`
2. Token must be from IdentityService with "Admin" role
3. Token must not be expired

## Performance Optimization

### Indexes Created
- `IX_ShipmentDriver_ShipmentId_Status`: Optimizes lookups when finding active assignments

### Query Optimization
- Uses `.FindAsync()` for primary key lookups
- Uses `.FirstOrDefaultAsync()` with specific conditions
- Includes related data only when needed

## Security Considerations

- ✅ Admin-only endpoints protected with `[Authorize(Roles = "Admin")]`
- ✅ Customer view endpoint is public (intentional for customer access)
- ✅ JWT validation on all protected endpoints
- ⚠️ Phone numbers stored in plain text (consider encryption for production)
- ⚠️ Add shipment ownership validation for production security

## Future Enhancements

1. **Real-time Updates**: Add SignalR for live driver location updates
2. **Smart Assignment**: Auto-assign nearest available driver
3. **Performance Metrics**: Track on-time delivery rates per driver
4. **Rating System**: Customers rate drivers after delivery
5. **Route Optimization**: Suggest optimal routes based on assignments
6. **Bulk Operations**: Assign multiple drivers in one request
7. **Driver Schedule**: Allow drivers to set working hours
8. **Encryption**: Encrypt sensitive driver information

## Support & Documentation

- **Swagger UI**: `http://localhost:5007/swagger` - Interactive API docs
- **API Documentation**: See `FLEET_MANAGEMENT.md` for detailed API specs
- **HTTP Tests**: Use `fleet-management.http` file in your REST client (VS Code, Postman, etc.)

## Quick Reference Commands

```bash
# Build solution
dotnet build

# Run AdminService
dotnet run --project src/backend/AdminService/AdminService.API

# Create migration
dotnet ef migrations add "AddFleetManagement" -p AdminService.Infrastructure -s AdminService.API

# Apply migration
dotnet ef database update -p AdminService.Infrastructure -s AdminService.API

# Remove last migration
dotnet ef migrations remove -p AdminService.Infrastructure -s AdminService.API

# View migration script
dotnet ef migrations script -p AdminService.Infrastructure -s AdminService.API
```

---

**Implementation Date**: April 27, 2024  
**Status**: ✅ Complete  
**Ready for**: Testing and Integration
