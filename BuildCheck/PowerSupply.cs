namespace BuildCheck
{
    // Inherits the common Name and Price properties.
    public class PowerSupply : ComputerComponent
    {
        public int Wattage { get; set; }

        public PowerSupply(string name, decimal price, int wattage)
            : base(name, price)
        {
            Wattage = wattage;
        }

        public override string GetDetails()
        {
            return Name + " | " + Wattage + " watts";
        }
    }
}
