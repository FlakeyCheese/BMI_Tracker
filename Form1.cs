using System.Reflection.Metadata.Ecma335;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Serialization;
using System.Data.SqlClient;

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
            try// Try to set the height numeric up-down control to the height value of the first BMI record in the list
            {
                numHeight.Value = bmis[0].height;// Set the height numeric up-down control to the height value of the first BMI record in the list
            }
            catch { numHeight.Value = 1.75M; }// If there are no BMI records in the list, set the height numeric up-down control to a default value of 1.75 meters



        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            BMI temp = new BMI(numWeight.Value, numHeight.Value, datePicker.Value);// Create a new BMI object using the values from the numeric up-down controls and the date picker
            bmis.Add(temp);///saving blank records with no calculated BMI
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
                bmis = FileHelper.LoadFromFile();// Load the list of BMI objects from an XML file using the FileHelper class

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Chart chart = new Chart();
            chart.Location = new Point(700, 150); // Set the location of the chart on the form
            chart.Size = new Size(500, 300); // Set the size of the chart
            ChartArea chartArea = new ChartArea();
            chart.ChartAreas.Add(chartArea);// Add a chart area to the chart
            chartArea.AxisX.Title = "Date";// Set the title for the X-axis
            chartArea.AxisY.Title = "BMI";// Set the title for the Y-axis
            Series series = new Series
            {
                Name = "BMI",
                Color = Color.Blue,
                ChartType = SeriesChartType.Line
            };
            Series series2 = new Series
            {
                Name = "min",
                Color = Color.Green,
                ChartType = SeriesChartType.Line
            };
            Series series3 = new Series
            {
                Name = "max",
                Color = Color.Red,
                ChartType = SeriesChartType.Line
            };

            chart.Show();
            chart.Series.Add(series);// Add a series to the chart for plotting BMI values
            chart.Series.Add(series2);// Add a series to the chart for plotting minimum BMI values
            chart.Series.Add(series3);// Add a series to the chart for plotting maximum BMI values
            this.Controls.Add(chart);// Add the chart to the form's controls
             //Plot BMI values on the chart
           foreach (var bmi in bmis)
            {
                series.Points.AddXY(bmi.recordDate, bmi.bmi);
                series2.Points.AddXY(bmi.recordDate, 18.5);// Add points to the minimum BMI series
                series3.Points.AddXY(bmi.recordDate, 24.9);// Add points to the maximum BMI series
            }
        }
    }
}
