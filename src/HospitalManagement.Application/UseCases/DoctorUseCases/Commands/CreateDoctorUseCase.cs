using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.DoctorUseCases.Commands;

public sealed record CreateDoctorCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateDoctorCommandHandler : IRequestHandler<CreateDoctorCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateDoctorCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Medicos"));
    }
}
