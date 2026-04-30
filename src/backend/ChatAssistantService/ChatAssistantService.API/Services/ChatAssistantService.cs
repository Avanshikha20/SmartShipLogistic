using ChatAssistantService.API.Models;
using Shared.Models;

namespace ChatAssistantService.API.Services;

public class ChatAssistantService : IChatAssistantService
{
    private readonly IOllamaService _ollamaService;
    private readonly IShipmentDataService _shipmentDataService;
    private readonly ILogger<ChatAssistantService> _logger;

    public ChatAssistantService(
        IOllamaService ollamaService,
        IShipmentDataService shipmentDataService,
        ILogger<ChatAssistantService> logger)
    {
        _ollamaService = ollamaService;
        _shipmentDataService = shipmentDataService;
        _logger = logger;
    }

    public async Task<ChatMessageResponse> ProcessMessageAsync(string userId, string message, CancellationToken cancellationToken)
    {
        var intent = DetectIntent(message);
        _logger.LogInformation("Detected intent: {Intent} for message: {Message}", intent, message);

        return intent switch
        {
            "list_orders" => await HandleListOrdersAsync(userId, message, cancellationToken),
            "order_status" => await HandleOrderStatusAsync(userId, message, cancellationToken),
            "track_order" => await HandleTrackOrderAsync(userId, message, cancellationToken),
            "order_detail" => await HandleOrderDetailAsync(userId, message, cancellationToken),
            _ => await HandleGeneralQuestionAsync(message, cancellationToken)
        };
    }

    public async Task<List<ShipmentSummary>> GetUserShipmentsAsync(string userId, CancellationToken cancellationToken)
    {
        var shipments = await _shipmentDataService.GetUserShipmentsAsync(userId, cancellationToken);
        return shipments.Select(MapToSummary).ToList();
    }

    // ── Intent Detection ─────────────────────────────────────────────────────

    private static string DetectIntent(string message)
    {
        var lower = message.ToLowerInvariant();

        // List orders intent
        if (ContainsAny(lower, "my orders", "all orders", "show orders", "list orders",
                        "my shipments", "all shipments", "show shipments", "list shipments",
                        "what orders", "what shipments", "view orders", "see orders"))
            return "list_orders";

        // Order status intent
        if (ContainsAny(lower, "status of", "what is the status", "order status",
                        "shipment status", "where is my", "what happened to"))
            return "order_status";

        // Track order intent
        if (ContainsAny(lower, "track", "tracking", "location of", "where is",
                        "delivery status", "out for delivery", "in transit"))
            return "track_order";

        // Order detail intent — user mentions a specific ID
        if (ContainsGuid(message))
            return "order_detail";

        return "general";
    }

    private static bool ContainsAny(string text, params string[] keywords)
        => keywords.Any(k => text.Contains(k, StringComparison.OrdinalIgnoreCase));

    private static bool ContainsGuid(string text)
    {
        var parts = text.Split(' ', '-');
        return parts.Any(p => Guid.TryParse(p, out _));
    }

    private static Guid? ExtractGuid(string text)
    {
        var parts = text.Split(new[] { ' ', '\t', '\n', ',' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var part in parts)
        {
            if (Guid.TryParse(part, out var guid))
                return guid;
        }
        return null;
    }

    // ── Intent Handlers ──────────────────────────────────────────────────────

    private async Task<ChatMessageResponse> HandleListOrdersAsync(string userId, string message, CancellationToken cancellationToken)
    {
        var shipments = await _shipmentDataService.GetUserShipmentsAsync(userId, cancellationToken);

        if (!shipments.Any())
        {
            var emptyResponse = await _ollamaService.GenerateResponseAsync(
                BuildPrompt("The user asked to see their orders but they have no shipments yet. " +
                            "Tell them they have no orders and suggest creating one via the 'New Shipment' button."),
                cancellationToken);

            return new ChatMessageResponse(emptyResponse, Intent: "list_orders");
        }

        var summaries = shipments.Select(MapToSummary).ToList();
        var shipmentContext = BuildShipmentListContext(shipments);

        var aiResponse = await _ollamaService.GenerateResponseAsync(
            BuildPrompt($"The user asked to see their orders. Here are their {shipments.Count} shipments:\n{shipmentContext}\n\n" +
                        "Give a brief, friendly summary. Mention the total count and any notable statuses. " +
                        "Tell them they can click on any order card below to see full details."),
            cancellationToken);

        return new ChatMessageResponse(aiResponse, Shipments: summaries, Intent: "list_orders");
    }

    private async Task<ChatMessageResponse> HandleOrderStatusAsync(string userId, string message, CancellationToken cancellationToken)
    {
        var shipmentId = ExtractGuid(message);

        if (shipmentId.HasValue)
        {
            var shipment = await _shipmentDataService.GetShipmentByIdAsync(shipmentId.Value, cancellationToken);
            if (shipment != null)
            {
                var detail = MapToDetail(shipment);
                var aiResponse = await _ollamaService.GenerateResponseAsync(
                    BuildPrompt($"The user asked about the status of shipment {shipmentId}. " +
                                $"Current status: {shipment.Status}. " +
                                $"From: {shipment.Sender.Address} To: {shipment.Receiver.Address}. " +
                                $"Created: {shipment.CreatedAtUtc:MMM dd, yyyy}. " +
                                "Explain the current status in a friendly way and what it means for their delivery."),
                    cancellationToken);

                return new ChatMessageResponse(aiResponse, ShipmentDetail: detail, Intent: "order_status");
            }
        }

        // No specific ID — show all orders with status context
        var shipments = await _shipmentDataService.GetUserShipmentsAsync(userId, cancellationToken);
        if (!shipments.Any())
        {
            var noOrdersResponse = await _ollamaService.GenerateResponseAsync(
                BuildPrompt("The user asked about order status but has no shipments. Suggest creating one."),
                cancellationToken);
            return new ChatMessageResponse(noOrdersResponse, Intent: "order_status");
        }

        var summaries = shipments.Select(MapToSummary).ToList();
        var context = BuildShipmentListContext(shipments);
        var response = await _ollamaService.GenerateResponseAsync(
            BuildPrompt($"The user asked about their order status. Here are all their shipments:\n{context}\n\n" +
                        "Summarize the statuses. If they want a specific order's status, ask them to click on it below."),
            cancellationToken);

        return new ChatMessageResponse(response, Shipments: summaries, Intent: "order_status");
    }

    private async Task<ChatMessageResponse> HandleTrackOrderAsync(string userId, string message, CancellationToken cancellationToken)
    {
        var shipmentId = ExtractGuid(message);

        if (shipmentId.HasValue)
        {
            var shipment = await _shipmentDataService.GetShipmentByIdAsync(shipmentId.Value, cancellationToken);
            if (shipment != null)
            {
                var detail = MapToDetail(shipment);
                var trackingInfo = GetTrackingDescription(shipment.Status);
                var aiResponse = await _ollamaService.GenerateResponseAsync(
                    BuildPrompt($"The user wants to track shipment {shipmentId}. " +
                                $"Status: {shipment.Status}. Tracking info: {trackingInfo}. " +
                                $"From: {shipment.Sender.Address} To: {shipment.Receiver.Address}. " +
                                "Provide a helpful tracking update in a friendly tone."),
                    cancellationToken);

                return new ChatMessageResponse(aiResponse, ShipmentDetail: detail, Intent: "track_order");
            }
        }

        // Show all orders for tracking
        var shipments = await _shipmentDataService.GetUserShipmentsAsync(userId, cancellationToken);
        var summaries = shipments.Select(MapToSummary).ToList();
        var shipmentContext = BuildShipmentListContext(shipments);

        var response = await _ollamaService.GenerateResponseAsync(
            BuildPrompt($"The user wants to track their orders. Here are their shipments:\n{shipmentContext}\n\n" +
                        "Explain the tracking status of each. Tell them to click on a specific order card below for detailed tracking."),
            cancellationToken);

        return new ChatMessageResponse(response, Shipments: summaries, Intent: "track_order");
    }

    private async Task<ChatMessageResponse> HandleOrderDetailAsync(string userId, string message, CancellationToken cancellationToken)
    {
        var shipmentId = ExtractGuid(message);
        if (!shipmentId.HasValue)
            return await HandleGeneralQuestionAsync(message, cancellationToken);

        var shipment = await _shipmentDataService.GetShipmentByIdAsync(shipmentId.Value, cancellationToken);
        if (shipment == null)
        {
            var notFoundResponse = await _ollamaService.GenerateResponseAsync(
                BuildPrompt($"The user asked about shipment {shipmentId} but it was not found. " +
                            "Apologize and suggest they check their order list."),
                cancellationToken);
            return new ChatMessageResponse(notFoundResponse, Intent: "order_detail");
        }

        var detail = MapToDetail(shipment);
        var aiResponse = await _ollamaService.GenerateResponseAsync(
            BuildPrompt($"The user asked about shipment {shipmentId}. " +
                        $"Status: {shipment.Status}. " +
                        $"Sender: {shipment.Sender.Name} at {shipment.Sender.Address}. " +
                        $"Receiver: {shipment.Receiver.Name} at {shipment.Receiver.Address}. " +
                        $"Package: {shipment.Package.WeightKg}kg, {shipment.Package.Description}. " +
                        $"Created: {shipment.CreatedAtUtc:MMM dd, yyyy}. " +
                        "Give a friendly summary of this shipment's details."),
            cancellationToken);

        return new ChatMessageResponse(aiResponse, ShipmentDetail: detail, Intent: "order_detail");
    }

    private async Task<ChatMessageResponse> HandleGeneralQuestionAsync(string message, CancellationToken cancellationToken)
    {
        var prompt = BuildPrompt(
            $"The user asked: \"{message}\"\n\n" +
            "Answer helpfully. You are a SmartShip assistant. You can help with:\n" +
            "- Creating shipments (go to 'New Shipment' in the navigation)\n" +
            "- Tracking orders (use the Tracking page or ask me 'show my orders')\n" +
            "- Understanding shipment statuses: Draft, Booked, Packed, AtHub, PickedUp, OutForDelivery, Delivered\n" +
            "- Payment processing (handled automatically after booking)\n" +
            "- Pickup scheduling (set during shipment creation)\n" +
            "Keep the answer concise and friendly.");

        var response = await _ollamaService.GenerateResponseAsync(prompt, cancellationToken);
        return new ChatMessageResponse(response, Intent: "general");
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static string BuildPrompt(string context)
    {
        return $"""
                You are SmartShip Assistant, a helpful AI for a shipping and logistics platform.
                Be concise, friendly, and professional. Use plain text without markdown formatting.
                
                Context: {context}
                """;
    }

    private static string BuildShipmentListContext(List<ShipmentDto> shipments)
    {
        return string.Join("\n", shipments.Select((s, i) =>
            $"{i + 1}. ID: {s.Id.ToString()[..8]}... | Status: {s.Status} | " +
            $"From: {s.Sender?.Address?.Split(',')[0]} → To: {s.Receiver?.Address?.Split(',')[0]} | " +
            $"Created: {s.CreatedAtUtc:MMM dd, yyyy}"));
    }

    private static string GetTrackingDescription(string status) => status.ToLowerInvariant() switch
    {
        "draft" => "Shipment is saved as a draft and not yet submitted.",
        "booked" => "Shipment has been booked and payment confirmed. Awaiting pickup.",
        "packed" => "Package has been packed and is ready for pickup.",
        "athub" => "Package is at the sorting hub.",
        "pickedup" => "Package has been picked up by the driver.",
        "outfordelivery" => "Package is out for delivery and will arrive soon.",
        "delivered" => "Package has been successfully delivered.",
        _ => $"Current status: {status}"
    };

    private static ShipmentSummary MapToSummary(ShipmentDto s) => new(
        s.Id,
        s.Status ?? "Draft",
        s.Sender?.Address?.Split(',')[0] ?? "Unknown",
        s.Receiver?.Address?.Split(',')[0] ?? "Unknown",
        s.CreatedAtUtc
    );

    private static ShipmentDetail MapToDetail(ShipmentDto s) => new(
        s.Id,
        s.Status ?? "Draft",
        new SenderInfo(s.Sender?.Name ?? "", s.Sender?.Address ?? "", s.Sender?.Phone ?? ""),
        new ReceiverInfo(s.Receiver?.Name ?? "", s.Receiver?.Address ?? "", s.Receiver?.Phone ?? ""),
        new PackageInfo(
            s.Package?.WeightKg ?? 0,
            s.Package != null ? $"{s.Package.LengthCm}x{s.Package.WidthCm}x{s.Package.HeightCm} cm" : "",
            s.Package?.Description ?? ""
        ),
        s.CreatedAtUtc,
        GetTrackingDescription(s.Status ?? "")
    );
}
