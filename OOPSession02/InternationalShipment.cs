

namespace OOPSession02;

internal class InternationalShipment : Shipment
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


}
