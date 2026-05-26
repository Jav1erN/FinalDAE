using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.SurgeryUseCases.Commands;

public sealed record CreateSurgeryCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateSurgeryCommandHandler : IRequestHandler<CreateSurgeryCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateSurgeryCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Cirugias"));
    }
}
