namespace ChatAssistantService.API.Models;

public sealed record ChatMessageRequest(string Message);

public sealed record ChatMessageResponse(
    string Response,
    List<ShipmentSummary>? Shipments = null,
    ShipmentDetail? ShipmentDetail = null,
    string? Intent = null
);

public sealed record ShipmentSummary(
    Guid Id,
    string Status,
    string From,
    string To,
    DateTime CreatedAt
);

public sealed record ShipmentDetail(
    Guid Id,
    string Status,
    SenderInfo Sender,
    ReceiverInfo Receiver,
    PackageInfo Package,
    DateTime CreatedAt,
    string? TrackingInfo = null
);

public sealed record SenderInfo(string Name, string Address, string Phone);
public sealed record ReceiverInfo(string Name, string Address, string Phone);
public sealed record PackageInfo(decimal Weight, string Dimensions, string Description);

public sealed record OllamaRequest(
    string Model,
    string Prompt,
    bool Stream = false
);

public sealed record OllamaResponse(string Response);
