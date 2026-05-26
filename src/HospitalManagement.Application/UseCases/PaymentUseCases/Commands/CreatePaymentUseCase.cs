using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.PaymentUseCases.Commands;

public sealed record CreatePaymentCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Pagos"));
    }
}
