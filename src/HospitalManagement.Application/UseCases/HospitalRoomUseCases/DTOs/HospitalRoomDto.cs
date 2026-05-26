namespace HospitalManagement.Application.UseCases.HospitalRoomUseCases.DTOs;

public sealed record HospitalRoomDto(Guid Id, string Code, string Name, string? Description);
