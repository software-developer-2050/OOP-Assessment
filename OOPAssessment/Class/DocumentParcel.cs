using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class DocumentParcel : Parcel
    {
        public DocumentParcel(PersonInfo sender, PersonInfo recipient, double weightKg) : base(sender, recipient, weightKg, null)
        {

        }

        public override bool SupportsInsurance => false;

        public override decimal CalculateWeightCharge() => 0;

        public override decimal CalculateExtraCharge() => 0;

        public override void Validate()
        {
            if (WeightKg > 0.5)
                throw new Exception("Documents cannot exceed 0.5 kg.");
        }
    }
}
