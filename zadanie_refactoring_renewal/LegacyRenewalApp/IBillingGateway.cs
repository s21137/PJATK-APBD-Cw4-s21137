namespace LegacyRenewalApp;

public interface IBillingGateway
{
    void SaveInvoice(RenewalInvoice invoice);
    void NotifyCustomer(RenewalInvoice invoice, string email);
    void SendEmail(string to, string subject, string body);
}