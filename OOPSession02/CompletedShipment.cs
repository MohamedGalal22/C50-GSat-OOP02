namespace OOPSession02
{
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override decimal EstimatedCost => base.EstimatedCost;
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost: {EstimatedCost:C}");
        }
    }
    
}
