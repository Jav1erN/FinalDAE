namespace HospitalManagement.Application.UseCases.DoctorUseCases.DTOs;

public sealed record DoctorDto(Guid Id, string Code, string Name, string? Description);
