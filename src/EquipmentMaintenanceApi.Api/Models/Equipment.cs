namespace EquipmentMaintenanceApi.Api.Models;

public class Equipment
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string InventoryNumber { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime CommissionedAt { get; set; }

    public List<MaintenanceRequest> MaintenanceRequests { get; set; } = new();
}
