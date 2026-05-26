using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.InventoryMovementUseCases.Queries;

public sealed record GetInventoryMovementInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetInventoryMovementInfoQueryHandler : IRequestHandler<GetInventoryMovementInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetInventoryMovementInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Inventario", "Movimientos de entrada, salida y ajuste de farmacia.", "CRUD basico y trazabilidad por item."));
    }
}
