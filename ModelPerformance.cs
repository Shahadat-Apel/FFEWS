using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FMISC.Class;

namespace FMISC.OtherForm
{
    public partial class ModelPerformance : Form
    {
        public ModelPerformance()
        {
            InitializeComponent();

            
        }
        static string appPath = Application.StartupPath;
        static string[] motherPath = File.ReadAllLines("ModelPath.txt");

        static string sht = motherPath[0];
        SqlConnection con =
                new SqlConnection(
                    @"Data Source=.\SQLEXPRESS;AttachDbFilename=" + sht + @"\DatabaseSQL\FMISC.mdf;Integrated Security=True;User Instance=True")
            ;
        SqlCommand cmd = new SqlCommand();
        DataTable dt = new DataTable();
        DataSet ds = new DataSet();
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataTable ss = new DataTable();

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void forecastStationListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            R1_textBox.Clear();
            R2_textBox8.Clear();
            R3_textBox12.Clear();
            MAE1_textBox2.Clear();
            MAE2_textBox7.Clear();
            MAE3_textBox11.Clear();
            NSE1_textBox3.Clear();
            NSE2_textBox6.Clear();
            NSE3_textBox10.Clear();
            RMSE1_textBox4.Clear();
            RMSE2_textBox5.Clear();
            RMSE3_textBox9.Clear();
            DateTime ForecastDate = TimePickerClass.textDate;
            DataTable dtforecast = new DataTable();
            DataTable dtobs = new DataTable();
            var a = forecastStationListBox.SelectedItem;
            Console.WriteLine(a);
            DateTime today = ForecastDate;
            DateTime bndstartdate = new DateTime(ForecastDate.Year, 6, 15).AddHours(6);
            DateTime bndENDdate = ForecastDate.AddDays(3).AddHours(7);
            Console.WriteLine(bndstartdate);
            Console.WriteLine(bndENDdate);

            try
            {
                con.Open();
                cmd = new SqlCommand(
                    "Select Date, Day1_6hr, Day2_6hr, Day3_6hr FROM BulletinTable Where StationName=@Name AND Date> = @Date AND Date < = @today ORDER By Date ASC",
                    con);
                cmd.Parameters.AddWithValue("@Name", a );
                cmd.Parameters.AddWithValue("@Date", bndstartdate);
                cmd.Parameters.AddWithValue("@today", bndENDdate);
                adapter.SelectCommand = cmd;
                adapter.Fill(dtforecast);
                adapter.Dispose();
                cmd.Dispose();
                con.Close();
                Console.WriteLine(dtforecast.Rows.Count);

                con.Open();
                cmd = new SqlCommand(
                    "Select Date, WL FROM WaterLevel Where StationName=@Name AND Date> = @Date AND Date < = @today ORDER By Date ASC",
                    con);
                cmd.Parameters.AddWithValue("@Name", (a.ToString().Trim() + "-CWC").ToUpper());
                cmd.Parameters.AddWithValue("@Date", bndstartdate);
                cmd.Parameters.AddWithValue("@today", bndENDdate);
                adapter.SelectCommand = cmd;
                adapter.Fill(dtobs);
                adapter.Dispose();
                cmd.Dispose();
                con.Close();
                if (dtobs.Rows.Count==0)
                {
                    con.Open();
                    cmd = new SqlCommand(
                        "Select Date, WL FROM WaterLevel Where StationName=@Name AND Date> = @Date AND Date < = @today ORDER By Date ASC",
                        con);
                    cmd.Parameters.AddWithValue("@Name", (a.ToString().Trim() + "-WRD").ToUpper());
                    cmd.Parameters.AddWithValue("@Date", bndstartdate);
                    cmd.Parameters.AddWithValue("@today", bndENDdate);
                    adapter.SelectCommand = cmd;
                    adapter.Fill(dtobs);
                    adapter.Dispose();
                    cmd.Dispose();
                    con.Close();
                }
                Console.WriteLine(dtobs.Rows.Count);

                List<DateTime> obsdate = new List<DateTime>();
                List<double> obsWL = new List<double>();
                //StringBuilder sht = new StringBuilder();

                foreach (DataRow drobs in dtobs.Rows)
                {
                    //Console.WriteLine(Convert.ToDateTime(drobs[0]).TimeOfDay.ToString());
                    if (Convert.ToDateTime(drobs[0]).TimeOfDay.ToString() == "06:00:00")
                    {
                        obsdate.Add(Convert.ToDateTime(drobs[0]));
                        obsWL.Add(Convert.ToDouble(drobs[1]));
                        //Console.WriteLine(drobs[0] + "," + drobs[1]);
                       
                    }
                }

                List<string> day_1_List = new List<string>();
                List<string> day_2_List = new List<string>();
                List<string> day_3_List = new List<string>();

                foreach (DataRow drfore in dtforecast.Rows)
                {
                    try
                    {
                        int indexDay1 = obsdate.IndexOf(Convert.ToDateTime(drfore[0]).AddDays(1));
                        day_1_List.Add(Convert.ToDateTime(drfore[0]).AddDays(1) + ","+ drfore[1]+","+obsWL[indexDay1]);
                        int indexDay2 = obsdate.IndexOf(Convert.ToDateTime(drfore[0]).AddDays(2));
                        day_2_List.Add(Convert.ToDateTime(drfore[0]).AddDays(2) + "," + drfore[2] + "," + obsWL[indexDay2]);
                        int indexDay3 = obsdate.IndexOf(Convert.ToDateTime(drfore[0]).AddDays(3));
                        day_3_List.Add(Convert.ToDateTime(drfore[0]).AddDays(3) + "," + drfore[3] + "," + obsWL[indexDay3]);
                    }
                    catch (Exception exception)
                    {
                        //Console.WriteLine(exception);
                        //throw;
                    }
                    //Console.WriteLine("mememe");
                }

                foreach (var VARIABLE in day_3_List)
                {
                    Console.WriteLine(VARIABLE);
                }
                var calibrationCalculator1 = new ModelPerformanceCalculator(day_1_List);
                var calibrationCalculator2 = new ModelPerformanceCalculator(day_2_List);
                var calibrationCalculator3 = new ModelPerformanceCalculator(day_3_List);

                R1_textBox.Text = calibrationCalculator1.R_square.ToString("F2");
                R2_textBox8.Text = calibrationCalculator2.R_square.ToString("F2");
                R3_textBox12.Text = calibrationCalculator3.R_square.ToString("F2");
                MAE1_textBox2.Text = calibrationCalculator1.MAE.ToString("F2");
                MAE2_textBox7.Text = calibrationCalculator2.MAE.ToString("F2");
                MAE3_textBox11.Text = calibrationCalculator3.MAE.ToString("F2");
                NSE1_textBox3.Text = calibrationCalculator1.NSE.ToString("F2");
                NSE2_textBox6.Text = calibrationCalculator2.NSE.ToString("F2");
                NSE3_textBox10.Text = calibrationCalculator3.NSE.ToString("F2");
                RMSE1_textBox4.Text = calibrationCalculator1.RMSE.ToString("F2");
                RMSE2_textBox5.Text = calibrationCalculator2.RMSE.ToString("F2");
                RMSE3_textBox9.Text = calibrationCalculator3.RMSE.ToString("F2");

                dtobs.Rows.Clear();
                dtobs.Columns.Clear();
                dtforecast.Rows.Clear();
                dtforecast.Columns.Clear();
                //textBox_all.Text = listBoxInputFile.Items[0] + "," + RMSE + "," + R_square + "," + MAE + "," + NSE + "," + PBAIS + "," + RSR;


            }

            catch (Exception error)
            {
                Console.WriteLine(a.ToString().Trim() + " : Observed data is Missing" + "\n" + error.Message);

            }
        }

        private void btn_performance_Report_Click(object sender, EventArgs e)
        {
            List<string> day1ListExcel = new List<string>();
            List<string> day2ListExcel = new List<string>();
            List<string> day3ListExcel = new List<string>();
            day1ListExcel.Add("Station,"+"MAE" + "," + "NSE" + ", " + "PBAIS" + ", " + "RMSE" + ", " + "RSR" + ", " +
                "R_square" + ", " + ".peakError");
            day2ListExcel.Add("Station," + "MAE" + "," + "NSE" + ", " + "PBAIS" + ", " + "RMSE" + ", " + "RSR" + ", " +
                              "R_square" + ", " + ".peakError");
            day3ListExcel.Add("Station," + "MAE" + "," + "NSE" + ", " + "PBAIS" + ", " + "RMSE" + ", " + "RSR" + ", " +
                              "R_square" + ", " + ".peakError");

            string[] motherPath = File.ReadAllLines("ModelPath.txt");

            var ForecastStationListCorrect = File.ReadAllLines(motherPath[0] + @"\DatabaseSQL\Forecasting_River-Chainage_Stations.txt").ToList();

            //var ForecastStationListCorrect = File.ReadAllLines(motherPath[0] + @"\Support_TextFile\Forecasting_River-Chainage_Stations.txt").ToList();
            foreach (var item in ForecastStationListCorrect)
            {
                var station = item.Split(',');
                DateTime ForecastDate = TimePickerClass.textDate;
                DataTable dtforecast = new DataTable();
                DataTable dtobs = new DataTable();
                var a = station[1].Trim();
                //Console.WriteLine(a);
                //DateTime today = ForecastDate;
                DateTime bndstartdate = new DateTime(ForecastDate.Year, 6, 15).AddHours(6);
                DateTime bndENDdate = ForecastDate.AddDays(3).AddHours(7);
                Console.WriteLine(bndstartdate);
                Console.WriteLine(bndENDdate);

                try
                {
                    con.Open();
                    cmd = new SqlCommand(
                        "Select Date, Day1_6hr, Day2_6hr, Day3_6hr FROM BulletinTable Where StationName=@Name AND Date> = @Date AND Date < = @today ORDER By Date ASC",
                        con);
                    cmd.Parameters.AddWithValue("@Name", a);
                    cmd.Parameters.AddWithValue("@Date", bndstartdate);
                    cmd.Parameters.AddWithValue("@today", bndENDdate);
                    adapter.SelectCommand = cmd;
                    adapter.Fill(dtforecast);
                    adapter.Dispose();
                    cmd.Dispose();
                    con.Close();
                    Console.WriteLine(dtforecast.Rows.Count);

                    con.Open();
                    cmd = new SqlCommand(
                        "Select Date, WL FROM WaterLevel Where StationName=@Name AND Date> = @Date AND Date < = @today ORDER By Date ASC",
                        con);
                    cmd.Parameters.AddWithValue("@Name", (a.ToString().Trim() + "-CWC").ToUpper());
                    cmd.Parameters.AddWithValue("@Date", bndstartdate);
                    cmd.Parameters.AddWithValue("@today", bndENDdate);
                    adapter.SelectCommand = cmd;
                    adapter.Fill(dtobs);
                    adapter.Dispose();
                    cmd.Dispose();
                    con.Close();
                    if (dtobs.Rows.Count == 0)
                    {
                        con.Open();
                        cmd = new SqlCommand(
                            "Select Date, WL FROM WaterLevel Where StationName=@Name AND Date> = @Date AND Date < = @today ORDER By Date ASC",
                            con);
                        cmd.Parameters.AddWithValue("@Name", (a.ToString().Trim() + "-WRD").ToUpper());
                        cmd.Parameters.AddWithValue("@Date", bndstartdate);
                        cmd.Parameters.AddWithValue("@today", bndENDdate);
                        adapter.SelectCommand = cmd;
                        adapter.Fill(dtobs);
                        adapter.Dispose();
                        cmd.Dispose();
                        con.Close();
                    }
                    Console.WriteLine(dtobs.Rows.Count);

                    List<DateTime> obsdate = new List<DateTime>();
                    List<double> obsWL = new List<double>();
                    //StringBuilder sht = new StringBuilder();

                    foreach (DataRow drobs in dtobs.Rows)
                    {
                        //Console.WriteLine(Convert.ToDateTime(drobs[0]).TimeOfDay.ToString());
                        if (Convert.ToDateTime(drobs[0]).TimeOfDay.ToString() == "06:00:00")
                        {
                            obsdate.Add(Convert.ToDateTime(drobs[0]));
                            obsWL.Add(Convert.ToDouble(drobs[1]));
                            //Console.WriteLine(drobs[0] + "," + drobs[1]);

                        }
                    }

                    List<string> day_1_List = new List<string>();
                    List<string> day_2_List = new List<string>();
                    List<string> day_3_List = new List<string>();

                    foreach (DataRow drfore in dtforecast.Rows)
                    {
                        try
                        {
                            int indexDay1 = obsdate.IndexOf(Convert.ToDateTime(drfore[0]).AddDays(1));
                            day_1_List.Add(Convert.ToDateTime(drfore[0]).AddDays(1) + "," + drfore[1] + "," + obsWL[indexDay1]);
                            int indexDay2 = obsdate.IndexOf(Convert.ToDateTime(drfore[0]).AddDays(2));
                            day_2_List.Add(Convert.ToDateTime(drfore[0]).AddDays(2) + "," + drfore[2] + "," + obsWL[indexDay2]);
                            int indexDay3 = obsdate.IndexOf(Convert.ToDateTime(drfore[0]).AddDays(3));
                            day_3_List.Add(Convert.ToDateTime(drfore[0]).AddDays(3) + "," + drfore[3] + "," + obsWL[indexDay3]);
                        }
                        catch (Exception exception)
                        {
                            //Console.WriteLine(exception);
                            //throw;
                        }
                        //Console.WriteLine("mememe");
                    }

                    foreach (var VARIABLE in day_3_List)
                    {
                        Console.WriteLine(VARIABLE);
                    }
                    var calibrationCalculator1 = new ModelPerformanceCalculator(day_1_List);
                    var calibrationCalculator2 = new ModelPerformanceCalculator(day_2_List);
                    var calibrationCalculator3 = new ModelPerformanceCalculator(day_3_List);

                    day1ListExcel.Add(a +","+calibrationCalculator1.MAE+"," + calibrationCalculator1.NSE + ","+ calibrationCalculator1.PBAIS + ","+ calibrationCalculator1.RMSE + ","+ calibrationCalculator1.RSR + ","+ 
                                   calibrationCalculator1.R_square + ","+ calibrationCalculator1.peakError);
                    day2ListExcel.Add(a + "," + calibrationCalculator2.MAE + "," + calibrationCalculator2.NSE + "," + calibrationCalculator2.PBAIS + "," + calibrationCalculator2.RMSE + "," + calibrationCalculator2.RSR + "," +
                                      calibrationCalculator2.R_square + "," + calibrationCalculator2.peakError);
                    day3ListExcel.Add(a + "," + calibrationCalculator3.MAE + "," + calibrationCalculator3.NSE + "," + calibrationCalculator3.PBAIS + "," + calibrationCalculator3.RMSE + "," + calibrationCalculator3.RSR + "," +
                                      calibrationCalculator3.R_square + "," + calibrationCalculator3.peakError);
                }

                catch (Exception error)
                {
                    Console.WriteLine(a.ToString().Trim() + " : Observed data is Missing" + "\n" + error.Message);

                }

                File.WriteAllLines(motherPath[0] + @"\Output\Model_Performance\Day1.csv", day1ListExcel);
                File.WriteAllLines(motherPath[0] + @"\Output\Model_Performance\Day2.csv", day2ListExcel);
                File.WriteAllLines(motherPath[0] + @"\Output\Model_Performance\Day3.csv", day3ListExcel);
                Console.WriteLine("OK");
            }
        }

        private void ModelPerformance_Load(object sender, EventArgs e)
        {
            string[] motherPath = File.ReadAllLines("ModelPath.txt");

            var ForecastStationListCorrect = File.ReadAllLines(motherPath[0] + @"\DatabaseSQL\Forecasting_River-Chainage_Stations.txt").ToList();
            foreach (var item in ForecastStationListCorrect)
            {
                var station = item.Split(',');
                forecastStationListBox.Items.Add(station[1].Trim());
            }
        }
    }
}
