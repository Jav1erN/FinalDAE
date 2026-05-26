using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<MedicalSpecialty> MedicalSpecialties => Set<MedicalSpecialty>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
    public DbSet<Diagnosis> Diagnoses => Set<Diagnosis>();
    public DbSet<Prescription> Prescriptions => Set<Prescription>();
    public DbSet<LaboratoryOrder> LaboratoryOrders => Set<LaboratoryOrder>();
    public DbSet<LaboratoryResult> LaboratoryResults => Set<LaboratoryResult>();
    public DbSet<ImagingOrder> ImagingOrders => Set<ImagingOrder>();
    public DbSet<HospitalRoom> HospitalRooms => Set<HospitalRoom>();
    public DbSet<Admission> Admissions => Set<Admission>();
    public DbSet<Discharge> Discharges => Set<Discharge>();
    public DbSet<Surgery> Surgeries => Set<Surgery>();
    public DbSet<PharmacyItem> PharmacyItems => Set<PharmacyItem>();
    public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();
    public DbSet<BillingInvoice> BillingInvoices => Set<BillingInvoice>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<InsurancePolicy> InsurancePolicies => Set<InsurancePolicy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureCatalog(modelBuilder.Entity<Patient>(), "patients", "patient_id");
        ConfigureCatalog(modelBuilder.Entity<Employee>(), "employees", "employee_id");
        ConfigureCatalog(modelBuilder.Entity<MedicalSpecialty>(), "medical_specialties", "medical_specialty_id");
        ConfigureCatalog(modelBuilder.Entity<Doctor>(), "doctors", "doctor_id");
        ConfigureCatalog(modelBuilder.Entity<Appointment>(), "appointments", "appointment_id");
        ConfigureCatalog(modelBuilder.Entity<MedicalRecord>(), "medical_records", "medical_record_id");
        ConfigureCatalog(modelBuilder.Entity<Diagnosis>(), "diagnoses", "diagnosis_id");
        ConfigureCatalog(modelBuilder.Entity<Prescription>(), "prescriptions", "prescription_id");
        ConfigureCatalog(modelBuilder.Entity<LaboratoryOrder>(), "laboratory_orders", "laboratory_order_id");
        ConfigureCatalog(modelBuilder.Entity<LaboratoryResult>(), "laboratory_results", "laboratory_result_id");
        ConfigureCatalog(modelBuilder.Entity<ImagingOrder>(), "imaging_orders", "imaging_order_id");
        ConfigureCatalog(modelBuilder.Entity<HospitalRoom>(), "hospital_rooms", "hospital_room_id");
        ConfigureCatalog(modelBuilder.Entity<Admission>(), "admissions", "admission_id");
        ConfigureCatalog(modelBuilder.Entity<Discharge>(), "discharges", "discharge_id");
        ConfigureCatalog(modelBuilder.Entity<Surgery>(), "surgeries", "surgery_id");
        ConfigureCatalog(modelBuilder.Entity<PharmacyItem>(), "pharmacy_items", "pharmacy_item_id");
        ConfigureCatalog(modelBuilder.Entity<InventoryMovement>(), "inventory_movements", "inventory_movement_id");
        ConfigureCatalog(modelBuilder.Entity<BillingInvoice>(), "billing_invoices", "billing_invoice_id");
        ConfigureCatalog(modelBuilder.Entity<Payment>(), "payments", "payment_id");
        ConfigureCatalog(modelBuilder.Entity<InsurancePolicy>(), "insurance_policies", "insurance_policy_id");
    }

    private static void ConfigureCatalog<TEntity>(
        EntityTypeBuilder<TEntity> entity,
        string tableName,
        string keyColumnName)
        where TEntity : HospitalCatalogEntity
    {
        entity.ToTable(tableName);
        entity.HasKey(item => item.Id);
        entity.HasIndex(item => item.Code, $"IX_{tableName}_code").IsUnique();
        entity.Property(item => item.Id).ValueGeneratedNever().HasColumnName(keyColumnName);
        entity.Property(item => item.Code).HasMaxLength(50).HasColumnName("code").IsRequired();
        entity.Property(item => item.Name).HasMaxLength(180).HasColumnName("name").IsRequired();
        entity.Property(item => item.Description).HasMaxLength(500).HasColumnName("description");
        entity.Property(item => item.CreatedAt).HasDefaultValueSql("now()").HasColumnName("created_at");
        entity.Property(item => item.UpdatedAt).HasColumnName("updated_at");
    }
}
