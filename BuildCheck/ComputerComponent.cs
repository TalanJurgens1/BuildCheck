using System;

namespace BuildCheck
{
    // Abstract parent class shared by all six kinds of parts.
    public abstract class ComputerComponent
    {
        private decimal _price;

        public string Name { get; set; }

        public decimal Price
        {
            get
            {
                return _price;
            }
            set
            {
                // Reject invalid prices before they can affect the total.
                if (value < 0)
                {
                    throw new ArgumentException("Price cannot be negative.");
                }

                _price = value;
            }
        }

        protected ComputerComponent(string name, decimal price)
        {
            Name = name;
            Price = price;
        }

        // Each child class supplies its own description.
        public abstract string GetDetails();

        // ComboBoxes use this text to display each part.
        public override string ToString()
        {
            return Name + " - $" + Price.ToString("0.00");
        }
    }
}
