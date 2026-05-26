using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.DiagnosisUseCases.Commands;

public sealed record CreateDiagnosisCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateDiagnosisCommandHandler : IRequestHandler<CreateDiagnosisCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateDiagnosisCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Diagnosticos"));
    }
}
