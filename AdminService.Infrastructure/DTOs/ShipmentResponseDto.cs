using System;

namespace AdminService.Infrastructure.DTOs;

public class ShipmentResponseDto
{
    public int Id { get; set; }
    public string UserEmail { get; set; }
    public string Status { get; set; }
    public DateTime CreatedDate { get; set; }
    public AddressDto SenderAddress { get; set; }
    public AddressDto ReceiverAddress { get; set; }
    public PackageDto Package { get; set; }
}
