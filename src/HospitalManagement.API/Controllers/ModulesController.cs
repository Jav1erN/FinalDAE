using HospitalManagement.Application.UseCases.AdmissionUseCases.Queries;
using HospitalManagement.Application.UseCases.AppointmentUseCases.Queries;
using HospitalManagement.Application.UseCases.BillingInvoiceUseCases.Queries;
using HospitalManagement.Application.UseCases.DiagnosisUseCases.Queries;
using HospitalManagement.Application.UseCases.DischargeUseCases.Queries;
using HospitalManagement.Application.UseCases.DoctorUseCases.Queries;
using HospitalManagement.Application.UseCases.EmployeeUseCases.Queries;
using HospitalManagement.Application.UseCases.HospitalRoomUseCases.Queries;
using HospitalManagement.Application.UseCases.ImagingOrderUseCases.Queries;
using HospitalManagement.Application.UseCases.InsurancePolicyUseCases.Queries;
using HospitalManagement.Application.UseCases.InventoryMovementUseCases.Queries;
using HospitalManagement.Application.UseCases.LaboratoryOrderUseCases.Queries;
using HospitalManagement.Application.UseCases.LaboratoryResultUseCases.Queries;
using HospitalManagement.Application.UseCases.MedicalRecordUseCases.Queries;
using HospitalManagement.Application.UseCases.MedicalSpecialtyUseCases.Queries;
using HospitalManagement.Application.UseCases.PatientUseCases.Queries;
using HospitalManagement.Application.UseCases.PaymentUseCases.Queries;
using HospitalManagement.Application.UseCases.PharmacyItemUseCases.Queries;
using HospitalManagement.Application.UseCases.PrescriptionUseCases.Queries;
using HospitalManagement.Application.UseCases.Shared;
using HospitalManagement.Application.UseCases.SurgeryUseCases.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ModulesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ModulesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IReadOnlyCollection<ModuleInfoDto>> GetAll(CancellationToken cancellationToken)
    {
        return
        [
            await _mediator.Send(new GetPatientInfoQuery(), cancellationToken),
            await _mediator.Send(new GetEmployeeInfoQuery(), cancellationToken),
            await _mediator.Send(new GetMedicalSpecialtyInfoQuery(), cancellationToken),
            await _mediator.Send(new GetDoctorInfoQuery(), cancellationToken),
            await _mediator.Send(new GetAppointmentInfoQuery(), cancellationToken),
            await _mediator.Send(new GetMedicalRecordInfoQuery(), cancellationToken),
            await _mediator.Send(new GetDiagnosisInfoQuery(), cancellationToken),
            await _mediator.Send(new GetPrescriptionInfoQuery(), cancellationToken),
            await _mediator.Send(new GetLaboratoryOrderInfoQuery(), cancellationToken),
            await _mediator.Send(new GetLaboratoryResultInfoQuery(), cancellationToken),
            await _mediator.Send(new GetImagingOrderInfoQuery(), cancellationToken),
            await _mediator.Send(new GetHospitalRoomInfoQuery(), cancellationToken),
            await _mediator.Send(new GetAdmissionInfoQuery(), cancellationToken),
            await _mediator.Send(new GetDischargeInfoQuery(), cancellationToken),
            await _mediator.Send(new GetSurgeryInfoQuery(), cancellationToken),
            await _mediator.Send(new GetPharmacyItemInfoQuery(), cancellationToken),
            await _mediator.Send(new GetInventoryMovementInfoQuery(), cancellationToken),
            await _mediator.Send(new GetBillingInvoiceInfoQuery(), cancellationToken),
            await _mediator.Send(new GetPaymentInfoQuery(), cancellationToken),
            await _mediator.Send(new GetInsurancePolicyInfoQuery(), cancellationToken)
        ];
    }
}
