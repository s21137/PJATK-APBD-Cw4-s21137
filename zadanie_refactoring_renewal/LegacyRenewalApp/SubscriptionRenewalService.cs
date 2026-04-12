using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly ISubscriptionPlanRepository _subscriptionPlanRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IBillingGateway _billingGateway;
        private readonly IDiscountStrategy _discountStrategy;
        private readonly IPaymentFeeStrategy _paymentFeeStrategy;
        private readonly TaxCalculator _tax;
        private readonly ISupportFeeStrategy _supportFeeStrategy;
        
        

         public SubscriptionRenewalService(
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository planRepository,
            IBillingGateway billingGateway,
            IDiscountStrategy discount,
            IPaymentFeeStrategy payment,
            TaxCalculator tax,
            ISupportFeeStrategy supportFeeStrategy)
        {
            _customerRepository = customerRepository;
            _subscriptionPlanRepository = planRepository;
            _billingGateway = billingGateway;
            _discountStrategy = discount;
            _paymentFeeStrategy = payment;
            _tax = tax;
            _supportFeeStrategy = supportFeeStrategy;
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            var customer = _customerRepository.GetById(customerId);
            var plan = _subscriptionPlanRepository.GetByCode(planCode.ToUpperInvariant());

            if (!customer.IsActive)
                throw new InvalidOperationException("Inactive customer");

            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;

            string notes = "";

            decimal discountAmount = _discountStrategy.Calculate(customer, plan, seatCount, baseAmount);

            decimal subtotal = Math.Max(300m, baseAmount - discountAmount);

            if (subtotal == 300m)
                notes += "minimum discounted subtotal applied; ";

            decimal supportFee = includePremiumSupport 
                ? _supportFeeStrategy.CalculateRate(planCode) 
                : 0m;

            var paymentResult = _paymentFeeStrategy.Calculate(paymentMethod.ToUpperInvariant(), subtotal + supportFee);
            decimal paymentFee = paymentResult.Amount;
            notes += paymentResult.Note;

            decimal taxRate = _tax.GetRate(customer.Country);
            decimal tax = (subtotal + supportFee + paymentFee) * taxRate;

            decimal final = subtotal + supportFee + paymentFee + tax;

            if (final < 500m)
            {
                final = 500m;
                notes += "minimum invoice amount applied; ";
            }

            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{planCode}",
                CustomerName = customer.FullName,
                PlanCode = planCode,
                PaymentMethod = paymentMethod,
                SeatCount = seatCount,
                BaseAmount = baseAmount,
                DiscountAmount = discountAmount,
                SupportFee = supportFee,
                PaymentFee = paymentFee,
                TaxAmount = tax,
                FinalAmount = final,
                Notes = notes,
                GeneratedAt = DateTime.UtcNow
            };

            _billingGateway.SaveInvoice(invoice);

            _billingGateway.NotifyCustomer(invoice, customer.Email);

            return invoice;
        }
    }

  
}
