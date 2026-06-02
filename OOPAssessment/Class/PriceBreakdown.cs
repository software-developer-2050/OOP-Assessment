using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class PriceBreakdown
    {
        public decimal BaseRate { get; set; }

        public decimal WeightCharge { get; set; }

        public decimal ExtraCharge { get; set; }

        public decimal InsuranceCharge { get; set; }

        public decimal Discount { get; set; }

        public decimal Total { get; set; }

        public override string ToString()
        {
            return
                $"Base: {BaseRate}\n" +
                $"Weight: {WeightCharge}\n" +
                $"Extra: {ExtraCharge}\n" +
                $"Insurance: {InsuranceCharge}\n" +
                $"Discount: {Discount}\n" +
                $"TOTAL: {Total}";
        }
    }
}
