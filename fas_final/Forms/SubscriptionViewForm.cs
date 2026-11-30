using System;
using System.Data;
using System.Windows.Forms;
using fas_final.Models;
using fas_final.Services;

namespace fas_final.Forms
{
    public partial class SubscriptionViewForm : Form
    {
        private readonly DatabaseService dbService = new DatabaseService();

        public SubscriptionViewForm()
        {
            InitializeComponent();
        }

        private async void SubscriptionViewForm_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            await LoadSubscriptionAsync();
        }

        private async System.Threading.Tasks.Task LoadSubscriptionAsync()
        {
            var acc = SessionContext.CurrentAccount;
            if (acc != null)
            {
                lblTenantNameVal.Text = acc.TenantName == "All tenants" ? "All Tenants" : acc.TenantName;
                lblTierVal.Text = string.Format("{0} Tier", acc.Tier);
                lblStatusBadge.Text = string.Format("\u25CF {0} Subscription", acc.Tier);

                string scope;
                if (acc.TenantName == "TenantA")
                    scope = "Admin and Receptionist modules (Basic Tier)";
                else if (acc.TenantName == "TenantB")
                    scope = "Receptionist + Technician + Manager modules (Standard Tier)";
                else if (acc.TenantName == "TenantC")
                    scope = "All modules (full access - Enterprise Tier)";
                else
                    scope = "Global system scope (Super Admin)";

                lblAccessScopeVal.Text = "Access Grant: " + scope;
            }

            try
            {
                var table = await dbService.GetSubscriptionsAsync();
                if (table.Rows.Count > 0)
                {
                    var row = table.Rows[0];
                    lblStatusVal.Text = Convert.ToString(row["Status"] ?? "Active");
                    if (row["Tier"] != DBNull.Value)
                        lblTierVal.Text = Convert.ToString(row["Tier"]) + " Tier";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Subscription load error: " + ex.Message);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            btnRefresh.Enabled = false;
            await LoadSubscriptionAsync();
            btnRefresh.Enabled = true;
        }
    }
}

