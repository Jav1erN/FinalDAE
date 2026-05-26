using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.MedicalRecordUseCases.Queries;

public sealed record GetMedicalRecordInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetMedicalRecordInfoQueryHandler : IRequestHandler<GetMedicalRecordInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetMedicalRecordInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Historias clinicas", "Registro del encuentro medico y notas clinicas.", "CRUD basico asociado a paciente y medico."));
    }
}
