using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.InventoryMovementUseCases.Commands;

public sealed record CreateInventoryMovementCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateInventoryMovementCommandHandler : IRequestHandler<CreateInventoryMovementCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateInventoryMovementCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Inventario"));
    }
}
