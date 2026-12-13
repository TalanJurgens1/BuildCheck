namespace BuildCheck
{
    // Inherits the common Name and Price properties.
    public class Motherboard : ComputerComponent
    {
        public string Socket { get; set; }
        public string RamGeneration { get; set; }

        public Motherboard(string name, decimal price, string socket, string ramGeneration)
            : base(name, price)
        {
            Socket = socket;
            RamGeneration = ramGeneration;
        }

        public override string GetDetails()
        {
            return Name + " | Socket: " + Socket + " | RAM: " + RamGeneration;
        }
    }
}
