using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using HtmlAgilityPack;
using Newtonsoft.Json.Linq;
using FMISC.Class;
using Aspose.Cells;
using System.Xml.Linq;

namespace FMISC.OtherForm
{
    public partial class RealTimeDataUpdating : Form
    {
        public RealTimeDataUpdating()
        {
            WindowState = FormWindowState.Maximized;
            InitializeComponent();

            richTextBoxDisplay1.Focus();
            //chart_rainfall.Visible = false;
            richTextBoxDisplay1.Visible = true;
            Application.DoEvents();
            richTextBoxDisplay1.SelectionColor = Color.Blue;
            richTextBoxDisplay1.AppendText("\nAutomated Flood Forecasting System Developed by IWM");
            richTextBoxDisplay1.AppendText("\n-----------@@@ Data Download Module @@@----------");
            richTextBoxDisplay1.AppendText("\n      Realtime Data Downloading has been started");
            richTextBoxDisplay1.AppendText("\n           Parameters has been initiating");
            Application.DoEvents();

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
        DataTable _dtDataPreparation = new DataTable();
        DataTable dtBulletin = new DataTable();
        DataTable dtForecast = new DataTable();
        SqlDataAdapter adapter = new SqlDataAdapter();
        StringBuilder rainfallWarning = new StringBuilder();
        StringBuilder waterLevelWaring = new StringBuilder();
        int hitNumberRF = 0;
        int hitNumberWL = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            hitNumberWL++;
            try
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("8th Website: http://ffs.tamcnhp.com");
                Console.ResetColor();
                var numberOfDaysCWCWL = int.Parse( textBox2_CWC_WL.Text);
                string urlRF_1 =
                    "https://ffs.india-water.gov.in/iam/api/new-entry-data/specification/sorted?sort-criteria=%7B%22sortOrderDtos%22:%5B%7B%22sortDirection%22:%22ASC%22,%22field%22:%22id.dataTime%22%7D%5D%7D&specification=%7B%22where%22:%7B%22where%22:%7B%22where%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.stationCode%22,%22operator%22:%22eq%22,%22value%22:%22";
                string urlRF_2 =
                    "%22%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.datatypeCode%22,%22operator%22:%22eq%22,%22value%22:%22HHS%22%7D%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22dataValue%22,%22operator%22:%22null%22,%22value%22:%22false%22%7D%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.dataTime%22,%22operator%22:%22btn%22,%22value%22:%22";
                string urlRF_2A = "T09:00:00.000,";
                var downloadDate = DateTime.Today.ToString("yyyy-MM-dd"); //HH:mm:ss tt zz "dd/MM/yyyy"
                var downloadDatePrevius = (DateTime.Today.AddDays(-numberOfDaysCWCWL).ToString("yyyy-MM-dd"));
                var urlRF_3 = "T20:00:00.000%22%7D%7D%7D";
                //var urlFinal_RF = urlRF_1 + s.Split(',')[4] + urlRF_2 + downloadDatePrevius + urlRF_2A + downloadDate + urlRF_3;
                int count_CWC = 0;
                var station_ID = File.ReadAllLines(sht + @"\DatabaseSQL\All_cwcStation_WL.csv");
                foreach (var s in station_ID.Skip(1))
                {
                    WebClient wb = new WebClient();
                    wb.Headers.Add("Content-Type", "text/xml");
                    wb.Encoding = Encoding.UTF8;
                    try
                    {
                        System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                        var jsondataCWC = wb.DownloadString(urlRF_1 + s.Split(',')[4] + urlRF_2 + downloadDatePrevius + urlRF_2A + downloadDate + urlRF_3);
                        dynamic jsonData = JsonConvert.DeserializeObject<dynamic>(jsondataCWC);
                        con.Close();
                        con.Open();
                        try
                        {
                            var lastRain = jsonData;
                            foreach (var VARIABLE in lastRain)
                            {
                                var cwcDate = DateTime.Parse(VARIABLE["id"]["dataTime"].ToString().Trim());

                                try
                                {

                                    cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                    cmd.Parameters.AddWithValue("@Date", cwcDate);
                                    cmd.Parameters.AddWithValue("@StationName", s.Split(',')[0].Trim());
                                    cmd.Parameters.AddWithValue("@RFValue", VARIABLE["dataValue"].ToString().Trim());
                                    cmd.ExecuteNonQuery();
                                    cmd.Dispose();
                                    //Console.WriteLine(cwcDate + "," + s.Split(',')[0]  + "," + VARIABLE["dataValue"]);

                                    richTextBoxDisplay1.SelectionColor = Color.Blue;
                                    richTextBoxDisplay1.AppendText("\n" + cwcDate + "," + s.Split(',')[0] + "," + VARIABLE["dataValue"]);
                                    Application.DoEvents();
                                    richTextBoxDisplay1.Focus();
                                    try
                                    {
                                        if (float.Parse(VARIABLE["dataValue"].ToString().Trim()) > 100)
                                        {
                                            waterLevelWaring.AppendLine(cwcDate + "," + s.Split(',')[0] + "," + VARIABLE["dataValue"]);
                                        }
                                    }
                                    catch (Exception)
                                    {

                                        //throw;
                                    }


                                }
                                catch (SqlException)
                                {

                                    cmd = new SqlCommand(
                                   "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                   con);
                                    cmd.Parameters.AddWithValue("@dataDate", cwcDate);
                                    cmd.Parameters.AddWithValue("@station", s.Split(',')[0].Trim());
                                    cmd.Parameters.AddWithValue("@rfValue", VARIABLE["dataValue"].ToString().Trim());
                                    cmd.ExecuteNonQuery();
                                    cmd.Dispose();
                                    Console.WriteLine(cwcDate + "," + s.Split(',')[0]  + "," + VARIABLE["dataValue"]);

                                    richTextBoxDisplay1.SelectionColor = Color.Black;
                                    richTextBoxDisplay1.AppendText("\n" + cwcDate + "," + s.Split(',')[0] + "," + VARIABLE["dataValue"] + "---- Updated");
                                    Application.DoEvents();
                                    richTextBoxDisplay1.Focus();

                                    try
                                    {
                                        if (float.Parse(VARIABLE["dataValue"].ToString().Trim()) > 100)
                                        {
                                            waterLevelWaring.AppendLine(cwcDate + "," + s.Split(',')[0] + "," + VARIABLE["dataValue"]);
                                        }
                                    }
                                    catch (Exception)
                                    {

                                        //throw;
                                    }

                                   

                                }
                            }

                            count_CWC++;
                        }
                        catch (Exception exception)
                        {
                            Console.WriteLine(s.Split(',')[0] + "--------- data not avaialable");
                            con.Close();
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(s.Split(',')[0] + "--------- page not active");
                        con.Close();
                    }

                }
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("http://ffs.tamcnhp.com/ data are downloaded");
                Console.ResetColor();
                //logText.AppendLine("8th Website: http://ffs.tamcnhp.com, Downloaded station: = " + count_CWC);
                con.Close();
            }
            catch (Exception errorCWC)
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Problem in 8th Website: http://ffs.tamcnhp.com. Error: " + errorCWC.Message);
                Console.ResetColor();
                //logText.AppendLine("Problem Website: http://ffs.tamcnhp.com. Error: " + errorCWC.Message);
            }


            richTextBoxDisplay1.SelectionColor = Color.HotPink;
            richTextBoxDisplay1.AppendText("\n" + "http://ffs.tamcnhp.com/ (WL) data downloaded has been completed");
            Application.DoEvents();
            richTextBoxDisplay1.Focus();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            hitNumberRF++;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("8th Website: https://ffs.india-water.gov.in");
            Console.ResetColor();
            var numberOfDaysCWCWL = int.Parse(textBox3_CWC_RF.Text);
            string urlRF_1 =
            "https://ffs.india-water.gov.in/iam/api/new-entry-data/specification/?specification=%7B%22where%22:%7B%22where%22:%7B%22where%22:%7B%22where%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.stationCode%22,%22operator%22:%22eq%22,%22value%22:%22";
            string urlRF_2 =
                "%22%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.datatypeCode%22,%22operator%22:%22eq%22,%22value%22:%22MPS%22%7D%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22dataValue%22,%22operator%22:%22null%22,%22value%22:%22false%22%7D%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.dataTime%22,%22operator%22:%22gt%22,%22value%22:%22";

            var downloadDate = DateTime.Today.AddYears(-0).ToString("yyyy-MM-dd"); //HH:mm:ss tt zz "dd/MM/yyyy"
            var downloadDatePrevius = (DateTime.Today.AddYears(-0).AddDays(-numberOfDaysCWCWL).ToString("yyyy-MM-dd"));
            var urlRF_3A =
                "T08:30:00.000%22%7D%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.dataTime%22,%22operator%22:%22lte%22,%22value%22:%22";
            var urlRF_3 = "T08:30:00.000%22%7D%7D%7D";
            int count_CWC = 0;
            var station_ID = File.ReadAllLines(sht + @"\DatabaseSQL\CWC_List_UpdateWebsite.csv");
            foreach (var s in station_ID.Skip(1))
            {
                WebClient wb = new WebClient();
                wb.Headers.Add("Content-Type", "text/xml");
                wb.Encoding = Encoding.UTF8;
                try
                {
                    System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    var jsondataCWC = wb.DownloadString(urlRF_1 + s.Split(',')[4] + urlRF_2 + downloadDatePrevius + urlRF_3A + downloadDate + urlRF_3);
                    dynamic jsonData = JsonConvert.DeserializeObject<dynamic>(jsondataCWC);
                    con.Close();
                    con.Open();
                    try
                    {
                        //var lastRain = jsonData.Last;
                        //var cwcDate = DateTime.Parse(lastRain["id"]["dataTime"].ToString().Trim()).AddMinutes(0);

                        foreach (var item in jsonData)
                        {
                            var cwcDate = DateTime.Parse(item["id"]["dataTime"].ToString().Trim()).AddMinutes(0);
                            var lastRain = item;
                            try
                            {
                                cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                cmd.Parameters.AddWithValue("@Date", cwcDate);
                                cmd.Parameters.AddWithValue("@StationName", s.Split(',')[0].Trim());
                                cmd.Parameters.AddWithValue("@RFValue", lastRain["dataValue"].ToString().Trim());
                                cmd.ExecuteNonQuery();
                                //Console.WriteLine(s.Split(',')[0].Trim() + "," + cwcDate + "," + lastRain["dataValue"].ToString().Trim());
                                richTextBoxDisplay1.SelectionColor = Color.Blue;
                                richTextBoxDisplay1.AppendText("\n" + s.Split(',')[0].Trim() + "," + cwcDate + "," + "RF-" + lastRain["dataValue"].ToString().Trim());
                                Application.DoEvents();
                                richTextBoxDisplay1.Focus();
                                try
                                {
                                    if (float.Parse(lastRain["dataValue"].ToString().Trim()) > 100)
                                    {
                                        rainfallWarning.AppendLine(s.Split(',')[0].Trim() + "," + cwcDate + "," + "RF-" + lastRain["dataValue"].ToString().Trim());
                                    }
                                }
                                catch (Exception)
                                {
                                }
                            }
                            catch (SqlException)
                            {
                                cmd = new SqlCommand(
                                    "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                    con);
                                cmd.Parameters.AddWithValue("@dataDate", cwcDate);
                                cmd.Parameters.AddWithValue("@station", s.Split(',')[0].Trim());
                                cmd.Parameters.AddWithValue("@rfValue", lastRain["dataValue"].ToString().Trim());
                                cmd.ExecuteNonQuery();
                                //Console.WriteLine(s.Split(',')[0].Trim() + "," + cwcDate + "," + lastRain["dataValue"].ToString().Trim() + " --value is updated");
                                richTextBoxDisplay1.SelectionColor = Color.Black;
                                richTextBoxDisplay1.AppendText("\n" + s.Split(',')[0].Trim() + "," + cwcDate + "," + "RF-" + lastRain["dataValue"].ToString().Trim() + " --value is updated");
                                Application.DoEvents();
                                richTextBoxDisplay1.Focus();

                                try
                                {
                                    if (float.Parse(lastRain["dataValue"].ToString().Trim()) > 100)
                                    {
                                        rainfallWarning.AppendLine(s.Split(',')[0].Trim() + "," + cwcDate + "," + "RF-" + lastRain["dataValue"].ToString().Trim());
                                    }
                                }
                                catch (Exception)
                                {
                                }
                            }
                        }

                        //Console.WriteLine(cwcDate + "," + s.Split(',')[0] + "-CWC" + "," + lastRain["dataValue"]);
                        count_CWC++;
                    }
                    catch (Exception exception)
                    {
                        richTextBoxDisplay1.SelectionColor = Color.Red;
                        richTextBoxDisplay1.AppendText("\n" + s.Split(',')[0].Trim() + " = is not avaialbe right now at CWC!!!!");
                        Application.DoEvents();
                        richTextBoxDisplay1.Focus();
                        Console.WriteLine(s.Split(',')[0] + "--------- data not avaialable");
                        con.Close();
                    }
                }
                catch (Exception exception )
                {
                    richTextBoxDisplay1.SelectionColor = Color.Red;
                    richTextBoxDisplay1.AppendText("\n" + "Web Site Problem:" + exception);
                    Application.DoEvents();
                    richTextBoxDisplay1.Focus();
                    //Console.WriteLine(s.Split(',')[0] + "--------- page not active");
                    con.Close();
                }

            }

            richTextBoxDisplay1.SelectionColor = Color.HotPink;
            richTextBoxDisplay1.AppendText("\n" + "https://ffs.india-water.gov.in/ data downloaded has been completed");
            Application.DoEvents();
            richTextBoxDisplay1.Focus();

            //Console.ForegroundColor = ConsoleColor.Blue;
            //Console.WriteLine("http://ffs.tamcnhp.com/ data are downloaded");
            //Console.ResetColor();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            #region CWC Rainfall for long 
            //Console.ForegroundColor = ConsoleColor.Cyan;
            //Console.WriteLine("8th Website: http://ffs.tamcnhp.com");
            //Console.ResetColor();
            //string urlRF_1 =
            //"http://ffs.tamcnhp.com/iam/api/new-entry-data/specification/?specification=%7B%22where%22:%7B%22where%22:%7B%22where%22:%7B%22where%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.stationCode%22,%22operator%22:%22eq%22,%22value%22:%22";

            //string urlRF_2 =
            //    "%22%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.datatypeCode%22,%22operator%22:%22eq%22,%22value%22:%22MPS%22%7D%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22dataValue%22,%22operator%22:%22null%22,%22value%22:%22false%22%7D%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.dataTime%22,%22operator%22:%22gt%22,%22value%22:%22";

            //var downloadDate = DateTime.Today.ToString("yyyy-MM-dd"); //HH:mm:ss tt zz "dd/MM/yyyy"
            //var downloadDatePrevius = (DateTime.Today.AddDays(-230).ToString("yyyy-MM-dd"));
            //var urlRF_3A =
            //    "T08:30:00.000%22%7D%7D%7D,%22and%22:%7B%22expression%22:%7B%22valueIsRelationField%22:false,%22fieldName%22:%22id.dataTime%22,%22operator%22:%22lte%22,%22value%22:%22";
            //var urlRF_3 = "T08:30:00.000%22%7D%7D%7D";
            //int count_CWC = 0;
            //var station_ID = File.ReadAllLines(sht + @"\DatabaseSQL\CWC_List_UpdateWebsite.csv");
            //foreach (var s in station_ID.Skip(1))
            //{
            //    WebClient wb = new WebClient();
            //    wb.Headers.Add("Content-Type", "text/xml");
            //    wb.Encoding = Encoding.UTF8;
            //    try
            //    {
            //        var jsondataCWC = wb.DownloadString(urlRF_1 + s.Split(',')[4] + urlRF_2 + downloadDatePrevius + urlRF_3A + downloadDate + urlRF_3);

            //        dynamic jsonData = JsonConvert.DeserializeObject<dynamic>(jsondataCWC);
            //        con.Close();
            //        con.Open();

            //        try
            //        {
            //            foreach (var js in jsonData)
            //            {
            //                //var lastRain = jsonData.Last;
            //                //try
            //                //{
            //                var cwcDate = DateTime.Parse(js["id"]["dataTime"].ToString().Trim()).AddMinutes(30);


            //                try
            //                {
            //                    cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
            //                    cmd.Parameters.AddWithValue("@Date", cwcDate);
            //                    cmd.Parameters.AddWithValue("@StationName", s.Split(',')[0].Trim());
            //                    cmd.Parameters.AddWithValue("@RFValue", js["dataValue"].ToString().Trim());
            //                    cmd.ExecuteNonQuery();
            //                    Console.WriteLine(s.Split(',')[0].Trim() + "," + cwcDate + "," + js["dataValue"].ToString().Trim());
            //                }
            //                catch (SqlException)
            //                {
            //                    cmd = new SqlCommand(
            //                        "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
            //                        con);
            //                    cmd.Parameters.AddWithValue("@dataDate", cwcDate);
            //                    cmd.Parameters.AddWithValue("@station", s.Split(',')[0].Trim());
            //                    cmd.Parameters.AddWithValue("@rfValue", js["dataValue"].ToString().Trim());
            //                    cmd.ExecuteNonQuery();
            //                    Console.WriteLine(s.Split(',')[0].Trim() + "," + cwcDate + "," + js["dataValue"].ToString().Trim() + " --value is updated");
            //                }


            //            }

            //        }
            //        catch (Exception exception)
            //        {
            //            Console.WriteLine(s.Split(',')[0] + "--------- data not avaialable");
            //            con.Close();
            //        }
            //    }
            //    catch (Exception exception)
            //    {
            //        //Console.WriteLine(s.Split(',')[0] + "--------- page not active");
            //        //logText.AppendLine(s.Split(',')[0] + "--------- page not active");
            //        Console.WriteLine("SHT");
            //        con.Close();
            //    }

            //}
            //Console.ForegroundColor = ConsoleColor.Blue;
            //Console.WriteLine("http://ffs.tamcnhp.com/ data are downloaded");
            //Console.ResetColor();
            #endregion

            #region PDF reader
            //PdfReader reader = new PdfReader(@"C:\Users\MMC\Downloads\daily.pdf");
            //int intPageNum = reader.NumberOfPages;
            //string[] words;
            //string line;
            //var text = PdfTextExtractor.GetTextFromPage(reader, 1, new LocationTextExtractionStrategy());

            //Console.WriteLine(text);
            ////for (int i = 1; i <= intPageNum; i++)
            ////{


            ////    words = text.Split('\n');
            ////    for (int j = 0, len = words.Length; j < len; j++)
            ////    {
            ////        line = Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(words[j]));
            ////    }
            ////}
            #endregion



            if (hitNumberRF>0)
            {
                if (rainfallWarning.Length == 0)
                {
                    rainfallWarning.AppendLine("More than 100 mm rainfall is not found");
                    File.WriteAllText("Rainfall_Log.txt", rainfallWarning.ToString());
                }
                else
                {
                    File.WriteAllText("Rainfall_Log.txt", rainfallWarning.ToString());
                }
                //File.WriteAllLines("Rainfall_Log.txt", rainfallWarning.ToString().Split());

            }
            else
            {
                rainfallWarning.AppendLine("You didn't hit any download button");
                File.WriteAllText("Rainfall_Log.txt", rainfallWarning.ToString());
            }

            if (hitNumberWL > 0)
            {
                if (waterLevelWaring.Length==0)
                {
                    waterLevelWaring.AppendLine("More than 100 mm rainfall is not found");
                    File.WriteAllText("WaterLevel_Log.txt", waterLevelWaring.ToString());
                }
                else
                {
                    File.WriteAllText("WaterLevel_Log.txt", waterLevelWaring.ToString());
                }

            }
            else
            {
                waterLevelWaring.AppendLine("You didn't hit any download button");
                File.WriteAllText("WaterLevel_Log.txt", waterLevelWaring.ToString());
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            hitNumberRF++;
            var gobalTime = DateTime.Now.Date.AddHours(8).AddMinutes(30);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("1st Website: http://202.54.31.7/citywx/city_weather.php");
            Console.ResetColor();
            var stationNameIDList = File.ReadAllLines(sht + @"\DatabaseSQL\IMD_CITY_List.txt");
            StringBuilder sb = new StringBuilder();
            WebClient client = new WebClient();
            int count_cityWeather = 0;
            con.Close();
            con.Open();
            for (int i = 0; i < stationNameIDList.Length; i++)
            {
                var StationNameAndID = stationNameIDList[i].Split(',');
                try
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    string htmlCode = client.DownloadString("https://city.imd.gov.in/citywx/city_weather.php?id=" + StationNameAndID[1]); //Station ID = StationNameAndID[0] https://city.imd.gov.in/citywx/city_weather.php?id=42492
                    HtmlAgilityPack.HtmlDocument doc = new HtmlAgilityPack.HtmlDocument();
                    doc.LoadHtml(htmlCode);
                    HtmlNodeCollection boldtext = doc.DocumentNode.SelectNodes(".//b");

                    //Console.WriteLine(boldtext[1].InnerText);
                    DateTime webDate = DateTime.Parse(boldtext[1].InnerText.Substring(7, 12)).AddHours(8).AddMinutes(30);

                    HtmlNodeCollection tables = doc.DocumentNode.SelectNodes("//table");
                    HtmlNodeCollection rows = tables[0].SelectNodes(".//tr");
                    HtmlNodeCollection col = rows[6].SelectNodes(".//td");

                    try
                    {
                        cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                        cmd.Parameters.AddWithValue("@Date", webDate);
                        cmd.Parameters.AddWithValue("@StationName", StationNameAndID[0].Trim());
                        cmd.Parameters.AddWithValue("@RFValue", col[1].InnerText.Trim());
                        cmd.ExecuteNonQuery();
                        Console.WriteLine(StationNameAndID[0].Trim() + "," + webDate + "," + col[1].InnerText.Trim());

                        richTextBoxDisplay1.SelectionColor = Color.Blue;
                        richTextBoxDisplay1.AppendText("\n" + StationNameAndID[0].Trim() + "," + webDate + "," + col[1].InnerText.Trim());
                        Application.DoEvents();
                        richTextBoxDisplay1.Focus();

                        try
                        {
                            if (float.Parse(col[1].InnerText.Trim()) > 100)
                            {
                                rainfallWarning.AppendLine(StationNameAndID[0].Trim() + "," + webDate + "," + col[1].InnerText.Trim());
                            }
                        }
                        catch (Exception)
                        {
                        }

                    }
                    catch (SqlException)
                    {
                        cmd = new SqlCommand(
                            "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                            con);
                        cmd.Parameters.AddWithValue("@dataDate", webDate);
                        cmd.Parameters.AddWithValue("@station", StationNameAndID[0].Trim());
                        cmd.Parameters.AddWithValue("@rfValue", col[1].InnerText.Trim());
                        cmd.ExecuteNonQuery();

                        richTextBoxDisplay1.SelectionColor = Color.Black;
                        richTextBoxDisplay1.AppendText("\n" + StationNameAndID[0].Trim() + "," + webDate + "," + col[1].InnerText.Trim() + " --value is updated");
                        Application.DoEvents();
                        richTextBoxDisplay1.Focus();

                        try
                        {
                            if (float.Parse(col[1].InnerText.Trim()) > 100)
                            {
                                rainfallWarning.AppendLine(StationNameAndID[0].Trim() + "," + webDate + "," + col[1].InnerText.Trim());
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }
                    //Console.WriteLine(webDate.ToString() + "," + StationNameAndID[1] + "," + col[1].InnerText.Trim());
                }
                catch (Exception)
                {
                    //Console.ForegroundColor = ConsoleColor.Red;
                    //Console.WriteLine("Problem in 5th Website: " + StationNameAndID[1] + " data not found.");
                    //Console.ResetColor();

                    richTextBoxDisplay1.SelectionColor = Color.Red;
                    richTextBoxDisplay1.AppendText("\n" + "Problem in 5th Website: " + StationNameAndID[0] + " data not found.");
                    Application.DoEvents();
                    richTextBoxDisplay1.Focus();
                    //con.Close();
                    continue;
                }
            }
            con.Close();

            richTextBoxDisplay1.SelectionColor = Color.HotPink;
            richTextBoxDisplay1.AppendText("\n" + "City Weather data downloaded has been completed");
            Application.DoEvents();
            richTextBoxDisplay1.Focus();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            hitNumberRF++;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("5th Website: http://hydrology.gov.np/");
            Console.ResetColor();
            var stationList = File.ReadAllLines(sht + @"\DatabaseSQL\All_Nepal_Station.txt");
            var numberofDaysRF = int.Parse(textBox1_DHM.Text);
            int countNepalHydrology = 0;
            foreach (var station_all in stationList)
            {
                try
                {
                    var station_ID = station_all.Split(',');
                    if (station_ID[2] == "RF")
                    {
                        var downloadDateFile = DateTime.Today.ToString("yyyy-MM-dd");
                        var stratDateTime = DateTime.Today.AddDays(-numberofDaysRF).AddHours(9);
                        var url_RF1 = "http://hydrology.gov.np/gss/api/observation?series_id=";
                        var url_RF2 = "&date_from=" + stratDateTime.ToString("yyyy-MM-dd") + "&date_to=" + downloadDateFile;
                        var urlFinal_rf = url_RF1 + station_ID[1] + url_RF2; http://hydrology.gov.np/gss/api/observation?series_id=13025&date_from=2024-05-01&date_to=2024-05-24
                        WebClient wb = new WebClient();
                        wb.Headers.Add("Content-Type", "text/xml");
                        wb.Encoding = Encoding.UTF8;
                        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                        var jsondataCWC = wb.DownloadString(urlFinal_rf);
                        dynamic jsonData = JsonConvert.DeserializeObject<dynamic>(jsondataCWC);
                        var dataRF = jsonData["data"];
                        float totalRain = 0;
                        float totalRain1 = 0;

                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        bool hour1 = true;
                        bool hour2 = true;
                        bool hour3 = true;
                        bool hour4 = true;
                        bool hour5 = true;
                        bool hour6 = true;
                        bool hour7 = true;
                        bool hour8 = true;
                        bool hour9 = true;
                        bool hour10 = true;
                        bool hour11 = true;
                        bool hour12 = true;
                        bool hour13 = true;
                        bool hour14 = true;
                        bool hour15 = true;
                        bool hour16 = true;
                        bool hour17 = true;
                        bool hour18 = true;
                        bool hour19 = true;
                        bool hour20 = true;
                        bool hour21 = true;
                        bool hour22 = true;
                        bool hour23 = true;
                        bool hour00 = true;


                        con.Close();
                        con.Open();
                        foreach (var VARIABLE in dataRF)
                        {
                            DateTime date = VARIABLE["datetime"];
                            JToken ss = VARIABLE["value"];
                            if (ss.Type != JTokenType.Null)
                            {
                                int hourTime = date.Hour; 

                                if (hourTime > 0 && hourTime <= 1  )
                                {
                                    if (hour00)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                            try
                                            {
                                                if (totalRain > 100)
                                                {
                                                    rainfallWarning.AppendLine(station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                                }
                                            }
                                            catch (Exception)
                                            {
                                            }

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                            try
                                            {
                                                if (totalRain > 100)
                                                {
                                                    rainfallWarning.AppendLine(station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                                }
                                            }
                                            catch (Exception)
                                            {
                                            }
                                        }

                                        //Console.WriteLine(date.AddHours(-1) + "," + station_ID[0] + "," + totalRain);
                                        totalRain = 0;
                                        hour00 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour1 = true;
                                }

                                else if (hourTime > 1 && hourTime <= 2)
                                {
                                    if (hour1)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour1 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour2 = true;
                                }

                                else if (hourTime > 2 && hourTime <= 3)
                                {
                                    if (hour2)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour2 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour3 = true;
                                }


                                else if (hourTime > 3 && hourTime <= 4)
                                {
                                    if (hour3)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour3 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour4 = true;
                                }
                                else if (hourTime > 4 && hourTime <= 5)
                                {
                                    if (hour4)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour4 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour5 = true;
                                }
                                else if (hourTime > 5 && hourTime <= 6)
                                {
                                    if (hour5)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour5 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour6 = true;
                                }
                                else if (hourTime > 6 && hourTime <= 7)
                                {
                                    if (hour6)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour6 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour7 = true;
                                }
                                else if (hourTime > 7 && hourTime <= 8)
                                {
                                    if (hour7)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour7 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour8 = true;
                                }
                                else if (hourTime > 8 && hourTime <= 9)
                                {
                                    if (hour8)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour8 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour9 = true;
                                }
                                else if (hourTime > 9 && hourTime <= 10)
                                {
                                    if (hour9)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour9 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour10 = true;
                                }
                                else if (hourTime > 10 && hourTime <= 11)
                                {
                                    if (hour10)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour10 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour11 = true;
                                }

                                else if (hourTime > 11 && hourTime <= 12)
                                {
                                    if (hour11)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour11 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour12 = true;
                                }
                                else if (hourTime > 12 && hourTime <= 13)
                                {
                                    if (hour12)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour12 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour13 = true;
                                }
                                else if (hourTime > 13 && hourTime <= 14)
                                {
                                    if (hour13)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour13 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour14 = true;
                                }
                                else if (hourTime > 14 && hourTime <= 15)
                                {
                                    if (hour14)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour14 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour15 = true;
                                }
                                else if (hourTime > 15 && hourTime <= 16)
                                {
                                    if (hour15)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour15 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour16 = true;
                                }
                                else if (hourTime > 16 && hourTime <= 17)
                                {
                                    if (hour16)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour16 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour17 = true;
                                }
                                else if (hourTime > 17 && hourTime <= 18)
                                {
                                    if (hour17)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour17 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour18 = true;
                                }

                                else if (hourTime > 18 && hourTime <= 19)
                                {
                                    if (hour18)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour18 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour19 = true;
                                }
                                else if (hourTime > 19 && hourTime <= 20)
                                {
                                    if (hour19)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour19 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour20 = true;
                                }

                                else if (hourTime > 20 && hourTime <= 21)
                                {
                                    if (hour20)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour20 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour21 = true;
                                }

                                else if (hourTime > 21 && hourTime <= 22)
                                {
                                    if (hour21)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour21 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour22 = true;
                                }

                                else if (hourTime > 22 && hourTime <= 23)
                                {
                                    if (hour22)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour22 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour23 = true;
                                }
                                else if ( hourTime == 0)
                                {
                                    if (hour23)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }
                                        totalRain = 0;
                                        hour23 = false;
                                    }
                                    totalRain = totalRain + float.Parse(ss.ToString());
                                    hour00 = true;
                                }
                            }
                        }
                        con.Close();
                    }
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            //Console.ForegroundColor = ConsoleColor.Blue;
            //Console.WriteLine("http://hydrology.gov.np/ data are downloaded");
            //Console.ResetColor();

            con.Close();

            richTextBoxDisplay1.SelectionColor = Color.HotPink;
            richTextBoxDisplay1.AppendText("\n" + "http://hydrology.gov.np/ data downloaded has been completed");
            Application.DoEvents();
            richTextBoxDisplay1.Focus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            hitNumberRF++;
            DateTime ForecastDate = TimePickerClass.textDate;
            var doesData = File.ReadAllLines(sht + @"\Input_Data\RF-DOES-RT.csv");
            var currentDate = ForecastDate.Day;
            var dateList = doesData[0].Split(',').ToList();
            con.Close();
            con.Open();
            if (dateList.Contains(currentDate.ToString()))
            {
                foreach (var item in doesData.Skip(1))
                {
                    try
                    {
                        var rfDataRaw = item.Split(',');
                        var stationName = rfDataRaw[0];
                        var rfData = rfDataRaw[currentDate];
                        var webDate = ForecastDate.AddHours(8).AddMinutes(30);
                        //Console.WriteLine(ForecastDate.AddHours(8).AddMinutes(30) + " ----" + stationName + "-- " + rfData);

                        try
                        {
                            cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                            cmd.Parameters.AddWithValue("@Date", webDate);
                            cmd.Parameters.AddWithValue("@StationName", stationName);
                            cmd.Parameters.AddWithValue("@RFValue", rfData);
                            cmd.ExecuteNonQuery();

                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                            richTextBoxDisplay1.AppendText("\n" + stationName + "," + webDate + "," + rfData);
                            Application.DoEvents();
                            richTextBoxDisplay1.Focus();
                            try
                            {
                                if (float.Parse(rfData) > 100)
                                {
                                    rainfallWarning.AppendLine(stationName + "," + webDate + "," + rfData);
                                }
                            }
                            catch (Exception)
                            {
                            }

                        }
                        catch (SqlException)
                        {
                            cmd = new SqlCommand(
                                "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                con);
                            cmd.Parameters.AddWithValue("@dataDate", webDate);
                            cmd.Parameters.AddWithValue("@station", stationName);
                            cmd.Parameters.AddWithValue("@rfValue", rfData);
                            cmd.ExecuteNonQuery();

                            richTextBoxDisplay1.SelectionColor = Color.Black;
                            richTextBoxDisplay1.AppendText("\n" + stationName + "," + webDate + "," + rfData + " --value is updated");
                            Application.DoEvents();
                            richTextBoxDisplay1.Focus();

                            try
                            {
                                if (float.Parse(rfData) > 100)
                                {
                                    rainfallWarning.AppendLine(stationName + "," + webDate + "," + rfData);
                                }
                            }
                            catch (Exception)
                            {
                            }
                        }
                    }
                    catch (Exception)
                    {
                        richTextBoxDisplay1.SelectionColor = Color.Red;
                        richTextBoxDisplay1.AppendText("\n" + "Please check the data format");
                        Application.DoEvents();
                        richTextBoxDisplay1.Focus();
                        //con.Close();
                    }
                }
            }
            else
            {
                richTextBoxDisplay1.SelectionColor = Color.Red;
                richTextBoxDisplay1.AppendText("\n" + ForecastDate + " ........ this data are not available");
                Application.DoEvents();
                richTextBoxDisplay1.Focus();
                //Console.WriteLine(ForecastDate + " ........ this data are not available");
                con.Close();
            }

            richTextBoxDisplay1.SelectionColor = Color.HotPink;
            richTextBoxDisplay1.AppendText("\n" + "DOES data downloaded has been completed");
            Application.DoEvents();
            richTextBoxDisplay1.Focus();
            con.Close();
        }

        private void RealTimeDataUpdating_Load(object sender, EventArgs e)
        {
            button3.Visible = true;
            //button7.Visible = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            OpenFileDialog od = new OpenFileDialog();
            od.Filter = "xls File|*.xls"; //.dfs0
            od.Multiselect = true;

            if (od.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var csvFilePath = od.FileNames;
                con.Close();
                con.Open();
                int csv = 1;
                List<string> csvAllPath = new List<string>();
                foreach (var item in csvFilePath)
                {
                    Aspose.Cells.Workbook workbook = new Workbook(item);
                    workbook.Save(sht + @"\Input_Data\"  + csv + ".csv", SaveFormat.Csv);
                    csvAllPath.Add(sht + @"\Input_Data\" + csv + ".csv");
                    

                    richTextBoxDisplay1.SelectionColor = Color.AliceBlue;
                    richTextBoxDisplay1.AppendText(item + " to convert " + csv + ".csv");
                    Console.WriteLine(item + " to convert " + csv + ".csv");
                    Application.DoEvents();
                    richTextBoxDisplay1.Focus();
                    csv++;
                }



                foreach (var s in csvAllPath)
                {
                    var rainfallFile = File.ReadAllLines(s);


                    var dateMonthYear = DateTime.ParseExact(rainfallFile[6].Split(',')[1].Split(' ')[rainfallFile[6].Split(',')[1].Split(' ').Length - 1].Trim(), "M/dd/yyyy", null, System.Globalization.DateTimeStyles.None);
                    Console.WriteLine(dateMonthYear);
                    var monthOfFile = dateMonthYear.Month;
                    var yearOfFile = dateMonthYear.Year;
                    //var state_ID = "";
                    //if (rainfallFile[5].Split(',')[2].Split(' ')[rainfallFile[5].Split(',')[2].Split(' ').Length - 1].Substring(0, 3) == "PRA")
                    //{
                    //    state_ID = "WMP";
                    //}
                    //else
                    //{
                    //}
                    var state_ID = rainfallFile[5].Split(',')[1].Split(' ')[rainfallFile[5].Split(',')[1].Split(' ').Length - 1].Substring(0, 3);

                    var dateList = rainfallFile[10].Split(',');

                    for (int i = 18; i < rainfallFile.Length; i++)
                    {
                        
                        var rfData = rainfallFile[i].Split(',');
                        for (int j = 1; j < rfData.Length; j++)
                        {
                            if (rfData[2] == "")
                            {
                                continue;
                            }
                            else
                            {
                                try
                                {
                                    var rainfallData = "";
                                    var currentDate = new DateTime(yearOfFile, monthOfFile, (int)Math.Ceiling(float.Parse(dateList[j]))).AddHours(8).AddMinutes(30);
                                    var stationName = rfData[0] + "_" + state_ID + "_IMD";
                                    if (rfData[j] != "")
                                    {
                                        rainfallData = rfData[j];
                                        //Console.WriteLine(currentDate + "   " + rfData[1] + "_" + state_ID + "_IMD" + "  " + rfData[j]);
                                    }
                                    else
                                    {
                                        continue;
                                        //var currentDate = new DateTime(yearOfFile, monthOfFile, (int)Math.Ceiling(float.Parse(dateList[j]))).AddHours(8).AddMinutes(30);
                                        //Console.WriteLine(currentDate + "   " + rfData[1] + "_" + state_ID + "_IMD" + "  " + "-");
                                    }

                                    try
                                    {
                                        cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                                        cmd.Parameters.AddWithValue("@Date", currentDate);
                                        cmd.Parameters.AddWithValue("@StationName", stationName);
                                        cmd.Parameters.AddWithValue("@RFValue", rainfallData);
                                        cmd.ExecuteNonQuery();

                                        richTextBoxDisplay1.SelectionColor = Color.Blue;
                                        richTextBoxDisplay1.AppendText("\n" + stationName + "," + currentDate + "," + rainfallData);
                                        Application.DoEvents();
                                        richTextBoxDisplay1.Focus();

                                    }
                                    catch (SqlException)
                                    {
                                        cmd = new SqlCommand(
                                            "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                                            con);
                                        cmd.Parameters.AddWithValue("@dataDate", currentDate);
                                        cmd.Parameters.AddWithValue("@station", stationName);
                                        cmd.Parameters.AddWithValue("@rfValue", rainfallData);
                                        cmd.ExecuteNonQuery();

                                        richTextBoxDisplay1.SelectionColor = Color.Black;
                                        richTextBoxDisplay1.AppendText("\n" + stationName + "," + currentDate + "," + rainfallData + " --value is updated");
                                        Application.DoEvents();
                                        richTextBoxDisplay1.Focus();
                                    }
                                }
                                catch (Exception)
                                {
                                    //throw;
                                }
                            }
                        }
                    }
                    Console.WriteLine(s + "------0k");
                }
                //con.Close();
            }

        }

        private void button8_Click(object sender, EventArgs e)
        {
            hitNumberWL++;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Website: http://hydrology.gov.np/");
            Console.ResetColor();
            var stationList = File.ReadAllLines(sht + @"\DatabaseSQL\Nepal_WL_Station.txt");
            var numberofDaysRF = int.Parse(textBox_DHM_WL.Text);
            int countNepalHydrology = 0;
            foreach (var station_all in stationList)
            {
                try
                {
                    var station_ID = station_all.Split(',');
                    if (station_ID[2] == "WL")
                    {
                        var downloadDateFile = DateTime.Today.ToString("yyyy-MM-dd");
                        var stratDateTime = DateTime.Today.AddDays(-numberofDaysRF).AddHours(9);
                        var url_RF1 = "http://hydrology.gov.np/gss/api/observation?series_id=";
                        var url_RF2 = "&date_from=" + stratDateTime.ToString("yyyy-MM-dd") + "&date_to=" + downloadDateFile;
                        var urlFinal_rf = url_RF1 + station_ID[1] + url_RF2;
                        WebClient wb = new WebClient();
                        wb.Headers.Add("Content-Type", "text/xml");
                        wb.Encoding = Encoding.UTF8;
                        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                        var jsondataCWC = wb.DownloadString(urlFinal_rf);
                        dynamic jsonData = JsonConvert.DeserializeObject<dynamic>(jsondataCWC);
                        var dataRF = jsonData["data"];
                        //float totalRain = 0;
                        //float totalRain1 = 0;

                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        //float totalRain1 = 0;
                        bool hour1 = true;
                        bool hour2 = true;
                        bool hour3 = true;
                        bool hour4 = true;
                        bool hour5 = true;
                        bool hour6 = true;
                        bool hour7 = true;
                        bool hour8 = true;
                        bool hour9 = true;
                        bool hour10 = true;
                        bool hour11 = true;
                        bool hour12 = true;
                        bool hour13 = true;
                        bool hour14 = true;
                        bool hour15 = true;
                        bool hour16 = true;
                        bool hour17 = true;
                        bool hour18 = true;
                        bool hour19 = true;
                        bool hour20 = true;
                        bool hour21 = true;
                        bool hour22 = true;
                        bool hour23 = true;
                        bool hour00 = true;


                        con.Close();
                        con.Open();
                        foreach (var VARIABLE in dataRF)
                        {
                            DateTime date = VARIABLE["datetime"];
                            JToken ss = VARIABLE["value"];
                            if (ss.Type != JTokenType.Null)
                            {
                                int hourTime = date.Hour;
                                float totalRain = float.Parse(ss.ToString());
                                if (hourTime > 0 && hourTime <= 1)
                                {
                                    if (hour00)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                            try
                                            {
                                                if (float.Parse(VARIABLE["dataValue"].ToString().Trim()) > 120)
                                                {
                                                    waterLevelWaring.AppendLine(station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                                }
                                            }
                                            catch (Exception)
                                            {

                                                //throw;
                                            }

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                            try
                                            {
                                                if (float.Parse(VARIABLE["dataValue"].ToString().Trim()) > 120)
                                                {
                                                    waterLevelWaring.AppendLine(station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                                }
                                            }
                                            catch (Exception)
                                            {

                                                //throw;
                                            }
                                        }

                                        //Console.WriteLine(date.AddHours(-1) + "," + station_ID[0] + "," + totalRain);

                                        hour00 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour1 = true;
                                }

                                else if (hourTime > 1 && hourTime <= 2)
                                {
                                    if (hour1)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                            try
                                            {
                                                if (float.Parse(VARIABLE["dataValue"].ToString().Trim()) > 120)
                                                {
                                                    waterLevelWaring.AppendLine(station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                                }
                                            }
                                            catch (Exception)
                                            {

                                                //throw;
                                            }

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                            try
                                            {
                                                if (float.Parse(VARIABLE["dataValue"].ToString().Trim()) > 120)
                                                {
                                                    waterLevelWaring.AppendLine(station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                                }
                                            }
                                            catch (Exception)
                                            {

                                                //throw;
                                            }
                                        }

                                        hour1 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour2 = true;
                                }

                                else if (hourTime > 2 && hourTime <= 3)
                                {
                                    if (hour2)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour2 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour3 = true;
                                }


                                else if (hourTime > 3 && hourTime <= 4)
                                {
                                    if (hour3)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour3 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour4 = true;
                                }
                                else if (hourTime > 4 && hourTime <= 5)
                                {
                                    if (hour4)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour4 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour5 = true;
                                }
                                else if (hourTime > 5 && hourTime <= 6)
                                {
                                    if (hour5)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour5 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour6 = true;
                                }
                                else if (hourTime > 6 && hourTime <= 7)
                                {
                                    if (hour6)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour6 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour7 = true;
                                }
                                else if (hourTime > 7 && hourTime <= 8)
                                {
                                    if (hour7)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour7 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour8 = true;
                                }
                                else if (hourTime > 8 && hourTime <= 9)
                                {
                                    if (hour8)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour8 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour9 = true;
                                }
                                else if (hourTime > 9 && hourTime <= 10)
                                {
                                    if (hour9)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour9 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour10 = true;
                                }
                                else if (hourTime > 10 && hourTime <= 11)
                                {
                                    if (hour10)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour10 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour11 = true;
                                }

                                else if (hourTime > 11 && hourTime <= 12)
                                {
                                    if (hour11)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour11 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour12 = true;
                                }
                                else if (hourTime > 12 && hourTime <= 13)
                                {
                                    if (hour12)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour12 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour13 = true;
                                }
                                else if (hourTime > 13 && hourTime <= 14)
                                {
                                    if (hour13)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour13 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour14 = true;
                                }
                                else if (hourTime > 14 && hourTime <= 15)
                                {
                                    if (hour14)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour14 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour15 = true;
                                }
                                else if (hourTime > 15 && hourTime <= 16)
                                {
                                    if (hour15)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour15 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour16 = true;
                                }
                                else if (hourTime > 16 && hourTime <= 17)
                                {
                                    if (hour16)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour16 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour17 = true;
                                }
                                else if (hourTime > 17 && hourTime <= 18)
                                {
                                    if (hour17)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour17 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour18 = true;
                                }

                                else if (hourTime > 18 && hourTime <= 19)
                                {
                                    if (hour18)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour18 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour19 = true;
                                }
                                else if (hourTime > 19 && hourTime <= 20)
                                {
                                    if (hour19)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour19 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour20 = true;
                                }

                                else if (hourTime > 20 && hourTime <= 21)
                                {
                                    if (hour20)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour20 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour21 = true;
                                }

                                else if (hourTime > 21 && hourTime <= 22)
                                {
                                    if (hour21)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour21 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour22 = true;
                                }

                                else if (hourTime > 22 && hourTime <= 23)
                                {
                                    if (hour22)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour22 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour23 = true;
                                }
                                else if (hourTime == 0)
                                {
                                    if (hour23)
                                    {
                                        try
                                        {
                                            cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                            cmd.Parameters.AddWithValue("@Date", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@StationName", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@RFValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Blue;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain);
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();

                                        }
                                        catch (SqlException)
                                        {
                                            cmd = new SqlCommand(
                                                "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                                con);
                                            cmd.Parameters.AddWithValue("@dataDate", date.AddHours(-1));
                                            cmd.Parameters.AddWithValue("@station", station_ID[0]);
                                            cmd.Parameters.AddWithValue("@rfValue", totalRain);
                                            cmd.ExecuteNonQuery();

                                            richTextBoxDisplay1.SelectionColor = Color.Black;
                                            richTextBoxDisplay1.AppendText("\n" + station_ID[0] + "," + date.AddHours(-1) + "," + totalRain + " --value is updated");
                                            Application.DoEvents();
                                            richTextBoxDisplay1.Focus();
                                        }

                                        hour23 = false;
                                    }
                                    totalRain = float.Parse(ss.ToString());
                                    hour00 = true;
                                }
                            }
                        }
                        con.Close();
                    }
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            //Console.ForegroundColor = ConsoleColor.Blue;
            //Console.WriteLine("http://hydrology.gov.np/ data are downloaded");
            //Console.ResetColor();

            con.Close();

            richTextBoxDisplay1.SelectionColor = Color.HotPink;
            richTextBoxDisplay1.AppendText("\n" + "http://hydrology.gov.np/ data downloaded has been completed");
            Application.DoEvents();
            richTextBoxDisplay1.Focus();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            OpenFileDialog od = new OpenFileDialog();
            od.Filter = "csv File|*.csv"; //.dfs0
            od.Multiselect = true;

            if (od.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                var csvFilePath = od.FileNames;
                foreach (var s in csvFilePath)
                {
                    var allWL_Data = File.ReadAllLines(s);
                    foreach (var item in allWL_Data.Skip(1))
                    {
                        var stationName = item.Split(',');
                        //var stationNameDistinct = stationName[stationName.Length - 1]
                        //    .Substring(0, stationName[stationName.Length - 1].Length - 7);

                        //var rainfall = new RainfallDFS0Reader(s);
                        //var dateRainfall = rainfall.DateTimeAxis;
                        //var valueRainfall = rainfall.DataAxis;
                        Console.WriteLine(stationName[0] + "--" + DateTime.Parse(stationName[1]).AddHours(6) + "---" + stationName[2]);

                        con.Open();

                        if ("-1E-35" == stationName[2].ToString().Trim())
                        {

                            try
                            {
                                cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                cmd.Parameters.AddWithValue("@Date", DateTime.Parse(stationName[1]).AddHours(6));
                                cmd.Parameters.AddWithValue("@StationName", stationName[0].Trim());
                                cmd.Parameters.AddWithValue("@RFValue", "-");
                                cmd.ExecuteNonQuery();
                                Console.WriteLine(stationName[0].Trim() + "," + DateTime.Parse(stationName[1]).AddHours(6) + "," + "-");
                            }
                            catch (SqlException)
                            {
                                cmd = new SqlCommand(
                                    "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                    con);
                                cmd.Parameters.AddWithValue("@dataDate", DateTime.Parse(stationName[1]).AddHours(6));
                                cmd.Parameters.AddWithValue("@station", stationName[0].Trim());
                                cmd.Parameters.AddWithValue("@rfValue", "-");
                                cmd.ExecuteNonQuery();
                                Console.WriteLine(stationName[0].Trim() + "," + DateTime.Parse(stationName[1]).AddHours(6) + "," + "-" + " value is updated");
                            }
                        }
                        else
                        {
                            try
                            {
                                cmd = new SqlCommand("INSERT INTO WaterLevel VALUES(@Date, @StationName, @RFValue)", con);
                                cmd.Parameters.AddWithValue("@Date", DateTime.Parse(stationName[1]).AddHours(6));
                                cmd.Parameters.AddWithValue("@StationName", stationName[0].Trim());
                                cmd.Parameters.AddWithValue("@RFValue", stationName[2].ToString());
                                cmd.ExecuteNonQuery();
                                Console.WriteLine(stationName[0].Trim() + "," + DateTime.Parse(stationName[1]).AddHours(6) + "," + stationName[2].ToString());
                            }
                            catch (SqlException)
                            {
                                cmd = new SqlCommand(
                                    "Update WaterLevel SET WL = @rfValue Where Date = @dataDate AND StationName= @station",
                                    con);
                                cmd.Parameters.AddWithValue("@dataDate", DateTime.Parse(stationName[1]).AddHours(6));
                                cmd.Parameters.AddWithValue("@station", stationName[0].Trim());
                                cmd.Parameters.AddWithValue("@rfValue", stationName[2].ToString());
                                cmd.ExecuteNonQuery();
                                Console.WriteLine(stationName[0].Trim() + "," + DateTime.Parse(stationName[1]).AddHours(6) + "," + stationName[2].ToString() + " value is updated");
                            }
                            //Console.WriteLine(stationNameDistinct + "," + dateRainfall[i] + "," + valueRainfall[i].ToString());
                        }
                        con.Close();
                    }
                }
            }

            Console.WriteLine("All Waterlevel data are updated");
        }

        private void btn_tibbat_Click(object sender, EventArgs e)
        {
            hitNumberRF++;
            string[] tibelList = File.ReadAllLines(motherPath[0] + @"\DatabaseSQL\China_Station_List.txt");
            SHT_DHI.shahadatapel_AT_gmail_DOT_com sht_iwmbd_org = new SHT_DHI.shahadatapel_AT_gmail_DOT_com(); // if you need any help send me mail here: shahadatapel@gmail.com or sht@iwmbd.org
            sht_iwmbd_org.tibetDataDownload(tibelList);
            var tibetData = sht_iwmbd_org.tibet_RF_data;
            con.Open();
            foreach (var VARIABLE in tibetData)
            {
                Console.WriteLine(VARIABLE);
                var date_Name_RF = VARIABLE.Split(',');
                try
                {
                    cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Parse( date_Name_RF[0].Trim()));
                    cmd.Parameters.AddWithValue("@StationName", date_Name_RF[1].Trim());
                    cmd.Parameters.AddWithValue("@RFValue", date_Name_RF[2].Trim());
                    cmd.ExecuteNonQuery();

                    richTextBoxDisplay1.SelectionColor = Color.Blue;
                    richTextBoxDisplay1.AppendText("\n" + date_Name_RF[1] + "," + date_Name_RF[0] + "," + date_Name_RF[2]);
                    Application.DoEvents();
                    richTextBoxDisplay1.Focus();

                    try
                    {
                        if (float.Parse(date_Name_RF[2].Trim()) > 100)
                        {
                            rainfallWarning.AppendLine(date_Name_RF[1] + "," + date_Name_RF[0] + "," + date_Name_RF[2]);
                        }
                    }
                    catch (Exception)
                    {
                    }

                }
                catch (SqlException)
                {
                    cmd = new SqlCommand(
                        "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                        con);
                    cmd.Parameters.AddWithValue("@dataDate", DateTime.Parse(date_Name_RF[0].Trim()));
                    cmd.Parameters.AddWithValue("@station", date_Name_RF[1].Trim());
                    cmd.Parameters.AddWithValue("@rfValue", date_Name_RF[2].Trim());
                    cmd.ExecuteNonQuery();

                    richTextBoxDisplay1.SelectionColor = Color.Black;
                    richTextBoxDisplay1.AppendText("\n" + date_Name_RF[1] + "," + date_Name_RF[0] + "," + date_Name_RF[2] + " --value is updated");
                    Application.DoEvents();
                    richTextBoxDisplay1.Focus();
                    try
                    {
                        if (float.Parse(date_Name_RF[2].Trim()) > 100)
                        {
                            rainfallWarning.AppendLine(date_Name_RF[1] + "," + date_Name_RF[0] + "," + date_Name_RF[2]);
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
            con.Close();

            con.Close();
            richTextBoxDisplay1.SelectionColor = Color.HotPink;
            richTextBoxDisplay1.AppendText("\n" + "http://tibet.com/ data downloaded has been completed");
            Application.DoEvents();
            richTextBoxDisplay1.Focus();

        }

        private void btn_MFD_Click(object sender, EventArgs e)
        {
            hitNumberRF++;
            SHT_DHI.shahadatapel_AT_gmail_DOT_com sht_iwmbd_org = new SHT_DHI.shahadatapel_AT_gmail_DOT_com(); // if you need any help send me mail here: shahadatapel@gmail.com or sht@iwmbd.org
            sht_iwmbd_org.mfd_dataDownload();
            var mdfData = sht_iwmbd_org.mfd_RF_data;
            con.Close();
            con.Open();

            foreach (var VARIABLE in mdfData)
            {
                //Console.WriteLine(VARIABLE);

                var date_Name_RF = VARIABLE.Split(',');

                var rainfalMFD = "";

                try
                {
                    rainfalMFD = float.Parse((date_Name_RF[2].Trim().Trim('*'))).ToString();
                }
                catch (Exception exception)
                {
                    rainfalMFD = 0.01.ToString();
                }

                try
                {
                    cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Parse(date_Name_RF[0].Trim()));
                    cmd.Parameters.AddWithValue("@StationName", date_Name_RF[1].Trim()+"_MFD");
                    cmd.Parameters.AddWithValue("@RFValue", rainfalMFD);
                    
                    cmd.ExecuteNonQuery();

                    richTextBoxDisplay1.SelectionColor = Color.Blue;
                    richTextBoxDisplay1.AppendText("\n" + date_Name_RF[1] + "_MFD" + "," + date_Name_RF[0] + "," + rainfalMFD);
                    Application.DoEvents();
                    richTextBoxDisplay1.Focus();
                    try
                    {
                        if (float.Parse(rainfalMFD) > 100)
                        {
                            rainfallWarning.AppendLine(date_Name_RF[1] + "_MFD" + "," + date_Name_RF[0] + "," + rainfalMFD);
                        }
                    }
                    catch (Exception)
                    {
                    }

                }
                catch (SqlException)
                {
                    cmd = new SqlCommand(
                        "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                        con);
                    cmd.Parameters.AddWithValue("@dataDate", DateTime.Parse(date_Name_RF[0].Trim()));
                    cmd.Parameters.AddWithValue("@station", date_Name_RF[1].Trim()+"_MFD");
                    cmd.Parameters.AddWithValue("@RFValue", rainfalMFD);
                   
                    cmd.ExecuteNonQuery();

                    richTextBoxDisplay1.SelectionColor = Color.Black;
                    richTextBoxDisplay1.AppendText("\n" + date_Name_RF[1]+"_MFD" + "," + date_Name_RF[0] + "," + rainfalMFD + " --value is updated");
                    Application.DoEvents();
                    richTextBoxDisplay1.Focus();
                    try
                    {
                        if (float.Parse(rainfalMFD) > 100)
                        {
                            rainfallWarning.AppendLine(date_Name_RF[1] + "_MFD" + "," + date_Name_RF[0] + "," + rainfalMFD);
                        }
                    }
                    catch (Exception)
                    {
                    }
                }

            }
            con.Close();
            richTextBoxDisplay1.SelectionColor = Color.HotPink;
            richTextBoxDisplay1.AppendText("\n" + "http://mfd.gov.np/ data downloaded has been completed");
            Application.DoEvents();
            richTextBoxDisplay1.Focus();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            SHT_DHI.shahadatapel_AT_gmail_DOT_com sht_iwmbd_org = new SHT_DHI.shahadatapel_AT_gmail_DOT_com(); // if you need any help send me mail here: shahadatapel@gmail.com or sht@iwmbd.org
            sht_iwmbd_org.kolkata_rf_download();
            var mdfData = sht_iwmbd_org.Kolkata_RF_data;
            con.Open();

            foreach (var VARIABLE in mdfData)
            {
                //Console.WriteLine(VARIABLE);

                var date_Name_RF = VARIABLE.Split(',');

                var rainfalMFD = "";

                try
                {
                    rainfalMFD = float.Parse((date_Name_RF[2].Trim().Trim('*'))).ToString();
                }
                catch (Exception exception)
                {
                    rainfalMFD = 0.01.ToString();
                }

                try
                {
                    cmd = new SqlCommand("INSERT INTO Rainfall VALUES(@Date, @StationName, @RFValue)", con);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Parse(date_Name_RF[0].Trim()).AddMinutes(-30));
                    cmd.Parameters.AddWithValue("@StationName", date_Name_RF[1].Trim() + "_IMD");
                    cmd.Parameters.AddWithValue("@RFValue", rainfalMFD);

                    cmd.ExecuteNonQuery();

                    richTextBoxDisplay1.SelectionColor = Color.Blue;
                    richTextBoxDisplay1.AppendText("\n" + date_Name_RF[1] + "_IMD" + "," + date_Name_RF[0] + "," + rainfalMFD);
                    Application.DoEvents();
                    richTextBoxDisplay1.Focus();

                }
                catch (SqlException)
                {
                    cmd = new SqlCommand(
                        "Update Rainfall SET RFValue = @rfValue Where Date = @dataDate AND StationName= @station",
                        con);
                    cmd.Parameters.AddWithValue("@dataDate", DateTime.Parse(date_Name_RF[0].Trim()).AddMinutes(-30));
                    cmd.Parameters.AddWithValue("@station", date_Name_RF[1].Trim() + "_IMD");
                    cmd.Parameters.AddWithValue("@RFValue", rainfalMFD);

                    cmd.ExecuteNonQuery();

                    richTextBoxDisplay1.SelectionColor = Color.Black;
                    richTextBoxDisplay1.AppendText("\n" + date_Name_RF[1] + "_IMD" + "," + date_Name_RF[0] + "," + rainfalMFD + " --value is updated");
                    Application.DoEvents();
                    richTextBoxDisplay1.Focus();
                }

            }
            con.Close();
            richTextBoxDisplay1.SelectionColor = Color.HotPink;
            richTextBoxDisplay1.AppendText("\n" + "http://kolkata.gov.np/ data downloaded has been completed");
            Application.DoEvents();
            richTextBoxDisplay1.Focus();
        }
    }
}
