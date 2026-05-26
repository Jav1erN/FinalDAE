using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.LaboratoryResultUseCases.Commands;

public sealed record CreateLaboratoryResultCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateLaboratoryResultCommandHandler : IRequestHandler<CreateLaboratoryResultCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateLaboratoryResultCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Resultados de laboratorio"));
    }
}
