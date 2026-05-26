namespace HospitalManagement.Application.UseCases.PaymentUseCases.DTOs;

public sealed record PaymentDto(Guid Id, string Code, string Name, string? Description);
