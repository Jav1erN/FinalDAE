namespace HospitalManagement.Application.UseCases.DiagnosisUseCases.DTOs;

public sealed record DiagnosisDto(Guid Id, string Code, string Name, string? Description);
