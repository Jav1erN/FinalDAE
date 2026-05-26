using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.AdmissionUseCases.Queries;

public sealed record GetAdmissionInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetAdmissionInfoQueryHandler : IRequestHandler<GetAdmissionInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetAdmissionInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Admisiones", "Ingreso hospitalario de pacientes a habitaciones.", "CRUD basico y estado de admision."));
    }
}
