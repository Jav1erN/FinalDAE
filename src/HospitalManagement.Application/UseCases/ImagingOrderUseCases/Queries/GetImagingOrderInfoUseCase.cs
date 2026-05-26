using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.ImagingOrderUseCases.Queries;

public sealed record GetImagingOrderInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetImagingOrderInfoQueryHandler : IRequestHandler<GetImagingOrderInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetImagingOrderInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Imagenologia", "Solicitud de estudios y enlace de informe.", "CRUD basico y cambio de estado."));
    }
}
