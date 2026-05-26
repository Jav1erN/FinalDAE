using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.SurgeryUseCases.Queries;

public sealed record GetSurgeryInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetSurgeryInfoQueryHandler : IRequestHandler<GetSurgeryInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetSurgeryInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Cirugias", "Programacion de procedimientos y medico responsable.", "CRUD basico y agenda quirurgica."));
    }
}
