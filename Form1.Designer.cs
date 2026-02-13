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
            numHeight.Location = new Point(201, 57);
            numHeight.Name = "numHeight";
            numHeight.Size = new Size(120, 35);
            numHeight.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 59);
            label1.Name = "label1";
            label1.Size = new Size(168, 30);
            label1.TabIndex = 1;
            label1.Text = "Height in Meters";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(58, 116);
            label2.Name = "label2";
            label2.Size = new Size(132, 30);
            label2.TabIndex = 1;
            label2.Text = "Weight in Kg";
            // 
            // numWeight
            // 
            numWeight.DecimalPlaces = 2;
            numWeight.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numWeight.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numWeight.Location = new Point(201, 116);
            numWeight.Name = "numWeight";
            numWeight.Size = new Size(120, 35);
            numWeight.TabIndex = 0;
            // 
            // datePicker
            // 
            datePicker.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            datePicker.Location = new Point(201, 181);
            datePicker.Name = "datePicker";
            datePicker.Size = new Size(200, 35);
            datePicker.TabIndex = 2;
            datePicker.Value = new DateTime(2026, 2, 13, 15, 50, 19, 0);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(27, 186);
            label3.Name = "label3";
            label3.Size = new Size(163, 30);
            label3.TabIndex = 1;
            label3.Text = "Date of Reading";
            // 
            // btnCalc
            // 
            btnCalc.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalc.Location = new Point(201, 249);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(123, 39);
            btnCalc.TabIndex = 3;
            btnCalc.Text = "Calculate";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(27, 336);
            label4.Name = "label4";
            label4.Size = new Size(124, 30);
            label4.TabIndex = 1;
            label4.Text = "Today's BMI";
            // 
            // lblBMI
            // 
            lblBMI.AutoSize = true;
            lblBMI.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBMI.Location = new Point(201, 336);
            lblBMI.Name = "lblBMI";
            lblBMI.Size = new Size(24, 30);
            lblBMI.TabIndex = 1;
            lblBMI.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCalc);
            Controls.Add(datePicker);
            Controls.Add(label4);
            Controls.Add(lblBMI);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numWeight);
            Controls.Add(numHeight);
            Name = "Form1";
            Text = "Form1";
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
