using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class TruckDriver : Courier
    {
        public TruckDriver(string name) : base(name)
        {
        }

        public override bool CanCarry(Parcel parcel, ServiceTier tier)
        {
            return parcel.WeightKg >= 20 &&
                tier == ServiceTier.Economy;
        }
    }
}
