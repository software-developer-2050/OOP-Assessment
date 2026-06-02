using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public abstract class Customer
    {
        public Guid Id { get; } = Guid.NewGuid();

        public string Name { get; }

        protected Customer(string name)
        {
            Name = name;
        }

        public abstract decimal ApplyDiscount(decimal amount);

        public abstract bool SupportsCOD { get; }
    }
}
