namespace HospitalManagement.Application.UseCases.MedicalRecordUseCases.DTOs;

public sealed record MedicalRecordDto(Guid Id, string Code, string Name, string? Description);
