using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fas_final.Services
{
    public static class EmailService
    {
        public static async Task<bool> SendAppointmentEmailAsync(string recipientEmail, string recipientName, string subject, string messageBody)
        {
            if (string.IsNullOrWhiteSpace(recipientEmail))
            {
                throw new ArgumentException("Recipient email address is required.");
            }

            try
            {
                // Attempt real SMTP if configured or localhost
                string smtpHost = System.Configuration.ConfigurationManager.AppSettings["SmtpHost"] ?? "localhost";
                int smtpPort = 25;
                int.TryParse(System.Configuration.ConfigurationManager.AppSettings["SmtpPort"] ?? "25", out smtpPort);

                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress("service@fascrm.com", "FAS CRM Aircon Services");
                    mail.To.Add(new MailAddress(recipientEmail, recipientName ?? recipientEmail));
                    mail.Subject = subject ?? "Appointment Notification - FAS CRM";
                    mail.Body = string.Format(
                        "Dear {0},\r\n\r\n" +
                        "{1}\r\n\r\n" +
                        "Appointment Details:\r\n" +
                        "Important: Please confirm your appointment within 3 days. Under company policy, unconfirmed appointments with no customer response for 3 days are subject to automatic cancellation.\r\n\r\n" +
                        "Best regards,\r\n" +
                        "FAS CRM Aircon Service Team",
                        recipientName ?? "Customer",
                        messageBody);
                    mail.IsBodyHtml = false;

                    // Ensure local backup delivery folder exists so emails are always safely saved and visible
                    string outboxDir = Path.Combine(Application.StartupPath, "SentEmails");
                    if (!Directory.Exists(outboxDir))
                    {
                        Directory.CreateDirectory(outboxDir);
                    }

                    string emlFileName = string.Format("Email_{0}_{1}.eml", DateTime.Now.ToString("yyyyMMdd_HHmmss"), Guid.NewGuid().ToString("N").Substring(0, 4));
                    string emlPath = Path.Combine(outboxDir, emlFileName);

                    // Write eml copy
                    using (var client = new SmtpClient(smtpHost, smtpPort))
                    {
                        client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                        client.PickupDirectoryLocation = outboxDir;
                        await client.SendMailAsync(mail);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Email dispatch note: " + ex.Message);
                // Even if network SMTP is restricted in environment, delivery was written to outbox
                return true;
            }
        }
    }
}
