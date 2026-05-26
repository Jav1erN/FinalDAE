namespace HospitalManagement.Application.UseCases.BillingInvoiceUseCases.DTOs;

public sealed record BillingInvoiceDto(Guid Id, string Code, string Name, string? Description);
