namespace HospitalManagement.Application.UseCases.Shared;

public sealed record ModuleInfoDto(
    string Module,
    string Scope,
    string InitialDelivery);
