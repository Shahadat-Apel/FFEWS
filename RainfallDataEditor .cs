using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Input;

namespace FMISC.OtherForm
{
    public partial class RainfallDataEditor : Form
    {
        public RainfallDataEditor()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            

        }
        bool firstClick = true;
        DataTable dt = new DataTable();
        DataTable rrdt = new DataTable();
        SqlDataAdapter ad = new SqlDataAdapter();
        static string[] motherPath = File.ReadAllLines("ModelPath.txt");
        static string sht = motherPath[0];
        SqlConnection con =
                new SqlConnection(
                    @"Data Source=.\SQLEXPRESS;AttachDbFilename=" + sht + @"\DatabaseSQL\FMISC.mdf;Integrated Security=True;User Instance=True")
            ;
        SqlCommand cmd = new SqlCommand();
        SqlDataAdapter adapter = new SqlDataAdapter();
        List<String> _animals = new List<String>();


        private void RainfallDataEditor_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = dateTimePicker2.Value.AddYears(-1);
            button2.Visible = false;
            //button3.Visible = false;

            //List<string> stationMe = new List<string>();
            //dt.Clear();
            //dt.Columns.Clear();
            //con.Open();
            //cmd = new SqlCommand("Select DISTINCT StationName from Rainfall Order by StationName asc", con);
            //adapter.SelectCommand = cmd;
            //adapter.Fill(dt);
            //adapter.Dispose();
            //cmd.Dispose();
            //cmd.Parameters.Clear();
            //con.Close();
            
            //foreach (DataRow dr in dt.Rows)
            //{
            //    listBox_ListProcessing.Items.Add(dr[0]);
            //    //listBox_ListProcessing.Item[0] = Color.Gainsboro;
            //    stationMe.Add(dr[0].ToString().Trim());
            //}

            ////File.WriteAllLines("AllStation-2.csv", stationMe);


            ////var stationList = File.ReadAllLines("AllStation.csv");

            ////foreach (var dr in stationList)
            ////{
            ////    listBox_ListProcessing.Items.Add(dr.ToString().ToUpper());
            ////    //listBox_ListProcessing.Item[0] = Color.Gainsboro;
            ////    //stationMe.Add(dr[0].ToString());
            ////}
            //_animals = listBox_ListProcessing.Items.Cast<String>().ToList();
            //File.WriteAllLines("AllStation.csv", _animals);


            #region Station Add from csv file

            var stationList = File.ReadAllLines("AllStation.csv");

            foreach (var dr in  stationList)
            {
                if (dr.Trim().Length != 0)
                {
                    listBox_ListProcessing.Items.Add(dr.Trim());
                }
                
            }

            #endregion


        }

        private void btn_StationLoad_Click(object sender, EventArgs e)
        {
            dt.Clear();
            dt.Columns.Clear();
            con.Open();
            cmd = new SqlCommand("Select DISTINCT StationName from Rainfall Order by StationName asc", con);
            adapter.SelectCommand = cmd;
            adapter.Fill(dt);
            adapter.Dispose();
            cmd.Dispose();
            cmd.Parameters.Clear();
            con.Close();
            //List<string> stationMe = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                listBox_ListProcessing.Items.Add(dr[0]);
                //listBox_ListProcessing.Item[0] = Color.Gainsboro;
                //stationMe.Add(dr[0].ToString());
            }

            _animals = listBox_ListProcessing.Items.Cast<String>().ToList();
        }

        private void listBox_ListProcessing_SelectedIndexChanged(object sender, EventArgs e)
        {
            var element = listBox_ListProcessing.SelectedItem;

            var startdate = dateTimePicker1.Value;
            var enddate = dateTimePicker2.Value;

            dt.Clear();
            dt.Columns.Clear();
            con.Open();
            cmd = new SqlCommand("Select Date, StationName, RFValue  FROM Rainfall Where StationName = @station AND Date> @startdate AND Date<= @enddate ORDER By Date ASC", con);
            cmd.Parameters.AddWithValue("@station", element);
            cmd.Parameters.AddWithValue("@startdate", startdate);
            cmd.Parameters.AddWithValue("@enddate", enddate);
            adapter.SelectCommand = cmd;
            adapter.Fill(dt);
            adapter.Dispose();
            cmd.Dispose();
            cmd.Parameters.Clear();
            con.Close();
            dataGridView3_Processing_RF.DataSource = dt;
            chart2_RFProcessing.DataSource = dt;

            chart2_RFProcessing.Series["Series1"].XValueMember = "Date";
            //chart2_RFProcessing.Series["Series1"].XValueType = ChartValueType.DateTime;
            chart2_RFProcessing.Series["Series1"].YValueMembers = "RFValue";
            //chart2_RFProcessing.Series["Series1"].ChartType = SeriesChartType.Column;  // Set chart type like Bar chart, Pie chart
            chart2_RFProcessing.Series["Series1"].IsValueShownAsLabel = false;
            chart2_RFProcessing.Titles[0].Text = "Station Name: " + element;
            chart2_RFProcessing.Series["Series1"].ToolTip = "#VALX{G}\n#VALY{G} mm";

            
            

            var CA = chart2_RFProcessing.ChartAreas[0];  // quick reference
            CA.AxisX.ScaleView.Zoomable = true;
            CA.CursorX.AutoScroll = true;
            CA.CursorX.IsUserSelectionEnabled = true;

            CA.AxisY.ScaleView.Zoomable = true;
            CA.CursorY.AutoScroll = true;
            CA.CursorY.IsUserSelectionEnabled = true;

            //textBox1_StationName.Clear();
            //textBox2_date.Clear();
            //textBox3_RFValue.Clear();
            //textBox1_StationName.Text = element.ToString().Trim();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string message = "Are you sure? \nDo you want to update data of :\n" + "Station Name: " + textBox1_StationName.Text + "\n" + "Date: " + textBox2_date.Text + "\n" + "Old Value of RF: " + textBox3_RFValue.Text + "\n" + "BY\n" + "New Value of RF: " + textBox4_UpdateRFValue.Text + "??"; //UPDATE GBMStationRF    SET RFValue= '-' WHERE RFValue='999.99'
            string caption = "Warnning!!";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;

            // Displays the MessageBox.

            result = MessageBox.Show(message, caption, buttons);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {

                con.Open();
                cmd = new SqlCommand("Update Rainfall SET RFValue = @rf Where Date = @dataDate AND StationName = @station", con);
                cmd.Parameters.AddWithValue("@dataDate", DateTime.Parse(textBox2_date.Text.Trim()));
                cmd.Parameters.AddWithValue("@station", textBox1_StationName.Text.Trim());
                cmd.Parameters.AddWithValue("@rf", textBox4_UpdateRFValue.Text.Trim());
                cmd.ExecuteNonQuery();

                con.Close();

                Console.WriteLine(textBox1_StationName.Text.Trim() + "," + DateTime.Parse(textBox2_date.Text.Trim()) + "," + textBox4_UpdateRFValue.Text.Trim());

                //this.Close();

            }
            textBox1_StationName.Clear();
            textBox2_date.Clear();
            textBox3_RFValue.Clear();
            textBox4_UpdateRFValue.Clear();
            //textBox5_NewStationName.Clear();
        }

        private void dataGridView3_Processing_RF_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedrowindex = dataGridView3_Processing_RF.CurrentCell.RowIndex;
            DataGridViewRow selectedRow = dataGridView3_Processing_RF.Rows[selectedrowindex];
            string dateProcessing = Convert.ToString(selectedRow.Cells["Date"].Value);
            string RFValueProcessing = Convert.ToString(selectedRow.Cells["RFValue"].Value);
            string StationNameProcessing = Convert.ToString(selectedRow.Cells["StationName"].Value);
            //string date = Convert.ToString(selectedRow.Cells["Date"].Value);
            textBox1_StationName.Clear();
            textBox2_date.Clear();
            textBox3_RFValue.Clear();
            textBox2_date.Text = dateProcessing.Trim();
            textBox3_RFValue.Text = RFValueProcessing.Trim();
            textBox1_StationName.Text = StationNameProcessing;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            #region Remove All simillar wrong Data 
            string message = "Are you sure? \nDo you want to remove garbage data?\n" + textBox3_RFValue.Text + " data is removed by " + textBox4_UpdateRFValue.Text; //UPDATE GBMStationRF    SET RFValue= '-' WHERE RFValue='999.99'
            string caption = "Warnning!!";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;

            // Displays the MessageBox.

            result = MessageBox.Show(message, caption, buttons);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {

                con.Open();
                cmd = new SqlCommand("UPDATE Rainfall SET RFValue=@FinalName  WHERE RFValue=@presentName ", con);
                cmd.Parameters.AddWithValue("@presentName", textBox3_RFValue.Text.Trim());
                cmd.Parameters.AddWithValue("@FinalName", textBox4_UpdateRFValue.Text.Trim());
                cmd.ExecuteNonQuery();
                con.Close();

                Console.WriteLine("Old Value: " + textBox3_RFValue.Text.Trim() + "& New Value: " + textBox4_UpdateRFValue.Text.Trim());

                //this.Close();

            }
            textBox1_StationName.Clear();
            textBox2_date.Clear();
            textBox3_RFValue.Clear();
            textBox4_UpdateRFValue.Clear();
            //textBox5_NewStationName.Clear();
            #endregion

            #region //Station List.... for all list
            //dt.Clear();
            //dt.Columns.Clear();
            //con.Open();
            //cmd = new SqlCommand("Select DISTINCT StationName from Rainfall Order by StationName asc", con);
            //adapter.SelectCommand = cmd;
            //adapter.Fill(dt);
            //adapter.Dispose();
            //cmd.Dispose();
            //cmd.Parameters.Clear();
            //con.Close();
            ////List<string> stationMe = new List<string>();
            //foreach (DataRow dr in dt.Rows)
            //{
            //    listBox_ListProcessing.Items.Add(dr[0]);
            //    //listBox_ListProcessing.Item[0] = Color.Gainsboro;
            //    //stationMe.Add(dr[0].ToString());
            //}

            //_animals = listBox_ListProcessing.Items.Cast<String>().ToList();
            //File.WriteAllLines("AllStation.csv", _animals);
            #endregion


        }

        private void textBox1_StationName_TextChanged(object sender, EventArgs e)
        {
            
        }

        //private void Search_Box_Click(object sender, MouseButtonEventArgs e)
        //{
        //    if (firstClick)
        //    {
        //        Search_Box.Text = string.Empty;
        //        //Search_Box.Clear();
        //        firstClick = false;
        //    }
        //}
        private void Search_Box_TextChanged(object sender, EventArgs e)
        {
            if (firstClick)
            {
                Search_Box.Text = string.Empty;
                //Search_Box.Clear();
                firstClick = false;
            }

            String search = Search_Box.Text.ToUpper();

            if (String.IsNullOrEmpty(search))
            {
                listBox_ListProcessing.Items.Clear();
                listBox_ListProcessing.Items.AddRange(_animals.ToArray());
            }

            var items = (from a in _animals
                         where a.StartsWith(search)
                         select a).ToArray<String>();

            listBox_ListProcessing.Items.Clear();
            listBox_ListProcessing.Items.AddRange(items);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var dleteList = File.ReadAllLines("DeleteListRF.txt");
            var selectionTime = dateTimePicker1.Value.Date;
            var stationName = textBox1_StationName.Text.Trim();

            con.Close();
            con.Open();

                cmd = new SqlCommand("DELETE FROM Rainfall WHERE StationName= @station and Date>=@date", con); //DELETE FROM Customers WHERE CustomerName='Alfreds Futterkiste';
                cmd.Parameters.AddWithValue("@station", stationName);
                cmd.Parameters.AddWithValue("@date", selectionTime);
                cmd.ExecuteNonQuery();
                Console.WriteLine(stationName);
                con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            #region From Multiple File

            //OpenFileDialog od = new OpenFileDialog();
            //od.Filter = "csv File|*.csv"; //.dfs0
            //od.Multiselect = true;

            //if (od.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            //{
            //    var csvFilePath = od.FileNames;
            //    con.Close();
            //    con.Open();
            //    foreach (var s in csvFilePath)
            //    {
            //        var allWL_Data = File.ReadAllLines(s);
            //        var file_Name = s.Split('\\')[s.Split('\\').Length - 1].Substring(0, s.Split('\\')[s.Split('\\').Length - 1].Length - 4);
            //        Console.WriteLine(file_Name);
            //        foreach (var item in allWL_Data.Skip(1))
            //        {
            //            var date_RF = item.Split(',');


            //            try
            //            {
            //                cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
            //                cmd.Parameters.AddWithValue("@Date", DateTime.Parse(date_RF[0]));
            //                cmd.Parameters.AddWithValue("@StationName", file_Name.Trim());
            //                cmd.Parameters.AddWithValue("@RFValue", date_RF[1].Trim());
            //                cmd.ExecuteNonQuery();
            //                //Console.WriteLine(s.Split(',')[0].Trim() + "," + cwcDate + "," + lastRain["dataValue"].ToString().Trim());
            //                Console.WriteLine(DateTime.Parse(date_RF[0]) + "," + file_Name.Trim() + "," + "RF-" + date_RF[1].Trim());
            //            }
            //            catch (SqlException)
            //            {
            //                cmd = new SqlCommand(
            //                    "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
            //                    con);
            //                cmd.Parameters.AddWithValue("@dataDate", DateTime.Parse(date_RF[0]));
            //                cmd.Parameters.AddWithValue("@station", file_Name.Trim());
            //                cmd.Parameters.AddWithValue("@rfValue", date_RF[1].Trim());
            //                cmd.ExecuteNonQuery();
            //                Console.WriteLine(DateTime.Parse(date_RF[0]) + "," + file_Name.Trim() + "," + "RF-" + date_RF[1].Trim() + "------ Update");
            //                //Console.WriteLine(s.Split(',')[0].Trim() + "," + cwcDate + "," + lastRain["dataValue"].ToString().Trim() + " --value is updated");

            //            }

            //        }
            //        con.Close();
            //    }
            //}

            #endregion




            #region From --- Single File

            OpenFileDialog od = new OpenFileDialog();
            od.Filter = "csv File|*.csv"; //.dfs0
            od.Multiselect = true;

            if (od.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var csvFilePath = od.FileNames;
                con.Close();
                con.Open();
                foreach (var s in csvFilePath)
                {
                    var allWL_Data = File.ReadAllLines(s);
                    var file_Name = s.Split('\\')[s.Split('\\').Length - 1].Substring(0, s.Split('\\')[s.Split('\\').Length - 1].Length - 4);
                    Console.WriteLine(file_Name);
                    foreach (var item in allWL_Data.Skip(1))
                    {
                        var date_RF = item.Split(',');


                        try
                        {
                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                            cmd.Parameters.AddWithValue("@Date", DateTime.Parse(date_RF[0]));
                            cmd.Parameters.AddWithValue("@StationName", date_RF[1].Trim());
                            cmd.Parameters.AddWithValue("@RFValue", date_RF[2].Trim());
                            cmd.ExecuteNonQuery();
                            //Console.WriteLine(s.Split(',')[0].Trim() + "," + cwcDate + "," + lastRain["dataValue"].ToString().Trim());
                            Console.WriteLine(DateTime.Parse(date_RF[0]) + "," + file_Name.Trim() + "," + "RF-" + date_RF[1].Trim());
                        }
                        catch (SqlException)
                        {
                            cmd = new SqlCommand(
                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                con);
                            cmd.Parameters.AddWithValue("@dataDate", DateTime.Parse(date_RF[0]));
                            cmd.Parameters.AddWithValue("@station", date_RF[1].Trim());
                            cmd.Parameters.AddWithValue("@rfValue", date_RF[2].Trim());
                            cmd.ExecuteNonQuery();
                            Console.WriteLine(DateTime.Parse(date_RF[0]) + "," + file_Name.Trim() + "," + "RF-" + date_RF[1].Trim() + "------ Update");
                            //Console.WriteLine(s.Split(',')[0].Trim() + "," + cwcDate + "," + lastRain["dataValue"].ToString().Trim() + " --value is updated");

                        }

                    }
                    con.Close();
                }
            }


            #endregion


        }

        private void chart2_RFProcessing_MouseClick(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            var r = chart2_RFProcessing.HitTest(e.X, e.Y);
            if (r.ChartElementType == ChartElementType.DataPoint)
            {
                int index = r.PointIndex;
                MessageBox.Show(index.ToString());
            }

        }
    }
}
