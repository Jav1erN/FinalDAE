using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.EmployeeUseCases.Queries;

public sealed record GetEmployeeInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetEmployeeInfoQueryHandler : IRequestHandler<GetEmployeeInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetEmployeeInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Personal", "Gestion de colaboradores administrativos, enfermeria y soporte.", "CRUD basico y estado activo/inactivo."));
    }
}
