namespace BMI_Tracker
{
    public partial class Form1 : Form
    {
        List<BMI> bmis;
        public Form1()
        {
            InitializeComponent();
            this.bmis = new List<BMI>();
            datePicker.Value = DateTime.Today;
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            BMI temp = new BMI(numWeight.Value, numHeight.Value, datePicker.Value);
            bmis.Add(temp);
            lblBMI.Text = temp.bmi.ToString();
        }
    }
}
