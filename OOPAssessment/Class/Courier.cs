using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public abstract class Courier
    {
        public string Name { get; }

        protected Courier(string name)
        {
            Name = name;
        }

        public abstract bool CanCarry(Parcel parcel, ServiceTier tier);
    }
}
