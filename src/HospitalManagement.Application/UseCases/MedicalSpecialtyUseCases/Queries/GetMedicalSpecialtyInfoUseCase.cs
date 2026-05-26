using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.MedicalSpecialtyUseCases.Queries;

public sealed record GetMedicalSpecialtyInfoQuery : IRequest<ModuleInfoDto>;

public sealed class GetMedicalSpecialtyInfoQueryHandler : IRequestHandler<GetMedicalSpecialtyInfoQuery, ModuleInfoDto>
{
    public Task<ModuleInfoDto> Handle(GetMedicalSpecialtyInfoQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new ModuleInfoDto("Especialidades medicas", "Catalogo de areas clinicas disponibles.", "CRUD basico y validacion de nombres unicos."));
    }
}
