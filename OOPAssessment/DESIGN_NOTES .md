========================================== 1. Class List ==========================================

1. Address: Represents a physical location used for parcel pickup and delivery.

2. PersonInfo: Stores the contact information (name, phone number, and address) of a sender or recipient.

3. Parcel (Abstract): Defines the common properties and behavior shared by all parcel types.
	A. DocumentParcel: Represents document shipments that must be under 0.5 kg, cannot be insured, and use flat-rate pricing.
	B. StandardParcel: Represents regular parcels that are priced by weight and may optionally be insured.
	C. FragileParcel: Represents fragile parcels that require insurance, include a fragile-handling surcharge, and cannot exceed 15 kg.
		
4. Customer (Abstract): Defines common customer behavior and acts as the base class for all customer types.
	A. IndividualCustomer: Represents a customer who pays per shipment and may use Cash on Delivery (COD).
	B. BusinessCustomer: Represents a registered company customer that receives monthly invoices and a business discount.

5. Courier (Abstract): Defines the common behavior of delivery personnel and provides a contract for shipment assignment validation.
	A. BikeRider: Represents a courier who can carry parcels up to 5 kg and only supports Same-Day and Next-Day deliveries.
	B. VanDriver: Represents a courier who can carry parcels up to 50 kg and supports all service tiers.
	C. TruckDriver: Represents a courier used for Economy intercity deliveries and heavy cargo transportation.
		
6. Shipment: Acts as the aggregate root that combines a parcel, customer, service tier, courier assignment, pricing, COD information, and shipment status.
	A. CodInfo: Stores Cash on Delivery details, including the COD amount, service fee, and remittance amount.
	B. PriceBreakdown: Stores and exposes the individual pricing components used to calculate the final shipment cost.
	C. Invoice: Represents a monthly consolidated bill for a business customer and contains all delivered shipments for the billing period.

7. DeliveryHub: Coordinates the core business operations, including booking shipments, assigning couriers, advancing shipment status, and generating reports.

8. ServiceTier (Enum): Represents the available delivery service levels: Same-Day, Next-Day, and Economy.

9. ShipmentStatus (Enum): Represents the lifecycle states through which a shipment progresses from booking to completion.

==================================================== 2. Inheritance vs Composition ====================================================

Inheritance: 
	A: Parcel: Parcel is an abstract base class inherited by DocumentParcel, StandardParcel, and FragileParcel.
	B. Customer: Customer is an abstract base class inherited by IndividualCustomer and BusinessCustomer.
	C. Courier: Courier is an abstract base class inherited by BikeRider, VanDriver, and TruckDriver.

Composition:
	I used composition whenever an object "has" another object rather than "is" another object.
	A. Shipment Has a Parcel: A shipment is not a parcel; it transports a parcel.
	B. Shipment Has a Customer: A shipment belongs to a customer but is not a customer.
	C. Shipment Has a Courier: The courier performs the delivery, but the shipment and courier are separate business concepts.
	D. Shipment Has a CodInfo: COD is an optional feature of a shipment rather than a shipment type.
	E. Shipment Has a PriceBreakdown: Pricing information is part of a shipment but has its own responsibility and structure.
	F. PersonInfo Has an Address: An address is a component of a person's contact information.
	G. DeliveryHub Contains Collections: The hub coordinates with customers, couriers, and shipments but is not a type of any of them.
	H. Invoice Contains Shipments: An invoice contains multiple delivered shipments. The invoice summarizes shipments for billing purposes.

==================================================== 3. Where Lifecycle Rules Live ====================================================

The shipment lifecycle rules are owned by the Shipment class. The Shipment class is responsible for validating and performing all status transitions. This method ensures that a shipment can only move to a valid next state according to the business workflow.

For example:

		Booked → PickedUp
		PickedUp → InTransit
		InTransit → OutForDelivery
		OutForDelivery → Delivered
		OutForDelivery → Failed
		Failed → Returned

The rule that "Delivered is terminal" is enforced within this method by not allowing any further transitions once the shipment reaches the Delivered state. Similarly, Returned and Cancelled are also treated as terminal states.

Since the shipment is the object whose state changes over time, it should be responsible for protecting the validity of those changes. This follows the principle of encapsulation by preventing external classes from modifying the status directly.

==================================================== 4. Where Lifecycle Rules Live ====================================================

A new class named RefrigeratedParcel would be added that inherits from Parcel. 

A. Courier Validation (Minor Change): The courier assignment logic must enforce the rule that refrigerated parcels can only be carried by vans or trucks. Depending on the implementation, this may require a small modification to-

		BikeRider.cs
		VanDriver.cs
		ruckDriver.cs

B. Files That Would Not Change: The following files would remain unchanged-
		Shipment.cs
		Customer.cs
		IndividualCustomer.cs
		BusinessCustomer.cs
		DeliveryHub.cs
		Invoice.cs
		Address.cs
		PersonInfo.cs
		PriceBreakdown.cs
		CodInfo.cs

The design uses inheritance and polymorphism so that new parcel types can be added by creating new subclasses instead of modifying existing business logic. Most pricing behavior is encapsulated inside parcel classes, allowing the system to be extended with minimal impact on existing code.


==================================================== 5. Where Lifecycle Rules Live ====================================================

I considered creating classes such as:

ServiceTier
├── SameDayTier
├── NextDayTier
└── EconomyTier

ShipmentStatus
├── BookedStatus
├── PickedUpStatus
├── DeliveredStatus
└── ...

I rejected this approach because these concepts do not currently contain enough behavior to justify separate classes. Creating a class for every tier or status would introduce unnecessary complexity, more files, and additional object creation without providing significant benefits.