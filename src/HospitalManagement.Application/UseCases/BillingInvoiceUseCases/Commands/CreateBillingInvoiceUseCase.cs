using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.BillingInvoiceUseCases.Commands;

public sealed record CreateBillingInvoiceCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateBillingInvoiceCommandHandler : IRequestHandler<CreateBillingInvoiceCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateBillingInvoiceCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Facturacion"));
    }
}
