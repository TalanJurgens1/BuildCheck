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

        // Visual Studio manages the form layout in this file.
        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cpuBox = new System.Windows.Forms.ComboBox();
            this.motherboardBox = new System.Windows.Forms.ComboBox();
            this.ramBox = new System.Windows.Forms.ComboBox();
            this.calculateButton = new System.Windows.Forms.Button();
            this.totalLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(25, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "BuildCheck";
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 85);
            this.label1.Name = "label1";
            this.label1.TabIndex = 1;
            this.label1.Text = "CPU";
            //
            // cpuBox
            //
            this.cpuBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cpuBox.FormattingEnabled = true;
            this.cpuBox.Location = new System.Drawing.Point(170, 82);
            this.cpuBox.Name = "cpuBox";
            this.cpuBox.Size = new System.Drawing.Size(280, 23);
            this.cpuBox.TabIndex = 2;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 140);
            this.label2.Name = "label2";
            this.label2.TabIndex = 3;
            this.label2.Text = "Motherboard";
            //
            // motherboardBox
            //
            this.motherboardBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.motherboardBox.FormattingEnabled = true;
            this.motherboardBox.Location = new System.Drawing.Point(170, 137);
            this.motherboardBox.Name = "motherboardBox";
            this.motherboardBox.Size = new System.Drawing.Size(280, 23);
            this.motherboardBox.TabIndex = 4;
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 195);
            this.label3.Name = "label3";
            this.label3.TabIndex = 5;
            this.label3.Text = "RAM";
            //
            // ramBox
            //
            this.ramBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ramBox.FormattingEnabled = true;
            this.ramBox.Location = new System.Drawing.Point(170, 192);
            this.ramBox.Name = "ramBox";
            this.ramBox.Size = new System.Drawing.Size(280, 23);
            this.ramBox.TabIndex = 6;
            //
            // calculateButton
            //
            this.calculateButton.Location = new System.Drawing.Point(170, 250);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(150, 38);
            this.calculateButton.TabIndex = 7;
            this.calculateButton.Text = "Calculate Total";
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Click += new System.EventHandler(this.calculateButton_Click);
            //
            // totalLabel
            //
            this.totalLabel.AutoSize = true;
            this.totalLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.totalLabel.Location = new System.Drawing.Point(170, 315);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.TabIndex = 8;
            this.totalLabel.Text = "Total: $0.00";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 380);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cpuBox);
            this.Controls.Add(this.motherboardBox);
            this.Controls.Add(this.ramBox);
            this.Controls.Add(this.calculateButton);
            this.Controls.Add(this.totalLabel);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BuildCheck";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cpuBox;
        private System.Windows.Forms.ComboBox motherboardBox;
        private System.Windows.Forms.ComboBox ramBox;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Label totalLabel;
    }
}
