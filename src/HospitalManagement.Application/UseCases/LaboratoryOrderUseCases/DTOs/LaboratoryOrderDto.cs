namespace HospitalManagement.Application.UseCases.LaboratoryOrderUseCases.DTOs;

public sealed record LaboratoryOrderDto(Guid Id, string Code, string Name, string? Description);
