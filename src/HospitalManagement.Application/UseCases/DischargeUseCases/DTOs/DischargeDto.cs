namespace HospitalManagement.Application.UseCases.DischargeUseCases.DTOs;

public sealed record DischargeDto(Guid Id, string Code, string Name, string? Description);
