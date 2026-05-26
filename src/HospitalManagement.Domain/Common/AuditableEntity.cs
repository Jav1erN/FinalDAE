namespace HospitalManagement.Domain.Common;

public abstract class AuditableEntity
{
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; protected set; }
}
