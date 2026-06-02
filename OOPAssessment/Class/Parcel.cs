using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public abstract class Parcel
    {
        public PersonInfo Sender { get; }
        public PersonInfo Recipient { get; }

        public double WeightKg { get; }
        public decimal? DeclaredValue { get; }

        protected Parcel(
            PersonInfo sender,
            PersonInfo recipient,
            double weightKg,
            decimal? declaredValue
            )
        {
            Sender = sender;
            Recipient = recipient;
            WeightKg = weightKg;
            DeclaredValue = declaredValue;
        }

        public abstract bool SupportsInsurance { get; }

        public abstract decimal CalculateWeightCharge();

        public abstract decimal CalculateExtraCharge();

        public virtual void Validate()
        {
        }
    }
}
