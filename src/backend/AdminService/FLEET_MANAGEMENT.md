# Fleet Management Implementation - Admin Service

## Overview
This document describes the Fleet Management System implementation in the Admin Service, which enables:
- Admin users to manage drivers and assign them to shipments
- Customers to view their assigned delivery agent and contact details
- Automated notifications when a driver is assigned

## Features Implemented

### 1. Driver Management
- **Create Driver**: Admins can add new drivers with the following details:
  - Name
  - Phone Number
  - Vehicle Number
  - Vehicle Type (Car, Van, Bike, etc.)
  - Status (Available / Busy / Offline)

- **Update Driver**: Modify driver information
- **Delete Driver**: Remove drivers from the system
- **List Drivers**: View all available drivers
- **Get Driver Details**: Retrieve specific driver information

### 2. Driver Assignment to Shipments
- **Manual Assignment**: Admin users can assign drivers to shipments via the API
- **Automatic Status Update**: When a driver is assigned, their status automatically changes to "Busy"
- **Single Assignment**: Only one driver can be actively assigned to a shipment at a time
- **Unassign**: Admins can unassign drivers, updating their status back to "Available"

### 3. Customer View
- **View Assigned Driver**: Customers can retrieve their delivery agent's information
- **Contact Details**: Customers get access to:
  - Driver's Name
  - Phone Number
  - Vehicle Number
  - Vehicle Type
  - Assignment Time

### 4. Notification System
- **Automatic Notifications**: When a driver is assigned to a shipment, the customer receives a notification:
  - Message Format: "Your delivery agent [DriverName] is assigned. Contact: [PhoneNumber]"
  - Notification Type: DriverAssignment
  - Sent to: ShipmentService → NotificationService

## API Endpoints

### Admin Endpoints (Requires Admin Role)

#### 1. Create Driver
```http
POST /api/driver
Authorization: Bearer {token}
Content-Type: application/json

{
  "name": "Rahul Kumar",
  "phoneNumber": "9876543210",
  "vehicleNumber": "MH01AB1234",
  "vehicleType": "Bike",
  "status": "Available"
}

Response:
{
  "driverId": "650e8400-e29b-41d4-a716-446655440001",
  "name": "Rahul Kumar",
  "phoneNumber": "9876543210",
  "vehicleNumber": "MH01AB1234",
  "vehicleType": "Bike",
  "status": "Available"
}
```

#### 2. Get All Drivers
```http
GET /api/driver
Authorization: Bearer {token}
```

#### 3. Get Driver by ID
```http
GET /api/driver/{driverId}
Authorization: Bearer {token}
```

#### 4. Update Driver
```http
PUT /api/driver/{driverId}
Authorization: Bearer {token}
Content-Type: application/json

{
  "driverId": "650e8400-e29b-41d4-a716-446655440001",
  "name": "Rahul Kumar",
  "phoneNumber": "9876543210",
  "vehicleNumber": "MH01AB1234",
  "vehicleType": "Bike",
  "status": "Available"
}
```

#### 5. Delete Driver
```http
DELETE /api/driver/{driverId}
Authorization: Bearer {token}
```

#### 6. Assign Driver to Shipment
```http
POST /api/driver/assign
Authorization: Bearer {token}
Content-Type: application/json

{
  "shipmentId": "550e8400-e29b-41d4-a716-446655440000",
  "driverId": "650e8400-e29b-41d4-a716-446655440001"
}

Response:
{
  "id": "750e8400-e29b-41d4-a716-446655440002",
  "shipmentId": "550e8400-e29b-41d4-a716-446655440000",
  "driverId": "650e8400-e29b-41d4-a716-446655440001",
  "assignedAtUtc": "2024-04-27T10:30:00Z",
  "status": "Active"
}
```

#### 7. Unassign Driver from Shipment
```http
DELETE /api/driver/unassign/{shipmentId}
Authorization: Bearer {token}
```

### Public Endpoints (Customer View)

#### Get Assigned Driver for Shipment
```http
GET /api/driver/shipment/{shipmentId}
Content-Type: application/json

Response:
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

## Database Schema

### Driver Entity
```sql
CREATE TABLE Drivers (
  DriverId UNIQUEIDENTIFIER PRIMARY KEY,
  Name NVARCHAR(MAX) NOT NULL,
  PhoneNumber NVARCHAR(MAX) NOT NULL,
  VehicleNumber NVARCHAR(MAX) NOT NULL,
  VehicleType NVARCHAR(MAX) NOT NULL,
  Status NVARCHAR(MAX) NOT NULL DEFAULT 'Available'
)
```

### ShipmentDriver Entity
```sql
CREATE TABLE ShipmentDrivers (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  ShipmentId UNIQUEIDENTIFIER NOT NULL,
  DriverId UNIQUEIDENTIFIER NOT NULL,
  AssignedAtUtc DATETIME2 NOT NULL,
  Status NVARCHAR(MAX) NOT NULL DEFAULT 'Active',
  FOREIGN KEY (DriverId) REFERENCES Drivers(DriverId) ON DELETE RESTRICT,
  INDEX IX_ShipmentDriver_ShipmentId_Status (ShipmentId, Status)
)
```

## Configuration

Add the following to `appsettings.json`:

```json
{
  "Services": {
    "Shipment": "http://localhost:5002",
    "Payment": "http://localhost:5003",
    "Identity": "http://localhost:5001",
    "Notification": "http://localhost:5006"
  },
  "ConnectionStrings": {
    "AdminDb": "Server=localhost;Database=AdminServiceDb;User Id=sa;Password=YourPassword;"
  }
}
```

## Architecture

### Layers

1. **API Layer** (DriverController)
   - Handles HTTP requests
   - Enforces authorization
   - Routes to services

2. **Application Layer**
   - IDriverService: Business logic interface
   - DriverService: Implementation
   - DTOs: Data transfer objects

3. **Infrastructure Layer**
   - AdminDbContext: Entity Framework Core context
   - DriverRepository: Database access
   - ExternalServicesClient: Communication with other services
   - Migrations: Database schema changes

4. **Core Layer**
   - Driver Entity: Domain model
   - ShipmentDriver Entity: Assignment tracking

## Workflow: Driver Assignment with Notifications

```
1. Admin calls POST /api/driver/assign
   ↓
2. DriverService.AssignDriverToShipment()
   ↓
3. Verify driver exists
   ↓
4. Check for existing assignment (if any, cancel it)
   ↓
5. Create new ShipmentDriver record
   ↓
6. Update driver status to "Busy"
   ↓
7. Send notification to customer via NotificationService
   ↓
8. Return assignment confirmation to admin
   ↓
9. Customer receives: "Your delivery agent Rahul is assigned. Contact: 9876543210"
```

## Error Handling

- **NotFoundException**: Thrown when driver or shipment not found
- **Notification Failures**: Don't fail the assignment; logged for debugging
- **Database Errors**: Standard exception handling with appropriate HTTP status codes

## Future Enhancements

1. **Real-time Location Tracking**: Integrate GPS tracking for drivers
2. **Route Optimization**: Automatically assign nearest driver to shipment
3. **Performance Metrics**: Track delivery times and driver ratings
4. **Bulk Assignment**: Assign multiple drivers to multiple shipments
5. **Driver Preferences**: Allow drivers to set availability windows
6. **Customer Feedback**: Post-delivery ratings for drivers

## Dependencies

- Microsoft.EntityFrameworkCore
- Microsoft.AspNetCore.Mvc
- System.Text.Json (for serialization)
- HttpClient (for external service calls)

## Migration Command

To apply database migrations:

```bash
dotnet ef database update --project AdminService.Infrastructure --startup-project AdminService.API
```

## Testing

### Test Scenarios

1. **Create Driver**: POST /api/driver with valid data
2. **Assign Driver**: POST /api/driver/assign with valid shipment and driver IDs
3. **Get Assigned Driver**: GET /api/driver/shipment/{shipmentId}
4. **Unassign Driver**: DELETE /api/driver/unassign/{shipmentId}
5. **Error Cases**: Invalid IDs, unauthorized access, missing drivers

## Security Considerations

- Admin-only endpoints are protected with [Authorize(Roles = "Admin")]
- Customer view endpoint is public but should be secured in production with shipment ownership validation
- JWT token validation on all protected endpoints
- Phone numbers stored in plaintext (consider encryption for production)

## Support

For issues or questions about the Fleet Management system, please refer to the API documentation in Swagger at: `/swagger/index.html`
