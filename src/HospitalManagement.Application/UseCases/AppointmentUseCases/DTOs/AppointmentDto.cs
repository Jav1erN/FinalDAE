namespace HospitalManagement.Application.UseCases.AppointmentUseCases.DTOs;

public sealed record AppointmentDto(Guid Id, string Code, string Name, string? Description);
