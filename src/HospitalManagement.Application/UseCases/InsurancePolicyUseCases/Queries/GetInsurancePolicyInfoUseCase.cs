using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.InsurancePolicyUseCases.Queries;

public sealed record GetInsurancePolicyInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetInsurancePolicyInfoQueryHandler : IRequestHandler<GetInsurancePolicyInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetInsurancePolicyInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Seguros", "Polizas, proveedor y vigencia del paciente.", "CRUD basico y validacion de vigencia."));
    }
}
