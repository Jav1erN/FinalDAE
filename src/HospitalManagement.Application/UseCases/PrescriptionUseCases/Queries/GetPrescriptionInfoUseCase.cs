using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.PrescriptionUseCases.Queries;

public sealed record GetPrescriptionInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetPrescriptionInfoQueryHandler : IRequestHandler<GetPrescriptionInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetPrescriptionInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Recetas", "Indicaciones medicas, dosis, frecuencia y duracion.", "CRUD basico enlazado a farmacia cuando aplique."));
    }
}
