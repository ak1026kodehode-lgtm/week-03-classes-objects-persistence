Parcel first = new Parcel("MX-101", "Luna Station", 12);
Parcel second = new Parcel("MX-102", "Crater Lab", 7);
Parcel third = new Parcel("MX-103", "Platinum Casino", 39);
Parcel fourth = new Parcel("MX-104", "Arcade Room", 18);
Parcel fifth = new Parcel("MX-105", "The Cafeteria", 15);

Console.WriteLine($"{first.TrackingCode} -> {first.Destination} ({first.Weight} kg)");
Console.WriteLine($"{second.TrackingCode} -> {second.Destination} ({second.Weight} kg)");
Console.WriteLine($"{third.TrackingCode} -> {third.Destination} ({third.Weight} kg)");
Console.WriteLine($"{fourth.TrackingCode} -> {fourth.Destination} ({fourth.Weight} kg)");
Console.WriteLine($"{fifth.TrackingCode} -> {fifth.Destination} ({fifth.Weight} kg)");