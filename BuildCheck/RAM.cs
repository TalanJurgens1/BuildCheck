namespace BuildCheck
{
    // Inherits the common Name and Price properties.
    public class RAM : ComputerComponent
    {
        public string Generation { get; set; }
        public int CapacityGB { get; set; }

        public RAM(string name, decimal price, string generation, int capacityGB)
            : base(name, price)
        {
            Generation = generation;
            CapacityGB = capacityGB;
        }

        public override string GetDetails()
        {
            return Name + " | " + CapacityGB + " GB | " + Generation;
        }
    }
}
