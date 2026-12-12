namespace __P__.Core.Common;

/// <summary>
/// Base class for entities whose changes are audited. The values are stamped
/// automatically by <c>__P__DbContext.SaveChangesAsync</c>; never set them by hand.
/// </summary>
public abstract class AuditEntity
{
    public string? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
