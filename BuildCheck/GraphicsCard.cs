namespace BuildCheck
{
    // Inherits the common Name and Price properties.
    public class GraphicsCard : ComputerComponent
    {
        public int VideoMemoryGB { get; set; }

        public GraphicsCard(string name, decimal price, int videoMemoryGB)
            : base(name, price)
        {
            VideoMemoryGB = videoMemoryGB;
        }

        public override string GetDetails()
        {
            return Name + " | " + VideoMemoryGB + " GB video memory";
        }
    }
}
