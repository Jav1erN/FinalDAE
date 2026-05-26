using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.HospitalRoomUseCases.Queries;

public sealed record GetHospitalRoomInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetHospitalRoomInfoQueryHandler : IRequestHandler<GetHospitalRoomInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetHospitalRoomInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Habitaciones", "Administracion de habitaciones, tipo y disponibilidad.", "CRUD basico y control de estado."));
    }
}
