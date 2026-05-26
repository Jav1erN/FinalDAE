namespace HospitalManagement.Application.UseCases.MedicalSpecialtyUseCases.DTOs;

public sealed record MedicalSpecialtyDto(Guid Id, string Code, string Name, string? Description);
