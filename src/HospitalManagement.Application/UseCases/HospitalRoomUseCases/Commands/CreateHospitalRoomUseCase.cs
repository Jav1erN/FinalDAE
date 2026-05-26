using HospitalManagement.Application.UseCases.Shared;
using MediatR;

namespace HospitalManagement.Application.UseCases.HospitalRoomUseCases.Commands;

public sealed record CreateHospitalRoomCommand(string Code, string Name, string? Description) : IRequest<CreateModuleRecordResult>;

public sealed class CreateHospitalRoomCommandHandler : IRequestHandler<CreateHospitalRoomCommand, CreateModuleRecordResult>
{
    public Task<CreateModuleRecordResult> Handle(CreateHospitalRoomCommand request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new CreateModuleRecordResult(Guid.NewGuid(), "Habitaciones"));
    }
}
