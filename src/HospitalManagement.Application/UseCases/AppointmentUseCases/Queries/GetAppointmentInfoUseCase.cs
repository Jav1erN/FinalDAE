using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.AppointmentUseCases.Queries;

public sealed record GetAppointmentInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetAppointmentInfoQueryHandler : IRequestHandler<GetAppointmentInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetAppointmentInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Citas", "Programacion, confirmacion, cancelacion y cierre de atenciones.", "CRUD basico y cambio de estado."));
    }
}
