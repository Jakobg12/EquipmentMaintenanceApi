using EquipmentMaintenanceApi.Api.Models;

namespace EquipmentMaintenanceApi.Api.DTOs;

public record CreateMaintenanceRequestDto(
    int EquipmentId,
    string Title,
    string Description,
    MaintenanceRequestPriority Priority);

public record UpdateMaintenanceRequestStatusDto(
    MaintenanceRequestStatus Status,
    string? AssignedTo);

public record MaintenanceRequestResponseDto(
    int Id,
    int EquipmentId,
    string EquipmentName,
    string Title,
    string Description,
    MaintenanceRequestStatus Status,
    MaintenanceRequestPriority Priority,
    string? AssignedTo,
    DateTime CreatedAt,
    DateTime? ResolvedAt);
