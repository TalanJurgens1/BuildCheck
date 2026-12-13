using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BuildCheck
{
    public partial class Form1 : Form
    {
        private PCBuild currentBuild = new PCBuild();

        public Form1()
        {
            InitializeComponent();
            LoadParts();

            // Start with one part selected in every category.
            cpuBox.SelectedIndex = 0;
            motherboardBox.SelectedIndex = 0;
            ramBox.SelectedIndex = 0;
            graphicsBox.SelectedIndex = 0;
            storageBox.SelectedIndex = 0;
            powerBox.SelectedIndex = 0;
        }

        private void LoadParts()
        {
            // Fictional parts and fixed sample prices keep the demo simple.
            cpuBox.Items.Add(new CPU("CPU A", 150m, "Socket A"));
            cpuBox.Items.Add(new CPU("CPU B", 200m, "Socket B"));

            motherboardBox.Items.Add(
                new Motherboard("Motherboard A", 100m, "Socket A", "DDR4"));
            motherboardBox.Items.Add(
                new Motherboard("Motherboard B", 140m, "Socket B", "DDR5"));
            motherboardBox.Items.Add(
                new Motherboard("Motherboard A Plus", 160m, "Socket A", "DDR5"));

            ramBox.Items.Add(new RAM("16 GB RAM", 40m, "DDR4", 16));
            ramBox.Items.Add(new RAM("32 GB RAM", 70m, "DDR5", 32));

            graphicsBox.Items.Add(new GraphicsCard("Graphics 8", 250m, 8));
            graphicsBox.Items.Add(new GraphicsCard("Graphics 12", 350m, 12));

            storageBox.Items.Add(new Storage("500 GB SSD", 40m, 500));
            storageBox.Items.Add(new Storage("1000 GB SSD", 70m, 1000));

            powerBox.Items.Add(new PowerSupply("650 W PSU", 60m, 650));
            powerBox.Items.Add(new PowerSupply("750 W PSU", 85m, 750));
        }

        private void PartChanged(object sender, EventArgs e)
        {
            // All six dropdowns use this event.
            ComboBox changedBox = (ComboBox)sender;
            ComputerComponent selectedPart =
                changedBox.SelectedItem as ComputerComponent;

            if (selectedPart != null)
            {
                // Polymorphism: calls the override for the actual part type.
                detailsLabel.Text = selectedPart.GetDetails();
            }

            UpdateBuild();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            UpdateBuild();
        }

        private void UpdateBuild()
        {
            // Store the selected objects in the PCBuild object.
            currentBuild.Processor = cpuBox.SelectedItem as CPU;
            currentBuild.Board = motherboardBox.SelectedItem as Motherboard;
            currentBuild.Memory = ramBox.SelectedItem as RAM;
            currentBuild.Graphics = graphicsBox.SelectedItem as GraphicsCard;
            currentBuild.Drive = storageBox.SelectedItem as Storage;
            currentBuild.Power = powerBox.SelectedItem as PowerSupply;

            totalLabel.Text = "Total: $"
                + currentBuild.CalculateTotal().ToString("0.00");

            List<string> messages = currentBuild.CheckCompatibility();

            if (messages.Count == 0)
            {
                compatibilityLabel.Text =
                    "Both checks passed.\r\n\r\nCPU socket matches."
                    + "\r\nRAM generation matches.";
                compatibilityLabel.ForeColor = Color.DarkGreen;
            }
            else
            {
                compatibilityLabel.Text = "";
                compatibilityLabel.ForeColor = Color.DarkRed;

                foreach (string message in messages)
                {
                    compatibilityLabel.Text += message + "\r\n\r\n";
                }
            }
        }
    }
}
