using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.DoctorUseCases.Queries;

public sealed record GetDoctorInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetDoctorInfoQueryHandler : IRequestHandler<GetDoctorInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetDoctorInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Medicos", "Asignacion de medicos a empleados y especialidades.", "CRUD basico y consulta por especialidad."));
    }
}
