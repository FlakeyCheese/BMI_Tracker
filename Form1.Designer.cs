namespace BMI_Tracker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            numHeight = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            numWeight = new NumericUpDown();
            datePicker = new DateTimePicker();
            label3 = new Label();
            btnCalc = new Button();
            label4 = new Label();
            lblBMI = new Label();
            ((System.ComponentModel.ISupportInitialize)numHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numWeight).BeginInit();
            SuspendLayout();
            // 
            // numHeight
            // 
            numHeight.DecimalPlaces = 2;
            numHeight.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numHeight.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numHeight.Location = new Point(321, 79);
            numHeight.Margin = new Padding(3, 4, 3, 4);
            numHeight.Name = "numHeight";
            numHeight.Size = new Size(137, 42);
            numHeight.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 79);
            label1.Name = "label1";
            label1.Size = new Size(214, 37);
            label1.TabIndex = 1;
            label1.Text = "Height in Meters";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(66, 155);
            label2.Name = "label2";
            label2.Size = new Size(170, 37);
            label2.TabIndex = 1;
            label2.Text = "Weight in Kg";
            // 
            // numWeight
            // 
            numWeight.DecimalPlaces = 2;
            numWeight.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numWeight.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numWeight.Location = new Point(321, 155);
            numWeight.Margin = new Padding(3, 4, 3, 4);
            numWeight.Name = "numWeight";
            numWeight.Size = new Size(137, 42);
            numWeight.TabIndex = 0;
            // 
            // datePicker
            // 
            datePicker.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            datePicker.Location = new Point(321, 243);
            datePicker.Margin = new Padding(3, 4, 3, 4);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(285, 42);
            datePicker.TabIndex = 2;
            datePicker.Value = new DateTime(2026, 2, 13, 15, 50, 19, 0);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(31, 248);
            label3.Name = "label3";
            label3.Size = new Size(208, 37);
            label3.TabIndex = 1;
            label3.Text = "Date of Reading";
            // 
            // btnCalc
            // 
            btnCalc.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalc.Location = new Point(321, 337);
            btnCalc.Margin = new Padding(3, 4, 3, 4);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(141, 52);
            btnCalc.TabIndex = 3;
            btnCalc.Text = "Calculate";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(31, 448);
            label4.Name = "label4";
            label4.Size = new Size(157, 37);
            label4.TabIndex = 1;
            label4.Text = "Today's BMI";
            // 
            // lblBMI
            // 
            lblBMI.AutoSize = true;
            lblBMI.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBMI.Location = new Point(321, 448);
            lblBMI.Name = "lblBMI";
            lblBMI.Size = new Size(32, 37);
            lblBMI.TabIndex = 1;
            lblBMI.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1306, 600);
            Controls.Add(btnCalc);
            Controls.Add(datePicker);
            Controls.Add(label4);
            Controls.Add(lblBMI);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numWeight);
            Controls.Add(numHeight);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numWeight).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numHeight;
        private Label label1;
        private Label label2;
        private NumericUpDown numWeight;
        private DateTimePicker datePicker;
        private Label label3;
        private Button btnCalc;
        private Label label4;
        public Label lblBMI;
    }
}
