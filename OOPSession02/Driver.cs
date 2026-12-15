namespace OOPSession02
{
    public class Driver
    {
        public int DriverId { get; }
        public string FullName { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        public override string ToString()
        {
            return $"Driver [{DriverId}]: {FullName} ({PhoneNumber})";
        }
    }
}
