namespace HospitalManagement.Application.UseCases.PrescriptionUseCases.DTOs;

public sealed record PrescriptionDto(Guid Id, string Code, string Name, string? Description);
