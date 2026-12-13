using oop2;
using System;
//Q1 a=> What is the difference between a class and a struct?

//- class نوع Reference Type، والمتغير بيحتفظ بمرجع للobject 
//- struct نوع Value Type، وعند إسناده لمتغير آخر يتم نسخ القيم
//- Classes يدعم الوراثة من Class اخر، اما Struct لا يمكنها الوراثة من Struct أو Class أخرى


//Q1 b=> Why are classes more suitable than structs for large applications?

//Classes are more suitable because they support( inheritance- polymorphism- and reference-based relationships)
//its easier to maintain and extend in big applications.

//: ال Class انسب للمشروعات الكبيرة لانك تقدر تكبر فيه  وتعمل وراثة وتقلل تكرار الكود.





class Program
{
    static string ReadString(string message)
    {
        string value;

        do
        {
            Console.Write(message);
            value = Console.ReadLine();
        }
        while (string.IsNullOrWhiteSpace(value));

        return value;
    }

    static decimal ReadPositiveDecimal(string message)
    {
        decimal value;

        do
        {
            Console.Write(message);
        }
        while (!decimal.TryParse(Console.ReadLine(), out value) || value <= 0);

        return value;
    }

    static decimal ReadNonNegativeDecimal(string message)
    {
        decimal value;

        do
        {
            Console.Write(message);
        }
        while (!decimal.TryParse(Console.ReadLine(), out value) || value < 0);

        return value;
    }

    static DeliveryAddress ReadAddress()
    {
        string city = ReadString("Enter City: ");
        string street = ReadString("Enter Street: ");

        int buildingNumber;

        do
        {
            Console.Write("Enter Building Number: ");
        }
        while (!int.TryParse(Console.ReadLine(), out buildingNumber)
               || buildingNumber < 0);

        return new DeliveryAddress(city, street, buildingNumber);
    }

    static StandardShipment CreateStandardShipment()
    {
        Console.WriteLine("\nEnter Standard Shipment Data");

        string code = ReadString("Tracking Code: ");
        string description = ReadString("Description: ");
        decimal weight = ReadPositiveDecimal("Weight: ");
        decimal fee = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address = ReadAddress();

        return new StandardShipment(
            code, description, weight, fee, address);
    }

    static ExpressShipment CreateExpressShipment()
    {
        Console.WriteLine("\nEnter Express Shipment Data");

        string code = ReadString("Tracking Code: ");
        string description = ReadString("Description: ");
        decimal weight = ReadPositiveDecimal("Weight: ");
        decimal fee = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address = ReadAddress();
        decimal extraFee = ReadNonNegativeDecimal("Extra Fee: ");

        return new ExpressShipment(
            code, description, weight, fee, address, extraFee);
    }

    static InternationalShipment CreateInternationalShipment()
    {
        Console.WriteLine("\nEnter International Shipment Data");

        string code = ReadString("Tracking Code: ");
        string description = ReadString("Description: ");
        decimal weight = ReadPositiveDecimal("Weight: ");
        decimal fee = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address = ReadAddress();
        string country = ReadString("Destination Country: ");
        decimal customsFee = ReadNonNegativeDecimal("Customs Fee: ");

        return new InternationalShipment(
            code, description, weight, fee,
            address, country, customsFee);
    }

    static void Main()
    {
        string centerName = ReadString("Enter Delivery Center Name: ");

        DeliveryCenter center = new DeliveryCenter(centerName);

        StandardShipment standard = CreateStandardShipment();
        ExpressShipment express = CreateExpressShipment();
        InternationalShipment international =
            CreateInternationalShipment();

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        Console.WriteLine("\nShipments Added Successfully.");

        // Print all shipments
        center.PrintAllShipments();

        // Search using tracking code indexer
        string searchCode = ReadString(
            "\nEnter Tracking Code to Search: ");

        Shipment found = center[searchCode];

        if (found != null)
        {
            Console.WriteLine("Shipment Found:");
            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        // Remove shipment
        string removeCode = ReadString(
            "\nEnter Tracking Code to Remove: ");

        if (center.RemoveShipment(removeCode))
        {
            Console.WriteLine("Shipment Removed Successfully.");
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        // Print remaining shipments
        Console.WriteLine("\nRemaining Shipments:");
        center.PrintAllShipments();
    }
}
