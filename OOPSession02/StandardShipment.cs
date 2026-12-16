
namespace OOPSession02;

public class StandardShipment : Shipment
{
    public StandardShipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override decimal EstimatedCostAbst { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public override void PrintShipmentAbst()
    {
        throw new NotImplementedException();
    }
}
