
namespace OOPSession02;

public class ExpressShipment : Shipment , ITrackable , IInsurable
{
    private decimal extraFee;
    public decimal ExtraFee {
        get => extraFee; 
        set 
        {
            if(value >= 0M)
            {
                extraFee = value;
            }
        } 
    }
    public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5m) + ExtraFee;

    public override decimal EstimatedCostAbst => DeliveryFee + ExtraFee + ((decimal)Weight * 10M);

    public ExpressShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipmentAbst()
    {
        Console.WriteLine("----- Express Shipment -----");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} kg");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:F2}");
        Console.WriteLine($"Express Fee   : {ExtraFee:F2}");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost Abstract: {EstimatedCostAbst:F2}");
        Console.WriteLine("----------------------------");
    }

    string ITrackable.GetTrackingStatus()
    {
        return $"Express Shipment {TrackingCode} is Out for Delivery.";
    }

    decimal IInsurable.CalculateInsurance()
    {
        return EstimatedCostAbst * 0.08M;
    }
}
