namespace BuildCheck
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // The Visual Studio designer manages this layout.
        private void InitializeComponent()
        {
            titleLabel = new System.Windows.Forms.Label();
            subtitleLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            cpuBox = new System.Windows.Forms.ComboBox();
            label2 = new System.Windows.Forms.Label();
            motherboardBox = new System.Windows.Forms.ComboBox();
            label3 = new System.Windows.Forms.Label();
            ramBox = new System.Windows.Forms.ComboBox();
            label4 = new System.Windows.Forms.Label();
            graphicsBox = new System.Windows.Forms.ComboBox();
            label5 = new System.Windows.Forms.Label();
            storageBox = new System.Windows.Forms.ComboBox();
            label6 = new System.Windows.Forms.Label();
            powerBox = new System.Windows.Forms.ComboBox();
            calculateButton = new System.Windows.Forms.Button();
            totalLabel = new System.Windows.Forms.Label();
            detailsTitleLabel = new System.Windows.Forms.Label();
            detailsLabel = new System.Windows.Forms.Label();
            compatibilityTitleLabel = new System.Windows.Forms.Label();
            compatibilityLabel = new System.Windows.Forms.Label();
            scopeLabel = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            titleLabel.Location = new System.Drawing.Point(25, 20);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new System.Drawing.Size(400, 42);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "BuildCheck";
            // 
            // subtitleLabel
            // 
            subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            subtitleLabel.Location = new System.Drawing.Point(28, 65);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new System.Drawing.Size(450, 26);
            subtitleLabel.TabIndex = 1;
            subtitleLabel.Text = "PC Build Planner";
            // 
            // label1
            // 
            label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            label1.Location = new System.Drawing.Point(28, 118);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(130, 24);
            label1.TabIndex = 2;
            label1.Text = "CPU";
            // 
            // cpuBox
            // 
            cpuBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cpuBox.FormattingEnabled = true;
            cpuBox.Location = new System.Drawing.Point(165, 115);
            cpuBox.Name = "cpuBox";
            cpuBox.Size = new System.Drawing.Size(285, 23);
            cpuBox.TabIndex = 3;
            cpuBox.SelectedIndexChanged += PartChanged;
            // 
            // label2
            // 
            label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            label2.Location = new System.Drawing.Point(28, 178);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(130, 24);
            label2.TabIndex = 4;
            label2.Text = "Motherboard";
            // 
            // motherboardBox
            // 
            motherboardBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            motherboardBox.FormattingEnabled = true;
            motherboardBox.Location = new System.Drawing.Point(165, 175);
            motherboardBox.Name = "motherboardBox";
            motherboardBox.Size = new System.Drawing.Size(285, 23);
            motherboardBox.TabIndex = 5;
            motherboardBox.SelectedIndexChanged += PartChanged;
            // 
            // label3
            // 
            label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            label3.Location = new System.Drawing.Point(28, 238);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(130, 24);
            label3.TabIndex = 6;
            label3.Text = "RAM";
            // 
            // ramBox
            // 
            ramBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            ramBox.FormattingEnabled = true;
            ramBox.Location = new System.Drawing.Point(165, 235);
            ramBox.Name = "ramBox";
            ramBox.Size = new System.Drawing.Size(285, 23);
            ramBox.TabIndex = 7;
            ramBox.SelectedIndexChanged += PartChanged;
            // 
            // label4
            // 
            label4.Font = new System.Drawing.Font("Segoe UI", 10F);
            label4.Location = new System.Drawing.Point(28, 298);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(130, 24);
            label4.TabIndex = 8;
            label4.Text = "Graphics card";
            // 
            // graphicsBox
            // 
            graphicsBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            graphicsBox.FormattingEnabled = true;
            graphicsBox.Location = new System.Drawing.Point(165, 295);
            graphicsBox.Name = "graphicsBox";
            graphicsBox.Size = new System.Drawing.Size(285, 23);
            graphicsBox.TabIndex = 9;
            graphicsBox.SelectedIndexChanged += PartChanged;
            // 
            // label5
            // 
            label5.Font = new System.Drawing.Font("Segoe UI", 10F);
            label5.Location = new System.Drawing.Point(28, 358);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(130, 24);
            label5.TabIndex = 10;
            label5.Text = "Storage";
            // 
            // storageBox
            // 
            storageBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            storageBox.FormattingEnabled = true;
            storageBox.Location = new System.Drawing.Point(165, 355);
            storageBox.Name = "storageBox";
            storageBox.Size = new System.Drawing.Size(285, 23);
            storageBox.TabIndex = 11;
            storageBox.SelectedIndexChanged += PartChanged;
            // 
            // label6
            // 
            label6.Font = new System.Drawing.Font("Segoe UI", 10F);
            label6.Location = new System.Drawing.Point(28, 418);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(130, 24);
            label6.TabIndex = 12;
            label6.Text = "Power supply";
            // 
            // powerBox
            // 
            powerBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            powerBox.FormattingEnabled = true;
            powerBox.Location = new System.Drawing.Point(165, 415);
            powerBox.Name = "powerBox";
            powerBox.Size = new System.Drawing.Size(285, 23);
            powerBox.TabIndex = 13;
            powerBox.SelectedIndexChanged += PartChanged;
            // 
            // calculateButton
            // 
            calculateButton.Location = new System.Drawing.Point(165, 482);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new System.Drawing.Size(160, 38);
            calculateButton.TabIndex = 14;
            calculateButton.Text = "Calculate Total";
            calculateButton.UseVisualStyleBackColor = true;
            calculateButton.Click += calculateButton_Click;
            // 
            // totalLabel
            // 
            totalLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            totalLabel.Location = new System.Drawing.Point(490, 110);
            totalLabel.Name = "totalLabel";
            totalLabel.Size = new System.Drawing.Size(330, 40);
            totalLabel.TabIndex = 15;
            totalLabel.Text = "Total: $0.00";
            // 
            // detailsTitleLabel
            // 
            detailsTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            detailsTitleLabel.Location = new System.Drawing.Point(490, 175);
            detailsTitleLabel.Name = "detailsTitleLabel";
            detailsTitleLabel.Size = new System.Drawing.Size(330, 28);
            detailsTitleLabel.TabIndex = 16;
            detailsTitleLabel.Text = "Selected part details";
            // 
            // detailsLabel
            // 
            detailsLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            detailsLabel.Location = new System.Drawing.Point(490, 210);
            detailsLabel.Name = "detailsLabel";
            detailsLabel.Size = new System.Drawing.Size(325, 85);
            detailsLabel.TabIndex = 17;
            detailsLabel.Text = "Choose a part to view its details.";
            // 
            // compatibilityTitleLabel
            // 
            compatibilityTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            compatibilityTitleLabel.Location = new System.Drawing.Point(490, 305);
            compatibilityTitleLabel.Name = "compatibilityTitleLabel";
            compatibilityTitleLabel.Size = new System.Drawing.Size(330, 28);
            compatibilityTitleLabel.TabIndex = 18;
            compatibilityTitleLabel.Text = "Compatibility checks";
            // 
            // compatibilityLabel
            // 
            compatibilityLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            compatibilityLabel.Location = new System.Drawing.Point(490, 340);
            compatibilityLabel.Name = "compatibilityLabel";
            compatibilityLabel.Size = new System.Drawing.Size(325, 140);
            compatibilityLabel.TabIndex = 19;
            compatibilityLabel.Text = "Choose parts to check.";
            // 
            // scopeLabel
            // 
            scopeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            scopeLabel.Location = new System.Drawing.Point(490, 495);
            scopeLabel.Name = "scopeLabel";
            scopeLabel.Size = new System.Drawing.Size(325, 55);
            scopeLabel.TabIndex = 20;
            scopeLabel.Text = "Checks cover CPU socket and RAM generation only.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(850, 615);
            Controls.Add(titleLabel);
            Controls.Add(subtitleLabel);
            Controls.Add(label1);
            Controls.Add(cpuBox);
            Controls.Add(label2);
            Controls.Add(motherboardBox);
            Controls.Add(label3);
            Controls.Add(ramBox);
            Controls.Add(label4);
            Controls.Add(graphicsBox);
            Controls.Add(label5);
            Controls.Add(storageBox);
            Controls.Add(label6);
            Controls.Add(powerBox);
            Controls.Add(calculateButton);
            Controls.Add(totalLabel);
            Controls.Add(detailsTitleLabel);
            Controls.Add(detailsLabel);
            Controls.Add(compatibilityTitleLabel);
            Controls.Add(compatibilityLabel);
            Controls.Add(scopeLabel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "BuildCheck";
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cpuBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox motherboardBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox ramBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox graphicsBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox storageBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox powerBox;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Label detailsTitleLabel;
        private System.Windows.Forms.Label detailsLabel;
        private System.Windows.Forms.Label compatibilityTitleLabel;
        private System.Windows.Forms.Label compatibilityLabel;
        private System.Windows.Forms.Label scopeLabel;
    }
}
