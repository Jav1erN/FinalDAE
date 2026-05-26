namespace HospitalManagement.Application.UseCases.LaboratoryResultUseCases.DTOs;

public sealed record LaboratoryResultDto(Guid Id, string Code, string Name, string? Description);
