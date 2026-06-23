namespace EquipmentMaintenanceApi.Api.Models;

public enum MaintenanceRequestStatus
{
    New,
    InProgress,
    OnHold,
    Completed,
    Cancelled
}

public enum MaintenanceRequestPriority
{
    Low,
    Normal,
    High,
    Critical
}

public class MaintenanceRequest
{
    public int Id { get; set; }
    public int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public MaintenanceRequestStatus Status { get; set; } = MaintenanceRequestStatus.New;
    public MaintenanceRequestPriority Priority { get; set; } = MaintenanceRequestPriority.Normal;

    public string? AssignedTo { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
}
