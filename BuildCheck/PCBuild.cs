using System.Collections.Generic;

namespace BuildCheck
{
    // Stores the selected parts and performs the build calculations.
    public class PCBuild
    {
        public CPU Processor { get; set; }
        public Motherboard Board { get; set; }
        public RAM Memory { get; set; }
        public GraphicsCard Graphics { get; set; }
        public Storage Drive { get; set; }
        public PowerSupply Power { get; set; }

        public decimal CalculateTotal()
        {
            decimal total = 0;

            // Allow the form to update even while selections are being loaded.
            if (Processor != null)
                total += Processor.Price;

            if (Board != null)
                total += Board.Price;

            if (Memory != null)
                total += Memory.Price;

            if (Graphics != null)
                total += Graphics.Price;

            if (Drive != null)
                total += Drive.Price;

            if (Power != null)
                total += Power.Price;

            return total;
        }

        public List<string> CheckCompatibility()
        {
            List<string> messages = new List<string>();

            if (Processor == null || Board == null || Memory == null ||
                Graphics == null || Drive == null || Power == null)
            {
                messages.Add("Choose a part in all six categories.");
                return messages;
            }

            // Compare the CPU socket with the motherboard socket.
            if (Processor.Socket != Board.Socket)
            {
                messages.Add("CPU socket mismatch: " + Processor.Socket
                    + " CPU / " + Board.Socket + " motherboard.");
            }

            // Compare the RAM generation with what the board supports.
            if (Memory.Generation != Board.RamGeneration)
            {
                messages.Add("RAM mismatch: " + Memory.Generation
                    + " memory / " + Board.RamGeneration + " motherboard.");
            }

            return messages;
        }
    }
}
