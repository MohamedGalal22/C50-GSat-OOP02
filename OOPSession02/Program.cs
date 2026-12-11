namespace OOPSession02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01 : Theoretical Questions
            #region Question 1

            //a) What is the difference between a class and a struct?
            //Answer: A class is a reference type, while a struct is a value type.
            //Classes support inheritance and polymorphism, while structs do not.
            //Classes are allocated on the heap, while structs are allocated on the stack.

            //b) Why are classes more suitable than structs for large applications?
            //Answer: Classes are more suitable for large applications because they support inheritance and polymorphism,
            //allowing for better code organization and reusability.
            //also Classes are allocated on the heap, while structs are allocated on the stack.
            //Additionally, classes can be null, which provides more flexibility in handling scenarios where an object might not exist.  

            #endregion

            #region Question 2
            //a) Which class is the parent class?
            //Answer: Shipment is the parent class.
            //b) Which class is the child class?
            //Answer : ExpressShipment is the child class.
            //c) What members are inherited by ExpressShipment?
            //Answer : TrackingCode.
            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //Answer : Inheritance promotes code reusability and maintainability,allowing for a cleaner and more organized codebase.
            #endregion

            //5. In Main
            // 1,2. Create a DeliveryCenter.
            Console.Write("Enter Delivery Center Name: ");
            string inputName = Console.ReadLine() ?? string.Empty;
            DeliveryCenter center = new DeliveryCenter(inputName);
            Console.WriteLine($"Delivery center created: {center.CenterName}");
            // 3,6. Create one StandardShipment
            Console.WriteLine("\n=== Enter Standard Shipment Data ===");
            var stdShipment = Helper.ReadBaseShipmentData();
            StandardShipment standardShipment = new StandardShipment(
                stdShipment.trackingCode,
                stdShipment.description,
                stdShipment.weight,
                stdShipment.deliveryFee,
                stdShipment.destination);
            // 4,6. Create one ExpressShipment
            Console.WriteLine("\n=== Enter Express Shipment Data ===");
            var expData = Helper.ReadBaseShipmentData();
            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.TryParse(Console.ReadLine(), out decimal parsedExtraFee) ? parsedExtraFee : 0m;

            ExpressShipment expressShipment = new ExpressShipment(
                expData.trackingCode,
                expData.description,
                expData.weight,
                expData.deliveryFee,
                expData.destination,
                extraFee);

            // 5,6. Create one InternationalShipment
            Console.WriteLine("\n=== Enter International Shipment Data ===");
            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine() ?? string.Empty;

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.TryParse(Console.ReadLine(), out decimal parsedCustomsFee) ? parsedCustomsFee : 0m;

            var intlData = Helper.ReadBaseShipmentData();

            InternationalShipment internationalShipment = new InternationalShipment(
                destinationCountry,
                customsFee,
                intlData.trackingCode,
                intlData.description,
                intlData.weight,
                intlData.deliveryFee,
                intlData.destination);


            // 7. Add all shipments to the DeliveryCenter
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            // 8. Print all shipments.
            center.PrintAllShipments();

            // 9.Search for a shipment using the existing tracking code indexer.
            Console.Write("Enter Tracking Code to Search: ");
            string searchTrackingCode = Console.ReadLine() ?? string.Empty;
            Shipment foundShipment = center[searchTrackingCode];
            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }

            // 10. Remove one shipment using its tracking code
            Console.Write("\nEnter a tracking code to remove: ");
            string removeCode = Console.ReadLine() ?? string.Empty;

            bool removed = center.RemoveShipment(removeCode);
            Console.WriteLine(removed
                ? $"Shipment '{removeCode}' removed successfully."
                : $"Shipment '{removeCode}' not found or could not be removed.");

            // 11. Print the remaining shipments
            Console.WriteLine("\n=== Remaining Shipments ===");
            center.PrintAllShipments();
        }
    }
}
