using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class BikeRider : Courier
    {
        public BikeRider(string name) : base(name)
        {

        }

        public override bool CanCarry(Parcel parcel, ServiceTier tier)
        {
            return parcel.WeightKg <= 5 &&
                tier != ServiceTier.Economy;
        }
    }
}
