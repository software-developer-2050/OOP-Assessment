using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class CodInfo
    {
        public decimal Amount { get; }

        public CodInfo(decimal amount)
        {
            Amount = amount;
        }

        public decimal ServiceFee => Amount * 0.01m;

        public decimal RemitAmount => Amount - ServiceFee;

    }
}
