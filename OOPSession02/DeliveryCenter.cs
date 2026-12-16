
namespace OOPSession02;

public class DeliveryCenter
{
    private Shipment[] shipments;
    private string centerName = default!;
    public Driver? Driver { get; set; }  
    public string CenterName
    {
        get => centerName;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                centerName = value.Trim();
            }
        }
    }
    public DeliveryCenter(string centerName)
    {
        shipments = new Shipment[20];
        CenterName = centerName;
    }

    public DeliveryCenter(string centerName, Driver driver) : this(centerName)
    {
        Driver = driver;   // Aggregation RelatinShip: DeliveryCenter has a Driver
    }

    public Shipment this[int index]
    {
        get
        {
            if (shipments != null && index >= 0 && index < shipments.Length)
            {
                return shipments[index];
            }
            return default!;
        }
        set
        {
            if (shipments != null && index >= 0 && index < shipments.Length)
            {
                shipments[index] = value;
            }
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            if (shipments == null || string.IsNullOrWhiteSpace(trackingCode))
            {
                return null!;
            }

            foreach (var shipment in shipments)
            {
                if (shipment != null && shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }
            return null!;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipments == null || string.IsNullOrWhiteSpace(shipment.TrackingCode))
        {
            return false;
        }
        shipments ??= new Shipment[20];

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        if (shipments == null || string.IsNullOrWhiteSpace(trackingCode))
        {
            return false;
        }

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] != null && !string.IsNullOrWhiteSpace(shipments[i].TrackingCode) && string.Equals(
                shipments[i].TrackingCode.Trim(),trackingCode.Trim(),StringComparison.OrdinalIgnoreCase
                ))
            {
                shipments[i] = null!;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine($"\n=== Shipments in {CenterName} ===");

        if (shipments == null)
        {
            Console.WriteLine("No shipments available.");
            return;
        }

        bool hasAnyShipment = false;

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] != null)
            {
                Console.WriteLine($"[Ship [{i + 1}] ]");
                shipments[i].PrintShipment();
                hasAnyShipment = true;
            }
        }

        if (!hasAnyShipment)
        {
            Console.WriteLine("No shipments currently stored.");
        }
    }

    public void PrintTrackingStatuses(params ITrackable[] shipments)
    {
        foreach (var shipment in shipments)
        {
            if (shipment is not null)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
        }
    }

    public void PrintCalculateInsurance(params IInsurable[] shipments)
    {
        foreach (var shipment in shipments)
        {
            if (shipment is not null)
            {
                Console.WriteLine($"CalculateInsurance : {shipment.CalculateInsurance()}");
            }
        }
    }
}
