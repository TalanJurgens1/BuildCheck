using System;
using System.Windows.Forms;

namespace BuildCheck
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Sample choices and prices for the first version.
            cpuBox.Items.Add("CPU A - $150");
            cpuBox.Items.Add("CPU B - $200");

            motherboardBox.Items.Add("Motherboard A - $100");
            motherboardBox.Items.Add("Motherboard B - $140");

            ramBox.Items.Add("16 GB RAM - $40");
            ramBox.Items.Add("32 GB RAM - $70");

            // Index 0 selects the first item.
            cpuBox.SelectedIndex = 0;
            motherboardBox.SelectedIndex = 0;
            ramBox.SelectedIndex = 0;
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            int cpuPrice;
            int motherboardPrice;
            int ramPrice;

            // Find the price of each selected part.
            if (cpuBox.SelectedIndex == 0)
            {
                cpuPrice = 150;
            }
            else
            {
                cpuPrice = 200;
            }

            if (motherboardBox.SelectedIndex == 0)
            {
                motherboardPrice = 100;
            }
            else
            {
                motherboardPrice = 140;
            }

            if (ramBox.SelectedIndex == 0)
            {
                ramPrice = 40;
            }
            else
            {
                ramPrice = 70;
            }

            int total = cpuPrice + motherboardPrice + ramPrice;
            totalLabel.Text = "Total: $" + total.ToString("0.00");
        }

        // Next steps:
        // Add the component classes from the proposal.
        // Add graphics card, storage, and power supply choices.
        // Add CPU socket and RAM compatibility checks.
    }
}
