namespace HospitalManagement.Application.UseCases.PatientUseCases.DTOs;

public sealed record PatientDto(Guid Id, string Code, string Name, string? Description);
