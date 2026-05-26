using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.PrescriptionUseCases.Commands;

public sealed record CreatePrescriptionCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreatePrescriptionCommandHandler : IRequestHandler<CreatePrescriptionCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreatePrescriptionCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Recetas"));
    }
}
