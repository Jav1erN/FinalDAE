namespace HospitalManagement.Application.UseCases.EmployeeUseCases.DTOs;

public sealed record EmployeeDto(Guid Id, string Code, string Name, string? Description);
