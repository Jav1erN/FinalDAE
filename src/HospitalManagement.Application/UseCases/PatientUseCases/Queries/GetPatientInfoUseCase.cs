using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.PatientUseCases.Queries;

public sealed record GetPatientInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetPatientInfoQueryHandler : IRequestHandler<GetPatientInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetPatientInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Pacientes", "Registro y mantenimiento de datos personales, contacto e identificacion.", "CRUD basico y busqueda por documento."));
    }
}
