using System;

namespace fas_final.Models
{
    public class Account
    {
        public Account(string username, string role, string tenantName, string databaseName, string tier, int? technicianId = null, int? branchId = null, string branchName = null)
        {
            Username = username;
            Role = role;
            TenantName = tenantName;
            DatabaseName = databaseName;
            Tier = tier;
            TechnicianId = technicianId;
            BranchId = branchId;
            BranchName = branchName;
        }

        public string Username { get; set; }
        public string Role { get; set; }
        public string TenantName { get; set; }
        public string DatabaseName { get; set; }
        public string Tier { get; set; }
        public int? TechnicianId { get; set; }
        public int? BranchId { get; set; }
        public string BranchName { get; set; }

        public override string ToString()
        {
            return Username + " (" + Role + (TenantName == "All tenants" ? "" : " - " + TenantName) + ")";
        }
    }

    public class TechDropdownItem
    {
        public int TechnicianId { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }
        public bool IsAvailable { get; set; } = true;

        public override string ToString()
        {
            return IsAvailable ? FullName : FullName + " - Unavailable (Booked)";
        }
    }

    public class LoyaltyRewardDropdownItem
    {
        public int? RewardId { get; set; }
        public string RewardName { get; set; }
        public int PointsRequired { get; set; }
        public string DiscountDescription { get; set; }
        public decimal CalculatedDiscount { get; set; }

        public override string ToString()
        {
            if (!RewardId.HasValue || RewardId.Value <= 0)
                return RewardName ?? "None (Save Points)";
            return string.Format("{0} ({1} \u2022 -{2:N0} pts)", RewardName, DiscountDescription, PointsRequired);
        }
    }
}
