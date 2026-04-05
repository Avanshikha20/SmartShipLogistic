namespace ShipmentService.Application.DTOs
{
    public class CreateShipmentDto
    {
        public AddressDto SenderAddress { get; set; }
        public AddressDto ReceiverAddress { get; set; }
        public PackageDto Package { get; set; }
    }

    public class AddressDto
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
    }

    public class PackageDto
    {
        public double Weight { get; set; }
        public string Description { get; set; }
    }
}