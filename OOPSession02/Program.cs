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
            // 3. Create one StandardShipment
            StandardShipment standardShipment = new StandardShipment("STD-101",
            "Books and Stationery",
            2.5,
            40m,
            new DeliveryAddress("Cairo", "Tahrir Street", 12));
            // 4. Create one ExpressShipment
            ExpressShipment expressShipment = new ExpressShipment(
                "EXP-202",
                "Laptop Charger",
                1.2,
                60m,
                new DeliveryAddress("Alexandria", "Fouad Street", 8),
                25m);

            // 5. Create one InternationalShipment
            InternationalShipment internationalShipment = new InternationalShipment(
                "United Arab Emirates",
                75m,
                "INT-303",
                "Electronics Sample",
                3.0,
                150m,
                new DeliveryAddress("Dubai", "Sheikh Zayed Road", 45));

            // 6. Read all shipment data from the user.
            Console.WriteLine("Enter shipment details:");


        }
    }
}
