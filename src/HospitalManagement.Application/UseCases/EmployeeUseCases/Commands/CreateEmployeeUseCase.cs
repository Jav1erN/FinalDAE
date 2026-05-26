using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.EmployeeUseCases.Commands;

public sealed record CreateEmployeeCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateEmployeeCommandHandler : IRequestHandler<CreateEmployeeCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Personal"));
    }
}
