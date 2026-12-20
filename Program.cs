using Assignment4__;
using System.Net;

DeliveryAddress address =
    new DeliveryAddress("Cairo", "Nasr City", 5);

StandardShipment standard = new StandardShipment(
    "SH001", "Laptop", 3m, 80m, address);

ExpressShipment express = new ExpressShipment(
    "SH002", "Mobile Phone", 2m, 60m, address, 30m);

InternationalShipment international = new InternationalShipment(
    "SH003", "Television", 8m, 120m, address, "Germany", 100m);


// Create DeliveryCenter
DeliveryCenter center = new DeliveryCenter("Cairo Center");

// Add shipments
center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

// Print details
center.PrintAllShipments();

// Print tracking
center.PrintTrackingStatuses();