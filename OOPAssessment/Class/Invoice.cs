using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class Invoice
    {
        public BusinessCustomer Customer { get; }

        public List<Shipment> Shipments { get; }

        public decimal TotalAmount { get; }

        public Invoice(
        BusinessCustomer customer,
        List<Shipment> shipments)
        {
            Customer = customer;
            Shipments = shipments;

            TotalAmount = shipments.Sum(s => s.CalculatePrice().Total);
        }
    }
}
