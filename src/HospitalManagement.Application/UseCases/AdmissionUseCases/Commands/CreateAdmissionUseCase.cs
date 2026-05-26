using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.AdmissionUseCases.Commands;

public sealed record CreateAdmissionCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateAdmissionCommandHandler : IRequestHandler<CreateAdmissionCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateAdmissionCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Admisiones"));
    }
}
