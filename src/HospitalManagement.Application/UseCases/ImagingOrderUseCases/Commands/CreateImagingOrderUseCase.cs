using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.ImagingOrderUseCases.Commands;

public sealed record CreateImagingOrderCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateImagingOrderCommandHandler : IRequestHandler<CreateImagingOrderCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateImagingOrderCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Imagenologia"));
    }
}
