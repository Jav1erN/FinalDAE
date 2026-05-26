namespace HospitalManagement.Application.UseCases.ImagingOrderUseCases.DTOs;

public sealed record ImagingOrderDto(Guid Id, string Code, string Name, string? Description);
