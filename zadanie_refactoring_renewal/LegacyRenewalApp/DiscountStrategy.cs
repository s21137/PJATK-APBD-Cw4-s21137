namespace LegacyRenewalApp;

public class DiscountStrategy: IDiscountStrategy
{
    public decimal Calculate(Customer customer, SubscriptionPlan subscriptionPlan, int seatCount, decimal baseAmount)
    {
        decimal discount = 0m;
        if (customer.Segment == "Silver")
            discount += baseAmount * 0.05m;
        else if (customer.Segment == "Gold")
            discount += baseAmount * 0.10m;
        else if (customer.Segment == "Platinum")
            discount += baseAmount * 0.15m;
        else if (customer.Segment == "Education" && subscriptionPlan.IsEducationEligible)
            discount += baseAmount * 0.20m;
        
        
        if (customer.YearsWithCompany >= 5)
            discount += baseAmount * 0.07m;
        else if (customer.YearsWithCompany >= 2)
            discount += baseAmount * 0.03m;

        if (seatCount >= 50)
            discount += baseAmount * 0.12m;
        else if (seatCount >= 20)
            discount += baseAmount * 0.08m;
        else if (seatCount >= 10)
            discount += baseAmount * 0.04m;
        
        
        
        
        if (customer.LoyaltyPoints > 0)
        {
            int used = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;
            discount += used;
        }

        return discount;
    }

    public void AddNote(Customer customer, SubscriptionPlan plan, int seatCount, ref string notes)
    {
        notes += "discounts applied; ";
    }
}