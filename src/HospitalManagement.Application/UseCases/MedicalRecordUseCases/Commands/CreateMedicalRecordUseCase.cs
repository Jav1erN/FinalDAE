using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.MedicalRecordUseCases.Commands;

public sealed record CreateMedicalRecordCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateMedicalRecordCommandHandler : IRequestHandler<CreateMedicalRecordCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateMedicalRecordCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Historias clinicas"));
    }
}
