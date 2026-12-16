
namespace OOPSession02;

public class StandardShipment : Shipment , ITrackable , IInsurable
{
    public StandardShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override decimal EstimatedCostAbst => DeliveryFee + ((decimal)Weight * 5M);

    public override void PrintShipmentAbst()
    {
        Console.WriteLine("----- Standard Shipment -----");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} kg");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:F2}");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost Abstract: {EstimatedCostAbst:F2}");
        Console.WriteLine("-------------------------------");
    }

    decimal IInsurable.CalculateInsurance()
    {
        return EstimatedCostAbst * 0.05M;
    }

    string ITrackable.GetTrackingStatus()
    {
        return $"Standard Shipment {TrackingCode} is Ready.";
    }
}
