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

        }
    }
}
