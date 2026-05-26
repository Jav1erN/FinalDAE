using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.MedicalSpecialtyUseCases.Commands;

public sealed record CreateMedicalSpecialtyCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateMedicalSpecialtyCommandHandler : IRequestHandler<CreateMedicalSpecialtyCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateMedicalSpecialtyCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Especialidades medicas"));
    }
}
