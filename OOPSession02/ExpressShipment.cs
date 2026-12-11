
namespace OOPSession02;

internal class ExpressShipment : Shipment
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
}
