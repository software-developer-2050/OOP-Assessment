using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class BusinessCustomer : Customer
    {
        public string CompanyName { get; }
        public BusinessCustomer(string companyName) : base(companyName)
        {
            CompanyName = companyName;
        }

        public override decimal ApplyDiscount(decimal amount)
        {
            return amount * 0.90m;
        }

        public override bool SupportsCOD => false;
    }
}
