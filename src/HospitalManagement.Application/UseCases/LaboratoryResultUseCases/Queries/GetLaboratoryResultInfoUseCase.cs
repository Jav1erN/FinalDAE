using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.LaboratoryResultUseCases.Queries;

public sealed record GetLaboratoryResultInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetLaboratoryResultInfoQueryHandler : IRequestHandler<GetLaboratoryResultInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetLaboratoryResultInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Resultados de laboratorio", "Carga de resultados y rangos de referencia.", "CRUD basico por orden."));
    }
}
