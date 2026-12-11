namespace OOPSession02;

internal class Helper
{
    public static (string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination) ReadBaseShipmentData()
    {
        Console.Write("Tracking Code: ");
        string trackingCode = Console.ReadLine() ?? string.Empty;

        Console.Write("Description: ");
        string description = Console.ReadLine() ?? string.Empty;

        Console.Write("Weight (kg): ");
        double weight = double.TryParse(Console.ReadLine(), out double parsedWeight) ? parsedWeight : 1.0;

        Console.Write("Delivery Fee: ");
        decimal deliveryFee = decimal.TryParse(Console.ReadLine(), out decimal parsedFee) ? parsedFee : 50m;

        Console.Write("City: ");
        string city = Console.ReadLine() ?? string.Empty;

        Console.Write("Street: ");
        string street = Console.ReadLine() ?? string.Empty;

        Console.Write("Building Number: ");
        int buildingNumber = int.TryParse(Console.ReadLine(), out int parsedBuilding) ? parsedBuilding : 1;

        DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);
        return (trackingCode, description, weight, deliveryFee, destination);
    }
}
