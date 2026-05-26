using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.DischargeUseCases.Commands;

public sealed record CreateDischargeCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateDischargeCommandHandler : IRequestHandler<CreateDischargeCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateDischargeCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Altas medicas"));
    }
}
