namespace fas_final.domain.entities;

public class Subscription
{
    public int SubscriptionId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string Tier { get; set; } = "Basic";
    public string Status { get; set; } = "Active";
    public DateTime? BillingDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
}

public class LoyaltyReward
{
    public int RewardId { get; set; }
    public string RewardName { get; set; } = string.Empty;
    public int PointsRequired { get; set; }
    public string DiscountDescription { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class Technician
{
    public int TechnicianId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
}

public class Branch
{
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class ManagerPermission
{
    public int PermissionId { get; set; }
    public string ModuleName { get; set; } = string.Empty;
    public bool CanView { get; set; }
    public bool CanCreate { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public class CustomerInquiry
{
    public int InquiryId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
    public string ServiceConcern { get; set; } = string.Empty;
    public DateTime InquiryDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "New";
}

public class Invoice
{
    public int InvoiceId { get; set; }
    public int AppointmentId { get; set; }
    public int CustomerId { get; set; }
    public decimal ServiceAmount { get; set; }
    public decimal Tax { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = "Pending";
    public DateTime IssuedDate { get; set; } = DateTime.UtcNow;
}

public class CustomerNotification
{
    public int NotificationId { get; set; }
    public int AppointmentId { get; set; }
    public int CustomerId { get; set; }
    public string Channel { get; set; } = "Email";
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Queued";
}

public class CustomerFeedback
{
    public int FeedbackId { get; set; }
    public int CustomerId { get; set; }
    public int AppointmentId { get; set; }
    public int Rating { get; set; }
    public string Comments { get; set; } = string.Empty;
    public DateTime RecordedDate { get; set; } = DateTime.UtcNow;
}

public class AdminAccount
{
    public int AdminAccountId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public string Role { get; set; } = "Admin";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class SubscriptionPlan
{
    public int SubscriptionPlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal MonthlyPrice { get; set; }
    public bool IsActive { get; set; } = true;
}

public class TenantSubscription
{
    public int TenantSubscriptionId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public int SubscriptionPlanId { get; set; }
    public SubscriptionPlan SubscriptionPlan { get; set; } = null!;
    public string Status { get; set; } = "Active";
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }
}

public class SystemLog
{
    public int SystemLogId { get; set; }
    public string ActorUsername { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}

