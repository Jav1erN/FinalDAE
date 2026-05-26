using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.DiagnosisUseCases.Queries;

public sealed record GetDiagnosisInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetDiagnosisInfoQueryHandler : IRequestHandler<GetDiagnosisInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetDiagnosisInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Diagnosticos", "Registro de codigos y descripcion diagnostica por historia.", "CRUD basico por historia clinica."));
    }
}
