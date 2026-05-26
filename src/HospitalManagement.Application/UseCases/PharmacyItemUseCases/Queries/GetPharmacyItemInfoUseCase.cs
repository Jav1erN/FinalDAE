using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.PharmacyItemUseCases.Queries;

public sealed record GetPharmacyItemInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetPharmacyItemInfoQueryHandler : IRequestHandler<GetPharmacyItemInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetPharmacyItemInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Farmacia", "Catalogo de medicamentos e insumos con stock y precio.", "CRUD basico y consulta de stock."));
    }
}
