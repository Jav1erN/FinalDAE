using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.PharmacyItemUseCases.Commands;

public sealed record CreatePharmacyItemCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreatePharmacyItemCommandHandler : IRequestHandler<CreatePharmacyItemCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreatePharmacyItemCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Farmacia"));
    }
}
