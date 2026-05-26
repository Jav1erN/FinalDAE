using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.PatientUseCases.Commands;

public sealed record CreatePatientCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreatePatientCommandHandler : IRequestHandler<CreatePatientCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreatePatientCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Pacientes"));
    }
}
