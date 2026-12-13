namespace BuildCheck
{
    // Inherits the common Name and Price properties.
    public class Storage : ComputerComponent
    {
        public int CapacityGB { get; set; }

        public Storage(string name, decimal price, int capacityGB)
            : base(name, price)
        {
            CapacityGB = capacityGB;
        }

        public override string GetDetails()
        {
            return Name + " | " + CapacityGB + " GB storage";
        }
    }
}
