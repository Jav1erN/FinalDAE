using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.DischargeUseCases.Queries;

public sealed record GetDischargeInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetDischargeInfoQueryHandler : IRequestHandler<GetDischargeInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetDischargeInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Altas medicas", "Cierre de admisiones con resumen clinico.", "CRUD basico vinculado a admision."));
    }
}
