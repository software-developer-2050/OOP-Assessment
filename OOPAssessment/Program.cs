using OOPAssessment.Class;

class Program
{
    static void Main()
    {
        var hub = new DeliveryHub();

        var sender =
            new PersonInfo(
                "Rahim",
                "01711111111",
                new Address("Dhanmondi", "Dhaka"));

        var recipient =
            new PersonInfo(
                "Karim",
                "01822222222",
                new Address("Uttara", "Dhaka"));

        var individual =
            new IndividualCustomer("Rahim");

        var business =
            new BusinessCustomer("ABC Traders");

        hub.RegisterCustomer(individual);
        hub.RegisterCustomer(business);

        var documentParcel =
            new DocumentParcel(sender, recipient, 0.3);

        var standardParcel =
            new StandardParcel(sender, recipient, 10, 5000);

        var fragileParcel =
            new FragileParcel(sender, recipient, 5, 10000);

        var codParcel =
            new StandardParcel(sender, recipient, 2, 3000);

        var shipment1 =
            new Shipment(
                documentParcel,
                individual,
                ServiceTier.NextDay,
                false);

        var shipment2 =
            new Shipment(
                standardParcel,
                business,
                ServiceTier.SameDay,
                true);

        var shipment3 =
            new Shipment(
                fragileParcel,
                individual,
                ServiceTier.NextDay,
                true);

        var shipment4 =
            new Shipment(
                codParcel,
                individual,
                ServiceTier.NextDay,
                false,
                new CodInfo(2000));

        Console.WriteLine(shipment1.CalculatePrice());
        Console.WriteLine(shipment2.CalculatePrice());
        Console.WriteLine(shipment3.CalculatePrice());
        Console.WriteLine(shipment4.CalculatePrice());

        var bike = new BikeRider("Hasan");

        try
        {
            shipment2.AssignCourier(bike);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        shipment1.AdvanceStatus(ShipmentStatus.PickedUp);
        shipment1.AdvanceStatus(ShipmentStatus.InTransit);
        shipment1.AdvanceStatus(ShipmentStatus.OutForDelivery);
        shipment1.AdvanceStatus(ShipmentStatus.Delivered);

        shipment3.AdvanceStatus(ShipmentStatus.PickedUp);
        shipment3.AdvanceStatus(ShipmentStatus.InTransit);
        shipment3.AdvanceStatus(ShipmentStatus.OutForDelivery);
        shipment3.AdvanceStatus(ShipmentStatus.Failed);
        shipment3.AdvanceStatus(ShipmentStatus.Returned);

        try
        {
            shipment1.AdvanceStatus(ShipmentStatus.InTransit);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        var invoice = hub.GenerateInvoice(business);

        Console.WriteLine($"Invoice for {invoice.Customer.CompanyName}");

        foreach (var s in invoice.Shipments)
        {
            Console.WriteLine($"{s.Id} - {s.CalculatePrice().Total}");
        }

        Console.WriteLine($"TOTAL = {invoice.TotalAmount}");
    }
}
