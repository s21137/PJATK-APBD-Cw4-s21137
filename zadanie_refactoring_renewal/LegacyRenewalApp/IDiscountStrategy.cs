namespace LegacyRenewalApp;

public interface IDiscountStrategy
{
    decimal Calculate(Customer customer,SubscriptionPlan subscriptionPlan, int seatCount,decimal baseAmount);
    void AddNote(Customer customer, SubscriptionPlan plan, int seatCount, ref string notes);
}