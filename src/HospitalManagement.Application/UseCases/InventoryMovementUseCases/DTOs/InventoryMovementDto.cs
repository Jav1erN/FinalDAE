namespace HospitalManagement.Application.UseCases.InventoryMovementUseCases.DTOs;

public sealed record InventoryMovementDto(Guid Id, string Code, string Name, string? Description);
