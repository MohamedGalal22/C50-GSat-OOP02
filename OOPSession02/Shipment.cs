
namespace OOPSession02;

public abstract class Shipment
{
    private string trackingCode = default!;
    private string description = default!;
    private double weight;
    private decimal deliveryFee;

    public string TrackingCode
    {
        get => trackingCode!;
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                trackingCode = value;
            }
        }
    }
    public string Description
    {
        get => description!;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                description = value;
            }
        }
    }
    public double Weight
    {
        get => weight;
        set
        {
            if (value > 0)
            {
                weight = value;
            }
        }
    }
    public decimal DeliveryFee
    {
        get => deliveryFee;
        private set
        {
            if (value > 0)
            {
                deliveryFee = value;
            }
        }
    }
    public DeliveryAddress Destination { get; private set; }

    public virtual decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5M);

    public abstract decimal EstimatedCostAbst { get;}

    public abstract void PrintShipmentAbst();

    protected Shipment(string trackingCode)
    {
        TrackingCode = trackingCode;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50M;
        Destination = new DeliveryAddress("New York", "5th Avenue", 123); // Composition Relationship:
                                                                          // Shipment Consists of DeliveryAddress
    }

    protected Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination) : this(trackingCode)
    {
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            DeliveryFee = newFee;
        }
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine("----- Shipment Details -----");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} kg");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:F2}");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:F2}");
        Console.WriteLine($"Estimated Cost Abst: {EstimatedCostAbst:F2}");
        Console.WriteLine("----------------------------");
    }

    public void UpdateWeight(double newWeight)
    {
        if (newWeight > 0)
        {
            Weight = newWeight;
        }
    }

    public void UpdateWeight(double newWeight,double extraPackingWeight)
    {
        if(newWeight > 0 && extraPackingWeight >= 0)
        {
            Weight = newWeight + extraPackingWeight;
        }
    }
   


}
