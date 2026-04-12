namespace LegacyRenewalApp;

public class CustomerRepositoryAdapter: ICustomerRepository
{
    private readonly CustomerRepository _customerRepository;

    public CustomerRepositoryAdapter(CustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }
    public Customer GetById(int id)
    {
      return _customerRepository.GetById(id);
    }
}