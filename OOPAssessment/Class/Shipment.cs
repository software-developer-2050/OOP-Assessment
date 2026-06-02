using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssessment.Class
{
    public class Shipment
    {
        public Guid Id { get; } = Guid.NewGuid();

        public Parcel Parcel { get; }

        public Customer Customer { get; }

        public Courier? AssignedCourier { get; private set; }

        public ServiceTier Tier { get; }

        public ShipmentStatus Status { get; private set; }

        public bool HasInsurance { get; }

        public CodInfo? CodInfo { get; }

        public DateTime? DeliveredAt { get; private set; }

        public Shipment(
        Parcel parcel,
        Customer customer,
        ServiceTier tier,
        bool hasInsurance,
        CodInfo? codInfo = null)
        {
            Parcel = parcel;
            Customer = customer;
            Tier = tier;
            HasInsurance = hasInsurance;
            CodInfo = codInfo;

            ValidateBusinessRules();

            Status = ShipmentStatus.Booked;
        }

        private void ValidateBusinessRules()
        {
            if (HasInsurance && !Parcel.SupportsInsurance)
                throw new Exception("Insurance not supported.");

            if (Parcel is FragileParcel && !HasInsurance)
                throw new Exception("Fragile parcel requires insurance.");

            if (CodInfo != null)
            {
                if (Parcel is DocumentParcel)
                    throw new Exception("COD unavailable for documents.");

                if (!Customer.SupportsCOD)
                    throw new Exception("Business customers cannot use COD.");
            }
        }

        public void AssignCourier(Courier courier)
        {
            if (!courier.CanCarry(Parcel, Tier))
                throw new Exception("Courier cannot carry this shipment.");

            AssignedCourier = courier;
        }

        public void AdvanceStatus(ShipmentStatus next)
        {
            bool valid = Status switch
            {
                ShipmentStatus.Booked =>
                    next == ShipmentStatus.PickedUp ||
                    next == ShipmentStatus.Cancelled,

                ShipmentStatus.PickedUp =>
                    next == ShipmentStatus.InTransit,

                ShipmentStatus.InTransit =>
                    next == ShipmentStatus.OutForDelivery,

                ShipmentStatus.OutForDelivery =>
                    next == ShipmentStatus.Delivered ||
                    next == ShipmentStatus.Failed,

                ShipmentStatus.Failed =>
                    next == ShipmentStatus.Returned,

                _ => false
            };

            if (!valid)
                throw new Exception($"Invalid transition {Status} -> {next}");

            Status = next;

            if (next == ShipmentStatus.Delivered)
            {
                DeliveredAt = DateTime.Today;
            }
        }

        public PriceBreakdown CalculatePrice()
        {
            decimal baseRate = Tier switch
            {
                ServiceTier.SameDay => 200,
                ServiceTier.NextDay => 100,
                _ => 60
            };

            decimal weight = Parcel.CalculateWeightCharge();

            decimal extra = Parcel.CalculateExtraCharge();

            decimal insurance = 0;

            if (HasInsurance && Parcel.DeclaredValue.HasValue)
            {
                insurance = Parcel.DeclaredValue.Value * 0.02m;
            }

            decimal subtotal =
                baseRate +
                weight +
                extra +
                insurance;

            decimal total = Customer.ApplyDiscount(subtotal);

            return new PriceBreakdown
            {
                BaseRate = baseRate,
                WeightCharge = weight,
                ExtraCharge = extra,
                InsuranceCharge = insurance,
                Discount = subtotal - total,
                Total = total
            };
        }
    }
}
