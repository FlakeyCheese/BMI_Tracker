using System.Xml.Serialization;

namespace BMI_Tracker
{
    public partial class Form1 : Form
    {
        private List<BMI> bmis = new List<BMI>();// List to store BMI records

        public Form1()
        {
            InitializeComponent();            
            datePicker.Value = DateTime.Today;// Set the date picker to the current date when the form initializes
            LoadBMIData();// Load existing BMI data from file when the form initializes
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            BMI temp = new BMI(numWeight.Value, numHeight.Value, datePicker.Value);// Create a new BMI object using the values from the numeric up-down controls and the date picker
            bmis.Add(temp);
            lblBMI.Text = temp.bmi.ToString();// Update the BMI label to display the calculated BMI value
            try
            {
                FileHelper.SaveToFile(bmis);// Save the list of BMI objects to an XML file using the FileHelper class
                MessageBox.Show("Data saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }      
        
        private void LoadBMIData()// Method to load BMI data from file when the form initializes
        {
            try
            {
                bmis=  FileHelper.LoadFromFile();// Load the list of BMI objects from an XML file using the FileHelper class

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
