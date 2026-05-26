using HospitalManagement.Domain.Common;

namespace HospitalManagement.Domain.Entities;

public abstract class HospitalCatalogEntity : AuditableEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public string Code { get; protected set; } = string.Empty;

    public string Name { get; protected set; } = string.Empty;

    public string? Description { get; protected set; }
}

public sealed class Patient : HospitalCatalogEntity { }
public sealed class Employee : HospitalCatalogEntity { }
public sealed class MedicalSpecialty : HospitalCatalogEntity { }
public sealed class Doctor : HospitalCatalogEntity { }
public sealed class Appointment : HospitalCatalogEntity { }
public sealed class MedicalRecord : HospitalCatalogEntity { }
public sealed class Diagnosis : HospitalCatalogEntity { }
public sealed class Prescription : HospitalCatalogEntity { }
public sealed class LaboratoryOrder : HospitalCatalogEntity { }
public sealed class LaboratoryResult : HospitalCatalogEntity { }
public sealed class ImagingOrder : HospitalCatalogEntity { }
public sealed class HospitalRoom : HospitalCatalogEntity { }
public sealed class Admission : HospitalCatalogEntity { }
public sealed class Discharge : HospitalCatalogEntity { }
public sealed class Surgery : HospitalCatalogEntity { }
public sealed class PharmacyItem : HospitalCatalogEntity { }
public sealed class InventoryMovement : HospitalCatalogEntity { }
public sealed class BillingInvoice : HospitalCatalogEntity { }
public sealed class Payment : HospitalCatalogEntity { }
public sealed class InsurancePolicy : HospitalCatalogEntity { }
