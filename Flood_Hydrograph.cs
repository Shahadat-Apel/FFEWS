using FMISC.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace FMISC.OtherForm
{
    public partial class Forecast_Hydrograph : Form
    {
        public Forecast_Hydrograph()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
        }
        static string appPath = Application.StartupPath;
        static string[] motherPath = File.ReadAllLines("ModelPath.txt");
        static string sht = motherPath[0];
        private void Forecast_Hydrograph_Load(object sender, EventArgs e)
        {
            var RFBoundaryStation = File.ReadAllLines(sht + @"\DatabaseSQL\Forecasting_River-Chainage_Stations.txt");
            listBox_WL.Items.Clear();
            foreach (var item in RFBoundaryStation.Skip(1))
            {
                listBox_WL.Items.Add(item.Split(',')[1]);
            }
        }

        private void listBox_WL_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime ForecastDate = TimePickerClass.textDate;
            var forecastType = TimePickerClass.texDays;
            if (forecastType == "3- Days")
            {
                var element = listBox_WL.SelectedItem;
                try
                {
                    boundaryChart.Series[0].Points.Clear();
                    boundaryChart.Series[1].Points.Clear();
                    DataTable dt = new DataTable();
                    dt.Columns.Clear();
                    dt.Rows.Clear();
                    //DataTable dt = new DataTable();
                    dt.Columns.Add("Date");
                    dt.Columns.Add("Observe");
                    dt.Columns.Add(columnName: "Forecast");
                    var dataCSV = File.ReadAllLines(motherPath[0] + @"\Output\3_Days\" + ForecastDate.ToString("yyyy_MM_dd") + @"\Flood_Hydrograph_3days\" + element + ".csv");
                    //D:\FF_ModelAutomation\FF-Model_2021\Output\5_Dyas\2022_06_03\Flood_Hydrograph_5days
                    List<double> yAxixValue = new List<double>();
                    int ii = 0;
                    foreach (var s in dataCSV.Skip(1))
                    {
                        var obs = s.Split(',');
                        if (obs[1] != "-9999" && ii < 336)
                        {
                            boundaryChart.Series[0].Points.AddXY(DateTime.Parse(obs[0]), obs[1]);
                            yAxixValue.Add(double.Parse(obs[1]));

                        }

                        if (obs[1] != "-9999" && ii >= 336)
                        {
                            boundaryChart.Series[1].Points.AddXY(DateTime.Parse(obs[0]), obs[1]);     //chartStationForecast.Series[0].Points.AddXY(obsDate[i], obsWL[i]);
                            yAxixValue.Add(double.Parse(obs[1]));
                        }
                        ii++;
                    }

                    boundaryChart.Series[2].Points.AddXY(DateTime.Parse(dataCSV[336].Split(',')[0]), Math.Floor(yAxixValue.Min()));
                    boundaryChart.Series[2].Points.AddXY(DateTime.Parse(dataCSV[336].Split(',')[0]), Math.Ceiling(yAxixValue.Max()));


                    boundaryChart.Titles[0].Text = "Station Name: " + element;

                    boundaryChart.Series[0].ChartType = SeriesChartType.Line;  // Set chart type like Bar chart, Pie chart
                    boundaryChart.Series[0].IsValueShownAsLabel = false;
                    boundaryChart.Series[0].BorderWidth = 2;
                    boundaryChart.Series[0].Color = Color.Blue;
                    boundaryChart.Series[0].MarkerSize = 6;
                    boundaryChart.Series[0].MarkerStyle = MarkerStyle.Circle;
                    boundaryChart.Series[0].MarkerColor = Color.Blue;

                    boundaryChart.Series[1].ChartType = SeriesChartType.Spline;
                    boundaryChart.Series[1].IsValueShownAsLabel = false;
                    boundaryChart.Series[1].Color = Color.Red;
                    boundaryChart.Series[1].BorderWidth = 2;
                    boundaryChart.Series[1].MarkerSize = 6;
                    boundaryChart.Series[1].MarkerStyle = MarkerStyle.Circle;
                    boundaryChart.Series[1].MarkerColor = Color.Red;


                    boundaryChart.Series[2].ChartType = SeriesChartType.Spline;
                    boundaryChart.Series[2].IsValueShownAsLabel = false;
                    boundaryChart.Series[2].Color = Color.DeepPink;
                    boundaryChart.Series[2].BorderWidth = 2;
                    boundaryChart.Series[2].MarkerSize = 6;
                    boundaryChart.Series[2].MarkerStyle = MarkerStyle.Circle;
                    //boundaryChart.Series[2].MarkerColor = Color.DeepPink;




                    boundaryChart.ChartAreas[0].AxisY.Minimum = Math.Floor(yAxixValue.Min());
                    boundaryChart.ChartAreas[0].AxisY.Maximum = Math.Ceiling(yAxixValue.Max());
                    boundaryChart.ChartAreas[0].AxisY2.Minimum = Math.Floor(yAxixValue.Min());
                    boundaryChart.ChartAreas[0].AxisY2.Maximum = Math.Ceiling(yAxixValue.Max());
                    boundaryChart.ChartAreas[0].AxisX.Title = "Date";
                    boundaryChart.ChartAreas[0].AxisY.Title = "Water Level";
                    //boundaryChart.Series[1].XValueType = ChartValueType.Date;
                    boundaryChart.Series[0].XValueType = ChartValueType.DateTime;
                    boundaryChart.Series[1].XValueType = ChartValueType.DateTime;
                }
                catch (Exception exception)
                {
                    MessageBox.Show("Model hasn't been run on " + ForecastDate + "\n Run the model on this date then \n Hydrograph will be available");

                }
            }
            else
            {
                var element = listBox_WL.SelectedItem;
                try
                {
                    boundaryChart.Series[0].Points.Clear();
                    boundaryChart.Series[1].Points.Clear();
                    DataTable dt = new DataTable();
                    dt.Columns.Clear();
                    dt.Rows.Clear();
                    //DataTable dt = new DataTable();
                    dt.Columns.Add("Date");
                    dt.Columns.Add("Observe");
                    dt.Columns.Add(columnName: "Forecast");
                    var dataCSV = File.ReadAllLines(motherPath[0] + @"\Output\5_Days\" + ForecastDate.ToString("yyyy_MM_dd") + @"\Flood_Hydrograph_5days\" + element + ".csv");
                    //D:\FF_ModelAutomation\FF-Model_2021\Output\5_Dyas\2022_06_03\Flood_Hydrograph_5days
                    List<double> yAxixValue = new List<double>();
                    int ii = 0;
                    foreach (var s in dataCSV.Skip(1))
                    {
                        var obs = s.Split(',');
                        if (obs[1] != "-9999" && ii < 336)
                        {
                            boundaryChart.Series[0].Points.AddXY(DateTime.Parse(obs[0]), obs[1]);
                            yAxixValue.Add(double.Parse(obs[1]));

                        }

                        if (obs[1] != "-9999" && ii >= 336)
                        {
                            boundaryChart.Series[1].Points.AddXY(DateTime.Parse(obs[0]), obs[1]);     //chartStationForecast.Series[0].Points.AddXY(obsDate[i], obsWL[i]);
                            yAxixValue.Add(double.Parse(obs[1]));
                        }
                        ii++;
                    }

                    boundaryChart.Series[2].Points.AddXY(DateTime.Parse(dataCSV[336].Split(',')[0]), Math.Floor(yAxixValue.Min()));
                    boundaryChart.Series[2].Points.AddXY(DateTime.Parse(dataCSV[336].Split(',')[0]), Math.Ceiling(yAxixValue.Max()));


                    boundaryChart.Titles[0].Text = "Station Name: " + element;

                    boundaryChart.Series[0].ChartType = SeriesChartType.Line;  // Set chart type like Bar chart, Pie chart
                    boundaryChart.Series[0].IsValueShownAsLabel = false;
                    boundaryChart.Series[0].BorderWidth = 2;
                    boundaryChart.Series[0].Color = Color.Blue;
                    boundaryChart.Series[0].MarkerSize = 6;
                    boundaryChart.Series[0].MarkerStyle = MarkerStyle.Circle;
                    boundaryChart.Series[0].MarkerColor = Color.Blue;

                    boundaryChart.Series[1].ChartType = SeriesChartType.Spline;
                    boundaryChart.Series[1].IsValueShownAsLabel = false;
                    boundaryChart.Series[1].Color = Color.Red;
                    boundaryChart.Series[1].BorderWidth = 2;
                    boundaryChart.Series[1].MarkerSize = 6;
                    boundaryChart.Series[1].MarkerStyle = MarkerStyle.Circle;
                    boundaryChart.Series[1].MarkerColor = Color.Red;


                    boundaryChart.Series[2].ChartType = SeriesChartType.Spline;
                    boundaryChart.Series[2].IsValueShownAsLabel = false;
                    boundaryChart.Series[2].Color = Color.DeepPink;
                    boundaryChart.Series[2].BorderWidth = 2;
                    boundaryChart.Series[2].MarkerSize = 6;
                    boundaryChart.Series[2].MarkerStyle = MarkerStyle.Circle;
                    //boundaryChart.Series[2].MarkerColor = Color.DeepPink;




                    boundaryChart.ChartAreas[0].AxisY.Minimum = Math.Floor(yAxixValue.Min());
                    boundaryChart.ChartAreas[0].AxisY.Maximum = Math.Ceiling(yAxixValue.Max());
                    boundaryChart.ChartAreas[0].AxisY2.Minimum = Math.Floor(yAxixValue.Min());
                    boundaryChart.ChartAreas[0].AxisY2.Maximum = Math.Ceiling(yAxixValue.Max());
                    boundaryChart.ChartAreas[0].AxisX.Title = "Date";
                    boundaryChart.ChartAreas[0].AxisY.Title = "Water Level";
                    //boundaryChart.Series[1].XValueType = ChartValueType.Date;
                    boundaryChart.Series[0].XValueType = ChartValueType.DateTime;
                    boundaryChart.Series[1].XValueType = ChartValueType.DateTime;
                }
                catch (Exception exception)
                {

                    MessageBox.Show("Model hasn't been run on " + ForecastDate + "\n Run the model on this date then \n Hydrograph will be available");

                }
            }

        }

        private void boundaryChart_Click(object sender, EventArgs e)
        {
            //boundaryChart.Series[1].Enabled = false;
        }
    }
}
