namespace fas_final.domain.entities;

public class ServiceJob
{
    public int ServiceJobId { get; set; }
    public string JobCode { get; set; } = string.Empty;
    public int AppointmentId { get; set; }
    public int TechnicianId { get; set; }
    public string JobStatus { get; set; } = "Assigned";
    public string Priority { get; set; } = "Normal";
    public string? PartsUsed { get; set; }
    public decimal LaborCost { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ServiceAppointment ServiceAppointment { get; set; } = null!;
}