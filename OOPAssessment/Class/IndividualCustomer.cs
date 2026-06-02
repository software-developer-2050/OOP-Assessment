using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class IndividualCustomer : Customer
    {
        public IndividualCustomer(string name) : base(name)
        {

        }

        public override decimal ApplyDiscount(decimal amount)
        {
            return amount;
        }

        public override bool SupportsCOD => true;
    }
}
