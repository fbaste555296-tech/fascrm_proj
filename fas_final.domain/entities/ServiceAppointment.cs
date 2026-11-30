namespace fas_final.domain.entities;

public class ServiceAppointment
{
    public int AppointmentId { get; set; }

    public string AppointmentCode { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    public int? BranchId { get; set; }

    public int? TechnicianId { get; set; }

    public DateTime AppointmentDate { get; set; }

    // Installation, Maintenance, Troubleshooting
    public string ServiceType { get; set; } = string.Empty;

    // Pending, Confirmed, In Progress, Completed, Cancelled
    public string Status { get; set; } = "Pending";

    // Unit details
    public string AirconBrand { get; set; } = string.Empty;

    public string AirconModel { get; set; } = string.Empty;

    // 1.0HP, 1.5HP, 2.0HP, 2.5HP
    public string AirconHorsePower { get; set; } = string.Empty;

    // Window, Split, Cassette, Portable
    public string AirconType { get; set; } = string.Empty;

    public string? ServiceAddress { get; set; }

    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Cancellation Policy configuration & snapshot
    public int CancellationCutoffHours { get; set; } = 24;

    public string? CancellationPolicyTerms { get; set; }

    public DateTime? CancellationDeadline { get; set; }

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public bool IsLateCancellation { get; set; } = false;

    public string? ManagerOverrideBy { get; set; }

    // Hybrid Persistence & Offline Sync
    public string SyncStatus { get; set; } = "Synced";

    public Guid? ClientGeneratedId { get; set; }

    public Customer Customer { get; set; } = null!;
}