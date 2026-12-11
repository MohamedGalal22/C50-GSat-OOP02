
namespace OOPSession02;

internal class DeliveryCenter
{
    private Shipment[] shipments;
    private string centerName = default!;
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
            foreach (var shipment in shipments)
            {
                if (shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }
            return default!;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipments == null || string.IsNullOrWhiteSpace(shipment.TrackingCode))
        {
            return false;
        }

        for (int i = 0; i < shipments.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
            {
                shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

    public bool RemoveShipment(Shipment shipment)
    {
        if (shipments == null || string.IsNullOrWhiteSpace(shipment.TrackingCode))
        {
            return false;
        }

        for (int i = 0; i < shipments.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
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
                Console.WriteLine($"[Ship [{i}]");
                shipments[i].PrintShipment();
                hasAnyShipment = true;
            }
        }

        if (!hasAnyShipment)
        {
            Console.WriteLine("No shipments currently stored.");
        }
    }
}
