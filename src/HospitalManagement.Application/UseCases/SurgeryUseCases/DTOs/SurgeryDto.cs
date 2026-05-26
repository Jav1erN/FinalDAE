namespace HospitalManagement.Application.UseCases.SurgeryUseCases.DTOs;

public sealed record SurgeryDto(Guid Id, string Code, string Name, string? Description);
