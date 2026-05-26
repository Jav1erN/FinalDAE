using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.PaymentUseCases.Queries;

public sealed record GetPaymentInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetPaymentInfoQueryHandler : IRequestHandler<GetPaymentInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetPaymentInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Pagos", "Registro de pagos por factura y metodo usado.", "CRUD basico y estado de pago."));
    }
}
