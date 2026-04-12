namespace LegacyRenewalApp;

public class SubscriptionPlanRepositoryAdapter:ISubscriptionPlanRepository
{
    private readonly SubscriptionPlanRepository _subscriptionPlanRepository;

    public SubscriptionPlanRepositoryAdapter(SubscriptionPlanRepository repository)
    {
        _subscriptionPlanRepository = repository;
    }

    public SubscriptionPlan GetByCode(string code)
    {
        return _subscriptionPlanRepository.GetByCode(code);
    }
}