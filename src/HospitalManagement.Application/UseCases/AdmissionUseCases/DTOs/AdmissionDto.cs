namespace HospitalManagement.Application.UseCases.AdmissionUseCases.DTOs;

public sealed record AdmissionDto(Guid Id, string Code, string Name, string? Description);
