using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.BillingInvoiceUseCases.Queries;

public sealed record GetBillingInvoiceInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetBillingInvoiceInfoQueryHandler : IRequestHandler<GetBillingInvoiceInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetBillingInvoiceInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Facturacion", "Emision de comprobantes por paciente.", "CRUD basico y estados de factura."));
    }
}
