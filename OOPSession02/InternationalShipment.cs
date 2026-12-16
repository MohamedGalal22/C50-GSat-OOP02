

namespace OOPSession02;

public class InternationalShipment : Shipment , ITrackable , IInsurable
{
    private string destinationCountry = default!;
    private decimal customsFee;
    public string DestinationCountry {
        get => destinationCountry;
        set 
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                destinationCountry = value;
            }   
        }
    }

    public decimal CustomsFee 
    {
        get => customsFee;
        set
        {
            if(value >= 0M)
            {
                customsFee = value;
            }
        }
    }

    override public decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5M) + CustomsFee;

    public override decimal EstimatedCostAbst => DeliveryFee + CustomsFee + ((decimal)Weight * 15M);

    public InternationalShipment(
        string destinationCountry,
        decimal customsFee,
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee:C}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:C}");
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("Customs Report for International Shipment");
    }

    public override void PrintShipmentAbst()
    {
        Console.WriteLine("----- International Shipment -----");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} kg");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:F2}");
        Console.WriteLine($"Customs Fee   : {CustomsFee:F2}");
        Console.WriteLine($"Country       : {DestinationCountry}");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost Abstract: {EstimatedCostAbst:F2}");
        Console.WriteLine("----------------------------------");
    }

    string ITrackable.GetTrackingStatus()
    {
        return $"International Shipment {TrackingCode} has been Delivered.";
    }

    decimal IInsurable.CalculateInsurance()
    {
        return EstimatedCostAbst * 0.12M;
    }
}
