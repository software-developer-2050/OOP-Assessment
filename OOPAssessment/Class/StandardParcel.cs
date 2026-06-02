using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class StandardParcel : Parcel
    {
        public StandardParcel(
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

            return 150;
        }

        public override decimal CalculateExtraCharge() => 0;

        public override void Validate()
        {
            if (WeightKg < 0.1 || WeightKg > 30)
                throw new Exception("Standard parcel must be between 0.1 and 30 kg.");
        }
    }
}
