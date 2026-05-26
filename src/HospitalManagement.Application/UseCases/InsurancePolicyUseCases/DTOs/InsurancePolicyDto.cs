namespace HospitalManagement.Application.UseCases.InsurancePolicyUseCases.DTOs;

public sealed record InsurancePolicyDto(Guid Id, string Code, string Name, string? Description);
