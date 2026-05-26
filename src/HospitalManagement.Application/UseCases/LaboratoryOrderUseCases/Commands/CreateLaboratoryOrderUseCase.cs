using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.LaboratoryOrderUseCases.Commands;

public sealed record CreateLaboratoryOrderCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateLaboratoryOrderCommandHandler : IRequestHandler<CreateLaboratoryOrderCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateLaboratoryOrderCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Ordenes de laboratorio"));
    }
}
