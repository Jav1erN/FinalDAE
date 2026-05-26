using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.AppointmentUseCases.Commands;

public sealed record CreateAppointmentCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Citas"));
    }
}
