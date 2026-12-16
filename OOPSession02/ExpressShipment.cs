
namespace OOPSession02;

public class ExpressShipment : Shipment , ITrackable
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

    public override decimal EstimatedCostAbst { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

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
        throw new NotImplementedException();
    }

    string ITrackable.GetTrackingStatus()
    {
        return $"Express Shipment {TrackingCode} is Out for Delivery.";
    }
}
