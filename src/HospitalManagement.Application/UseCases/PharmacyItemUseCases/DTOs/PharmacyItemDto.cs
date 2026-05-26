namespace HospitalManagement.Application.UseCases.PharmacyItemUseCases.DTOs;

public sealed record PharmacyItemDto(Guid Id, string Code, string Name, string? Description);
