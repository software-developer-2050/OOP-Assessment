using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class DeliveryHub
    {
        private readonly List<Customer> _customers = new();

        private readonly List<Courier> _couriers = new();

        private readonly List<Shipment> _shipments = new();

        public void RegisterCustomer(Customer customer)
        {
            _customers.Add(customer);
        }

        public void RegisterCourier(Courier courier)
        {
            _couriers.Add(courier);
        }

        public Shipment BookShipment(Shipment shipment)
        {
            _shipments.Add(shipment);

            return shipment;
        }

        public List<Shipment> GetParcelsInTransit()
        {
            return _shipments.Where(s =>
                s.Status == ShipmentStatus.PickedUp ||
                s.Status == ShipmentStatus.InTransit ||
                s.Status == ShipmentStatus.OutForDelivery)
                .ToList();
        }

        public List<Shipment> GetDeliveredToday()
        {
            return _shipments
                .Where(s => s.DeliveredAt == DateTime.Today)
                .ToList();
        }

        public decimal GetRevenueToday()
        {
            return GetDeliveredToday()
                .Sum(s => s.CalculatePrice().Total);
        }

        public Invoice GenerateInvoice(BusinessCustomer customer)
        {
            var shipments = _shipments
                .Where(s =>
                    s.Customer == customer &&
                    s.Status == ShipmentStatus.Delivered)
                .ToList();

            return new Invoice(customer, shipments);
        }
    }
}
