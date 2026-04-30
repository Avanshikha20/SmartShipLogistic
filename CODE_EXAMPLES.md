# Fleet Management - Code Examples & Integration Guide

## Quick Start Examples

### Example 1: Create a Driver (Admin Console)

```csharp
// Using HttpClient directly
var handler = new HttpClientHandler();
var client = new HttpClient(handler);
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);

var createDriverRequest = new DriverDto(
    Guid.Empty,
    "Rahul Kumar",
    "9876543210",
    "MH01AB1234",
    "Bike",
    "Available"
);

var content = JsonSerializer.Serialize(createDriverRequest);
var httpContent = new StringContent(content, Encoding.UTF8, "application/json");

var response = await client.PostAsync(
    "http://localhost:5007/api/driver", 
    httpContent
);

if (response.IsSuccessStatusCode)
{
    var jsonResponse = await response.Content.ReadAsStringAsync();
    var createdDriver = JsonSerializer.Deserialize<DriverDto>(jsonResponse);
    Console.WriteLine($"Driver created with ID: {createdDriver.DriverId}");
}
```

### Example 2: Assign Driver to Shipment

```csharp
// Admin assigns driver to shipment
var assignRequest = new AssignDriverRequest(
    shipmentId: new Guid("550e8400-e29b-41d4-a716-446655440000"),
    driverId: new Guid("650e8400-e29b-41d4-a716-446655440001")
);

var response = await client.PostAsJsonAsync(
    "http://localhost:5007/api/driver/assign",
    assignRequest
);

if (response.IsSuccessStatusCode)
{
    var assignment = await response.Content.ReadAsAsync<DriverAssignmentDto>();
    Console.WriteLine($"Driver assigned at {assignment.AssignedAtUtc}");
}
```

### Example 3: Get Driver Details (Customer View)

```csharp
// Customer retrieves assigned driver info
var shipmentId = new Guid("550e8400-e29b-41d4-a716-446655440000");

var response = await client.GetAsync(
    $"http://localhost:5007/api/driver/shipment/{shipmentId}"
);

if (response.IsSuccessStatusCode)
{
    var driverInfo = await response.Content.ReadAsAsync<ShipmentDriverResponseDto>();
    
    Console.WriteLine($"Delivery Agent: {driverInfo.DriverName}");
    Console.WriteLine($"Contact: {driverInfo.PhoneNumber}");
    Console.WriteLine($"Vehicle: {driverInfo.VehicleNumber} ({driverInfo.VehicleType})");
    Console.WriteLine($"Status: {driverInfo.Status}");
}
```

## Frontend Integration Examples

### React Component: Display Assigned Driver

```javascript
import React, { useState, useEffect } from 'react';

function AssignedDriverDisplay({ shipmentId }) {
  const [driver, setDriver] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const fetchDriver = async () => {
      try {
        const response = await fetch(
          `/api/driver/shipment/${shipmentId}`
        );
        if (response.ok) {
          const data = await response.json();
          setDriver(data);
        } else {
          setError('No driver assigned yet');
        }
      } catch (err) {
        setError('Failed to load driver information');
      } finally {
        setLoading(false);
      }
    };

    fetchDriver();
  }, [shipmentId]);

  if (loading) return <div>Loading...</div>;
  if (error) return <div className="error">{error}</div>;

  return (
    <div className="driver-card">
      <h3>Your Delivery Agent</h3>
      <div className="driver-info">
        <p><strong>Name:</strong> {driver.driverName}</p>
        <p><strong>Contact:</strong> <a href={`tel:${driver.phoneNumber}`}>{driver.phoneNumber}</a></p>
        <p><strong>Vehicle:</strong> {driver.vehicleNumber} ({driver.vehicleType})</p>
        <p><strong>Status:</strong> <span className="badge">{driver.status}</span></p>
        <p><strong>Assigned:</strong> {new Date(driver.assignedAtUtc).toLocaleString()}</p>
      </div>
      <button onClick={() => window.location.href = `tel:${driver.phoneNumber}`}>
        Call Driver
      </button>
    </div>
  );
}

export default AssignedDriverDisplay;
```

### Admin Dashboard: Manage Drivers

```javascript
import React, { useState, useEffect } from 'react';

function DriverManagementDashboard() {
  const [drivers, setDrivers] = useState([]);
  const [selectedDriver, setSelectedDriver] = useState(null);
  const [shipmentId, setShipmentId] = useState('');
  const [assignmentStatus, setAssignmentStatus] = useState('');

  const token = localStorage.getItem('adminToken');

  useEffect(() => {
    fetchDrivers();
  }, []);

  const fetchDrivers = async () => {
    const response = await fetch('/api/driver', {
      headers: { 'Authorization': `Bearer ${token}` }
    });
    const data = await response.json();
    setDrivers(data);
  };

  const handleAssignDriver = async () => {
    if (!selectedDriver || !shipmentId) {
      setAssignmentStatus('Please select a driver and enter shipment ID');
      return;
    }

    try {
      const response = await fetch('/api/driver/assign', {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          shipmentId: shipmentId,
          driverId: selectedDriver.driverId
        })
      });

      if (response.ok) {
        setAssignmentStatus(`✓ Driver ${selectedDriver.name} assigned!`);
        setShipmentId('');
        fetchDrivers(); // Refresh driver list
      } else {
        setAssignmentStatus('Failed to assign driver');
      }
    } catch (error) {
      setAssignmentStatus('Error: ' + error.message);
    }
  };

  return (
    <div className="dashboard">
      <h2>Driver Management</h2>
      
      <div className="driver-list">
        <h3>Available Drivers</h3>
        {drivers.map(driver => (
          <div 
            key={driver.driverId} 
            className={`driver-item ${selectedDriver?.driverId === driver.driverId ? 'selected' : ''}`}
            onClick={() => setSelectedDriver(driver)}
          >
            <div className="driver-name">{driver.name}</div>
            <div className="driver-status">{driver.status}</div>
            <div className="driver-vehicle">{driver.vehicleNumber}</div>
          </div>
        ))}
      </div>

      <div className="assignment-panel">
        <h3>Assign Driver</h3>
        {selectedDriver && (
          <div className="selected-driver">
            <p>Selected: <strong>{selectedDriver.name}</strong></p>
            <p>Vehicle: {selectedDriver.vehicleNumber}</p>
          </div>
        )}
        
        <input 
          type="text" 
          placeholder="Enter Shipment ID"
          value={shipmentId}
          onChange={(e) => setShipmentId(e.target.value)}
        />
        
        <button onClick={handleAssignDriver} disabled={!selectedDriver}>
          Assign Driver
        </button>
        
        {assignmentStatus && (
          <div className="status-message">{assignmentStatus}</div>
        )}
      </div>
    </div>
  );
}

export default DriverManagementDashboard;
```

## Service Integration Examples

### Integrate with ShipmentService

In ShipmentService, when retrieving shipment details:

```csharp
public async Task<ShipmentDto> GetShipmentByIdAsync(Guid id, CancellationToken cancellationToken)
{
    var shipment = await _context.Shipments.FindAsync(id, cancellationToken);
    
    if (shipment == null)
        throw new NotFoundException("Shipment not found");

    // NEW: Fetch driver information from AdminService
    DriverInfoDto driverInfo = null;
    try
    {
        driverInfo = await _adminServiceClient.GetShipmentDriverAsync(shipment.Id, cancellationToken);
    }
    catch
    {
        // Driver not assigned yet, that's okay
    }

    return new ShipmentDto(
        shipment.Id,
        shipment.OwnerId,
        shipment.Status,
        shipment.Sender,
        shipment.Receiver,
        shipment.Package,
        shipment.Pickup,
        shipment.CreatedAtUtc,
        shipment.AssignedHubId,
        driverInfo // Include driver info if assigned
    );
}
```

### Notification Service Integration

When NotificationService receives driver assignment notification:

```csharp
public async Task ProcessDriverAssignmentNotificationAsync(dynamic notificationData)
{
    var shipmentId = notificationData.ShipmentId;
    var message = notificationData.Message; // "Your delivery agent Rahul is assigned. Contact: 9876543210"
    
    // Get customer's email from ShipmentService
    var shipment = await _shipmentService.GetShipmentAsync(shipmentId);
    var customer = await _identityService.GetUserAsync(shipment.OwnerId);
    
    // Send email notification
    await _emailService.SendEmailAsync(
        customer.Email,
        "Delivery Agent Assigned",
        message
    );
    
    // Send SMS notification
    await _smsService.SendSmsAsync(
        customer.Phone,
        message
    );
    
    // Store notification in database
    await _notificationRepository.AddNotificationAsync(new Notification
    {
        UserId = shipment.OwnerId,
        ShipmentId = shipmentId,
        Type = "DriverAssignment",
        Message = message,
        CreatedAt = DateTime.UtcNow
    });
}
```

## Error Handling Patterns

### Handle Assignment Errors

```csharp
try
{
    var assignment = await _driverService.AssignDriverToShipmentAsync(
        new AssignDriverRequest(shipmentId, driverId)
    );
    return Ok(assignment);
}
catch (NotFoundException ex)
{
    return NotFound(new { error = ex.Message });
}
catch (DbUpdateException ex)
{
    return BadRequest(new { error = "Failed to save assignment", details = ex.Message });
}
catch (Exception ex)
{
    _logger.LogError(ex, "Unexpected error during driver assignment");
    return StatusCode(500, new { error = "Internal server error" });
}
```

### Validation Before Assignment

```csharp
public async Task ValidateAssignmentAsync(Guid shipmentId, Guid driverId)
{
    // Check driver exists
    var driver = await _driverRepository.GetByIdAsync(driverId);
    if (driver == null)
        throw new NotFoundException($"Driver {driverId} not found");
    
    // Check driver is available
    if (driver.Status != "Available")
        throw new InvalidOperationException($"Driver is currently {driver.Status}, not available");
    
    // Check shipment exists (via external call)
    var shipment = await _shipmentClient.GetShipmentAsync(shipmentId);
    if (shipment == null)
        throw new NotFoundException($"Shipment {shipmentId} not found");
    
    // Check shipment is in valid state for assignment
    if (shipment.Status != "Confirmed" && shipment.Status != "Pending")
        throw new InvalidOperationException($"Cannot assign driver to {shipment.Status} shipment");
}
```

## Database Query Examples

### Get All Active Assignments

```csharp
var activeAssignments = await _context.ShipmentDrivers
    .Where(sd => sd.Status == "Active")
    .Include(sd => sd.Driver)
    .ToListAsync();
```

### Get Driver's Current Assignment

```csharp
var currentAssignment = await _context.ShipmentDrivers
    .FirstOrDefaultAsync(sd => 
        sd.DriverId == driverId && 
        sd.Status == "Active");
```

### Get Assignments for Shipment

```csharp
var shipmentHistory = await _context.ShipmentDrivers
    .Where(sd => sd.ShipmentId == shipmentId)
    .Include(sd => sd.Driver)
    .OrderByDescending(sd => sd.AssignedAtUtc)
    .ToListAsync();
```

## Testing Scenarios

### Unit Test Example

```csharp
[TestClass]
public class DriverAssignmentTests
{
    private IDriverService _driverService;
    private Mock<AdminDbContext> _mockContext;
    private Mock<IExternalServicesClient> _mockClient;

    [TestInitialize]
    public void Setup()
    {
        _mockContext = new Mock<AdminDbContext>();
        _mockClient = new Mock<IExternalServicesClient>();
        _driverService = new DriverService(_mockContext.Object, _mockClient.Object);
    }

    [TestMethod]
    public async Task AssignDriver_ValidRequest_UpdatesDriverStatus()
    {
        // Arrange
        var driver = new Driver { DriverId = Guid.NewGuid(), Status = "Available" };
        var request = new AssignDriverRequest(Guid.NewGuid(), driver.DriverId);

        _mockContext.Setup(c => c.Drivers.FindAsync(driver.DriverId))
            .ReturnsAsync(driver);

        // Act
        var result = await _driverService.AssignDriverToShipmentAsync(request);

        // Assert
        Assert.AreEqual("Active", result.Status);
        Assert.AreEqual("Busy", driver.Status);
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException))]
    public async Task AssignDriver_DriverNotFound_ThrowsException()
    {
        // Arrange
        var request = new AssignDriverRequest(Guid.NewGuid(), Guid.NewGuid());
        _mockContext.Setup(c => c.Drivers.FindAsync(request.DriverId))
            .ReturnsAsync((Driver)null);

        // Act
        await _driverService.AssignDriverToShipmentAsync(request);
    }
}
```

## Performance Optimization Tips

### 1. Use Projection for Large Lists

```csharp
// Instead of loading full entities
var drivers = await _context.Drivers.ToListAsync();

// Use projection
var driverSummary = await _context.Drivers
    .Select(d => new { d.DriverId, d.Name, d.Status })
    .ToListAsync();
```

### 2. Implement Caching

```csharp
public async Task<List<DriverDto>> GetAllDriversAsync(CancellationToken cancellationToken)
{
    const string cacheKey = "all_drivers";
    
    if (_cache.TryGetValue(cacheKey, out List<DriverDto> drivers))
        return drivers;
    
    drivers = await _driverRepository.GetAllAsync(cancellationToken);
    _cache.Set(cacheKey, drivers, TimeSpan.FromMinutes(5));
    
    return drivers;
}
```

### 3. Add Rate Limiting for Public Endpoint

```csharp
[HttpGet("shipment/{shipmentId:guid}")]
[RateLimit("100:1m")] // 100 requests per minute
public async Task<ActionResult<ShipmentDriverResponseDto>> GetShipmentDriver(...)
{
    // ...
}
```

## Monitoring & Logging

### Log Assignment Events

```csharp
_logger.LogInformation(
    "Driver {DriverId} assigned to shipment {ShipmentId}",
    driverId,
    shipmentId
);

_logger.LogWarning(
    "Previous assignment for shipment {ShipmentId} was cancelled",
    shipmentId
);
```

### Track Metrics

```csharp
_metrics.RecordGauge("drivers.available", availableDriverCount);
_metrics.RecordCounter("assignments.total", 1);
_metrics.RecordTiming("assignment.processing_time", stopwatch.ElapsedMilliseconds);
```

---

These examples should help developers integrate the Fleet Management system into their frontend and backend applications effectively.
