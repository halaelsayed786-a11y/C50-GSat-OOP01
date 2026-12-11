/*#region 1

public struct DeliveryAddress
{
    public string City;
    public string Street;
}
public class Customer
{
    public string Name;
}

#endregion
//A-  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified? 
// since struct is value type , assgin variable to another varible will create another copy and the and the changes will effect only the copy one howver the origanl value will not change 
// B-  What happens when a Customer variable is copied into another variable and one variable modifies the object ?
//since customer is class not struct and class is refrence type copy the variable will copy the refrence so when on variable change both variable will see the same chnages 
*/
/*#region 2
public struct Shipment
{

    public string
    Description; public
    double Weight; public
    decimal DeliveryFee;

}
#endregion
//a) Identify at least three problems with this design from an encapsulation perspective.
// 1-Public mutable fields
//2- no validation
//3- I cannot allow set and prevent get
//b) How can private fields and public properties improve this design? 
//privte fields hold the data so it will not be assiable for all
//public properties act as controlled access points with validation */
#region 3
// 02- . Create a DeliveryAddress struct

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}
#endregion
#region 4
// Ceate a Shipment struct 
public struct Shipment
{
    // Private fields
    private string _trackingCode;
    private string _description;
    private double _weight;
    private decimal _deliveryFee;

    // Public property
    public DeliveryAddress Destination { get; set; }


    // Read-only from outside
    public string TrackingCode
    {
        get { return _trackingCode; }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    // Public getter, private setter
    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    // Calculated property (not stored)
    public decimal EstimatedCost
    {
        get { return DeliveryFee + ((decimal)Weight * 5); }
    }

    // Constructor 1: default values
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50,
               new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    // Constructor 2: all values
    public Shipment(string trackingCode, string description, double weight,
                    decimal deliveryFee, DeliveryAddress destination)
    {
        // Safe valid defaults first (all fields assigned before property use)
        _trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;
        _description = "Unknown";
        _weight = 1;
        _deliveryFee = 50;
        Destination = destination;

        // Apply validation through properties (invalid -> keeps default)
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}
#endregion
#region 5
// Create a DeliveryCenter struct 
public struct DeliveryCenter
{
    private Shipment[] _shipments;

    public DeliveryCenter()
    {
        _shipments = new Shipment[10];
    }

    // Integer indexer
    public Shipment this[int index]
    {
        get
        {
            if (_shipments == null || index < 0 || index >= _shipments.Length)
                return default;
            return _shipments[index];
        }
        set
        {
            if (_shipments == null || index < 0 || index >= _shipments.Length)
                return;
            _shipments[index] = value;
        }
    }

    // String indexer
    public Shipment this[string trackingCode]
    {
        get
        {
            if (_shipments == null)
                return default;

            foreach (Shipment s in _shipments)
            {
                if (s.TrackingCode != null && s.TrackingCode == trackingCode)
                    return s;
            }
            return default;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (_shipments == null)
            return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            // An empty slot is a default Shipment (TrackingCode == null)
            if (_shipments[i].TrackingCode == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }
#endregion
}
#region 6
// In Main, build a Console Application that does the following

internal class Program
{
    static string ReadText(string label)
    {
        Console.Write(label);
        return Console.ReadLine() ?? string.Empty;
    }

    static double ReadDouble(string label)
    {
        double value;
        Console.Write(label);
        while (!double.TryParse(Console.ReadLine(), out value))
            Console.Write("Invalid number, try again: ");
        return value;
    }

    static decimal ReadDecimal(string label)
    {
        decimal value;
        Console.Write(label);
        while (!decimal.TryParse(Console.ReadLine(), out value))
            Console.Write("Invalid number, try again: ");
        return value;
    }

    static int ReadInt(string label)
    {
        int value;
        Console.Write(label);
        while (!int.TryParse(Console.ReadLine(), out value))
            Console.Write("Invalid number, try again: ");
        return value;
    }

    static void Main(string[] args)
    {
        // a) Create a DeliveryCenter
        DeliveryCenter center = new DeliveryCenter();

        // b, c) Read three shipments and add them
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"Enter Shipment {i} Data");
            string code = ReadText("Tracking Code: ");
            string desc = ReadText("Description: ");
            double weight = ReadDouble("Weight: ");
            decimal fee = ReadDecimal("Delivery Fee: ");
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            int building = ReadInt("Building Number: ");

            DeliveryAddress address = new DeliveryAddress(city, street, building);
            Shipment shipment = new Shipment(code, desc, weight, fee, address);

            if (center.AddShipment(shipment))
                Console.WriteLine("\nShipment added successfully.\n");
            else
                Console.WriteLine("\nDelivery center is full.\n");
        }

        // d) Print all shipments using the integer indexer
        Console.WriteLine("--- All Shipments ---");
        for (int i = 0; i < 3; i++)
        {
            center[i].PrintShipment();
            Console.WriteLine();
        }

        // e, f, g) Search by tracking code using the string indexer
        string search = ReadText("Enter a tracking code to search: ");
        Shipment found = center[search];

        if (found.TrackingCode != null)
            Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
        else
            Console.WriteLine("Shipment not found.");

        // h) Struct copy behavior
        Console.WriteLine("\n--- Struct Copy Test ---");
        DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        DeliveryAddress copy = original;     // copies the value
        copy.Street = "Makram Ebeid Street"; // modify only the copy
        copy.BuildingNumber = 20;

        Console.WriteLine($"Original Address: {original.GetFullAddress()}");
        Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");

        Console.ReadKey();
    }
}
#endregion