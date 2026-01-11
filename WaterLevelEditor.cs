using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.DataGrid;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using ToolTip = System.Windows.Forms.ToolTip;

namespace FMISC.OtherForm
{
    public partial class WaterLevelEditor : Form
    {
        public WaterLevelEditor()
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
        private void WaterLevelEditor_Load(object sender, EventArgs e)
        {

            dateTimePicker1.Value = dateTimePicker2.Value.AddYears(-1);

            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;

            //dt.Clear();
            //dt.Columns.Clear();
            //con.Open();
            //cmd = new SqlCommand("Select DISTINCT StationName from WaterLevel Order by StationName asc", con);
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
            //File.WriteAllLines("AllStationWL.csv", _animals);

            #region Station Add from csv file

            var stationList = File.ReadAllLines("AllStationWL.csv");

            foreach (var dr in stationList)
            {
                if (dr.Trim().Length != 0)
                {
                    listBox_ListProcessing.Items.Add(dr.Trim());
                }

            }

            #endregion



        }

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

        private void listBox_ListProcessing_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                var element = listBox_ListProcessing.SelectedItem;

                var startdate = dateTimePicker1.Value;
                var enddate = dateTimePicker2.Value;

                dt.Clear();
                dt.Columns.Clear();
                con.Open();
                cmd = new SqlCommand("Select Date, StationName, WL  FROM WaterLevel Where StationName = @station AND Date> @startdate AND Date<= @enddate ORDER By Date ASC", con);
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
                dataGridView3_Processing_RF.CurrentCell = dataGridView3_Processing_RF.Rows[dataGridView3_Processing_RF.Rows.Count - 2].Cells[0];

                //var axisMinMax = dt.AsEnumerable().Select(r => r.Field<float>("WL")).ToList();

                List<float> axisMinMax = new List<float>(dt.Rows.Count);
                foreach (DataRow row in dt.Rows)
                    try
                    {
                        axisMinMax.Add(float.Parse(row[2].ToString()));
                    }
                    catch (Exception)
                    {

                        //throw;
                    }

                Console.WriteLine(axisMinMax.Min());
                Console.WriteLine(axisMinMax.Max());

                chart2_RFProcessing.Series["Water Level"].XValueMember = "Date";
                //chart2_RFProcessing.Series["Series1"].XValueType = ChartValueType.DateTime;
                chart2_RFProcessing.Series["Water Level"].YValueMembers = "WL";
                //chart2_RFProcessing.Series["Series1"].ChartType = SeriesChartType.Column;  // Set chart type like Bar chart, Pie chart
                chart2_RFProcessing.Series["Water Level"].IsValueShownAsLabel = false;
                chart2_RFProcessing.Titles[0].Text = "Station Name: " + element;
                chart2_RFProcessing.Series["Water Level"].ToolTip = "#VALX{G}\n#VALY{G} mMSL";

                chart2_RFProcessing.ChartAreas[0].AxisY2.Minimum = axisMinMax.Min();
                chart2_RFProcessing.ChartAreas[0].AxisY2.Maximum = axisMinMax.Max();
                //chart2_RFProcessing.ChartAreas[0].AxisY.IsMarginVisible = false;

                var CA = chart2_RFProcessing.ChartAreas[0];  // quick reference
                CA.AxisX.ScaleView.Zoomable = true;
                CA.CursorX.AutoScroll = true;
                CA.CursorX.IsUserSelectionEnabled = true;

                CA.AxisY.ScaleView.Zoomable = true;
                CA.CursorY.AutoScroll = true;
                CA.CursorY.IsUserSelectionEnabled = true;
                con.Close();

            }
            catch (Exception)
            {

                MessageBox.Show("Data is missing in selected period");
            }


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
                cmd = new SqlCommand("UPDATE WaterLevel SET WL=@FinalName  WHERE WL=@presentName ", con);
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
        }

        private void dataGridView3_Processing_RF_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedrowindex = dataGridView3_Processing_RF.CurrentCell.RowIndex;
            DataGridViewRow selectedRow = dataGridView3_Processing_RF.Rows[selectedrowindex];
            string dateProcessing = Convert.ToString(selectedRow.Cells["Date"].Value);
            string RFValueProcessing = Convert.ToString(selectedRow.Cells["WL"].Value);
            string StationNameProcessing = Convert.ToString(selectedRow.Cells["StationName"].Value);

            //string date = Convert.ToString(selectedRow.Cells["Date"].Value);
            textBox1_StationName.Clear();
            textBox2_date.Clear();
            textBox3_RFValue.Clear();
            textBox2_date.Text = dateProcessing.Trim();
            textBox3_RFValue.Text = RFValueProcessing.Trim();
            textBox1_StationName.Text = StationNameProcessing;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //delete from WaterLevel where WL = '' OR WL IS NULL

            con.Open();
            cmd = new SqlCommand("delete from WaterLevel where WL = '' OR WL IS NULL", con);
            //cmd.Parameters.AddWithValue("@presentName", textBox3_RFValue.Text.Trim());
            //cmd.Parameters.AddWithValue("@FinalName", textBox4_UpdateRFValue.Text.Trim());
            cmd.ExecuteNonQuery();
            con.Close();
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
                cmd = new SqlCommand("Update WaterLevel SET WL = @rf Where Date = @dataDate AND StationName = @station", con);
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
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string message = "Are you sure? \nDo you want to delete " + textBox1_StationName.Text.Trim() + " ?";
            string caption = "Warnning: Data will be deleted permanently";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;

            // Displays the MessageBox.

            result = MessageBox.Show(message, caption, buttons);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {

                con.Open();
                cmd = new SqlCommand("DELETE FROM WaterLevel WHERE StationName= @station", con); //DELETE FROM Customers WHERE CustomerName='Alfreds Futterkiste';
                cmd.Parameters.AddWithValue("@station", textBox1_StationName.Text.Trim());
                cmd.ExecuteNonQuery();
                con.Close();
                Console.WriteLine(textBox1_StationName.Text.Trim() + " is deleted from Database");
                //this.Close();

            }
            textBox1_StationName.Clear();
            textBox2_date.Clear();
            textBox3_RFValue.Clear();
            textBox4_UpdateRFValue.Clear();
            //textBox5_NewStationName.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string message = "Are you sure? \nDo you want to delete " + textBox1_StationName.Text.Trim() + " ?";
            string caption = "Warnning: Data will be deleted permanently";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;

            // Displays the MessageBox.

            result = MessageBox.Show(message, caption, buttons);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {

                con.Open();
                cmd = new SqlCommand("DELETE FROM WaterLevel WHERE StationName= @station", con); //DELETE FROM Customers WHERE CustomerName='Alfreds Futterkiste';
                cmd.Parameters.AddWithValue("@station", textBox1_StationName.Text.Trim());
                cmd.ExecuteNonQuery();
                con.Close();
                Console.WriteLine(textBox1_StationName.Text.Trim() + " is deleted from Database");
                //this.Close();

            }
            textBox1_StationName.Clear();
            textBox2_date.Clear();
            textBox3_RFValue.Clear();
            textBox4_UpdateRFValue.Clear();
            //textBox5_NewStationName.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string message = "Are you sure? \nDo you want to inject of this:\n" + "Station Name: " + textBox1_StationName.Text + "\nBY" + "\nNew Station: " + textBox5_NewStationName.Text + "??"; //UPDATE GBMStationRF    SET RFValue= '-' WHERE RFValue='999.99'
            string caption = "Warnning!!";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;

            // Displays the MessageBox.

            result = MessageBox.Show(message, caption, buttons);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                con.Open();
                for (int i = 0; i < dataGridView3_Processing_RF.Rows.Count - 1; i += 1)
                {
                    if (dataGridView3_Processing_RF.Rows[i].Cells[1].Value.ToString().Trim() == textBox1_StationName.Text.ToString().Trim())
                    {
                        try
                        {
                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@dataDate, @individual, @individual2)", con); //WaterLevel
                            cmd.Parameters.AddWithValue("@dataDate", DateTime.Parse(dataGridView3_Processing_RF.Rows[i].Cells[0].Value.ToString()));
                            cmd.Parameters.AddWithValue("@individual", textBox5_NewStationName.Text.ToString().Trim());
                            cmd.Parameters.AddWithValue("@individual2", dataGridView3_Processing_RF.Rows[i].Cells[2].Value.ToString());
                            cmd.ExecuteNonQuery();
                            Console.WriteLine(dataGridView3_Processing_RF.Rows[i].Cells[0].Value.ToString() + "," + textBox5_NewStationName.Text.ToString().Trim() + "," + dataGridView3_Processing_RF.Rows[i].Cells[2].Value.ToString() + "----Insert");
                        }
                        catch (Exception)
                        {
                            cmd = new SqlCommand("Update WaterLevel SET WL = @rf Where Date = @dataDate AND StationName = @station", con);
                            cmd.Parameters.AddWithValue("@dataDate", DateTime.Parse(dataGridView3_Processing_RF.Rows[i].Cells[0].Value.ToString()));
                            cmd.Parameters.AddWithValue("@station", textBox5_NewStationName.Text.ToString().Trim());
                            cmd.Parameters.AddWithValue("@rf", dataGridView3_Processing_RF.Rows[i].Cells[2].Value.ToString());
                            cmd.ExecuteNonQuery();
                            Console.WriteLine(dataGridView3_Processing_RF.Rows[i].Cells[0].Value.ToString() + "," + textBox5_NewStationName.Text.ToString().Trim() + "," + dataGridView3_Processing_RF.Rows[i].Cells[2].Value.ToString() + "----Update");
                            //throw;
                        }

                    }
                    else
                    {
                        Console.WriteLine("Please Cheack Both Station........ ");
                    }

                    //string DateValeFR = dataGridView3_Processing_RF.Rows[i].Cells[0].Value.ToString();
                    //string StationValeFR = dataGridView3_Processing_RF.Rows[i].Cells[1].Value.ToString().Trim();
                    //string RFValeFR = dataGridView3_Processing_RF.Rows[i].Cells[2].Value.ToString();

                    //Console.WriteLine(StationValeFR);
                }


                //cmd = new SqlCommand("DELETE FROM GBMStationRF WHERE StationName= @station", con); //DELETE FROM Customers WHERE CustomerName='Alfreds Futterkiste';
                //cmd.Parameters.AddWithValue("@station", textBox1_StationName.Text.Trim());
                //cmd.ExecuteNonQuery();
                con.Close();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string message = "Are you sure? \nDo you want to Rename this " + textBox1_StationName.Text.Trim() + " Station? \nData will be merged with existing same station"; //UPDATE GBMStationRF    SET RFValue= '-' WHERE RFValue='999.99'
            string caption = "Warnning!!";
            MessageBoxButtons buttons = MessageBoxButtons.YesNo;
            DialogResult result;

            // Displays the MessageBox.

            result = MessageBox.Show(message, caption, buttons);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {

                con.Open();
                cmd = new SqlCommand("UPDATE WaterLevel SET StationName=@FinalName  WHERE StationName=@presentName ", con);
                cmd.Parameters.AddWithValue("@presentName", textBox1_StationName.Text.Trim());
                cmd.Parameters.AddWithValue("@FinalName", textBox5_NewStationName.Text.Trim());
                cmd.ExecuteNonQuery();
                con.Close();
                Console.WriteLine("Old Station Name: " + textBox1_StationName.Text.Trim() + "New Station Name: " + textBox5_NewStationName.Text.Trim());


            }
        }



        private void chart2_RFProcessing_MouseClick(object sender, MouseEventArgs e)
        {
            var r = chart2_RFProcessing.HitTest(e.X, e.Y);
            if (r.ChartElementType == ChartElementType.DataPoint)
            {
                int index = r.PointIndex;
                MessageBox.Show(index.ToString());
            }

        }



        //private void chart2_RFProcessing_Click(object sender, EventArgs e)
        //{
        //    //var toolTipText = chart2_RFProcessing.Series["Series1"].LabelToolTip.ToString();
        //    //MessageBox.Show(toolTipText);

        //    //var tooltipText = mouseHoverElements.Text;

        //    //Console.WriteLine(tooltipText + "------");


        //    //var hhh = chart2_RFProcessing.ChartAreas[0].AxisX.PixelPositionToValue(e);

        //    //var r = chart2_RFProcessing.HitTest(e.X, e.Y);
        //    //if (r.ChartElementType == ChartElementType.DataPoint)
        //    //{
        //    //    int index = r.PointIndex;
        //    //    MessageBox.Show(index.ToString());
        //    //}
            

        //}
    }
}
