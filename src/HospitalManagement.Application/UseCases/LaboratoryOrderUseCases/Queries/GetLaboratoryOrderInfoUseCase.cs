using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.LaboratoryOrderUseCases.Queries;

public sealed record GetLaboratoryOrderInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetLaboratoryOrderInfoQueryHandler : IRequestHandler<GetLaboratoryOrderInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetLaboratoryOrderInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Ordenes de laboratorio", "Solicitud y seguimiento de examenes.", "CRUD basico y cambio de estado."));
    }
}
