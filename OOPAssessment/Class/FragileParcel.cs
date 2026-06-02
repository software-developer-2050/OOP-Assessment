using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class FragileParcel : Parcel
    {
        public FragileParcel(
            PersonInfo sender, 
            PersonInfo recipient, 
            double weightKg, 
            decimal? declaredValue) 
            : base(sender, recipient, weightKg, declaredValue)
        {
            Validate();
        }

        public override bool SupportsInsurance => true;

        public override decimal CalculateWeightCharge()
        {
            if (WeightKg <= 1) return 0;
            if (WeightKg <= 5) return 30;
            if (WeightKg <= 15) return 80;

            throw new Exception("Fragile parcel cannot exceed 15kg.");
        }

        public override decimal CalculateExtraCharge()
        {
            return 50;
        }

        public override void Validate()
        {
            if (WeightKg > 15)
                throw new Exception("Fragile parcel cannot exceed 15 kg.");
        }
    }
}
