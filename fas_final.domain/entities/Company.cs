using System;
using System.Collections.Generic;
using System.Text;

namespace fas_final.domain.entities
{
    public class Company
    {
        public int CompanyId { get; set; }
        public string CompanyCode { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CancellationCutoffHours { get; set; } = 24;
        public bool AllowLateCancellationWithOverride { get; set; } = true;
        public string CancellationPolicyTerms { get; set; } = "Cancellations must be made at least 24 hours prior to appointment time. Late cancellations require manager/admin override.";
        public ICollection<Device> Devices { get; set; } = new List<Device>();

    }
}
