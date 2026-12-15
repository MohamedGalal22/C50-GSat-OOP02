namespace OOPSession02
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string destinationCountry,
            decimal customsFee,
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination) : base(destinationCountry, customsFee, trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Generating Priority Customs Report...");
        }
    }
}
