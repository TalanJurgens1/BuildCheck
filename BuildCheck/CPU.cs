namespace BuildCheck
{
    // Inherits the common Name and Price properties.
    public class CPU : ComputerComponent
    {
        public string Socket { get; set; }

        public CPU(string name, decimal price, string socket)
            : base(name, price)
        {
            Socket = socket;
        }

        public override string GetDetails()
        {
            return Name + " | Socket: " + Socket;
        }
    }
}
