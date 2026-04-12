namespace LegacyRenewalApp;

public class BillingGatewayAdapter : IBillingGateway
{
    public void SaveInvoice(RenewalInvoice invoice)
    {
        LegacyBillingGateway.SaveInvoice(invoice);
    }

    public void NotifyCustomer(RenewalInvoice invoice, string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return;

        string subject = "Invoice";
        string body = $"Final amount: {invoice.FinalAmount:F2}";

        LegacyBillingGateway.SendEmail(email, subject, body);
    }

    public void SendEmail(string to, string subject, string body)
    {
        LegacyBillingGateway.SendEmail(to, subject, body);
    }
}