using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.InsurancePolicyUseCases.Commands;

public sealed record CreateInsurancePolicyCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateInsurancePolicyCommandHandler : IRequestHandler<CreateInsurancePolicyCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateInsurancePolicyCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Seguros"));
    }
}
