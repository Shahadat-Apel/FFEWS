
namespace FMISC.OtherForm
{
    partial class Forecast_Hydrograph
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.boundaryChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.listBox_WL = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.boundaryChart)).BeginInit();
            this.SuspendLayout();
            // 
            // boundaryChart
            // 
            this.boundaryChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "ChartArea1";
            this.boundaryChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            legend1.Position.Auto = false;
            legend1.Position.Height = 4.58891F;
            legend1.Position.Width = 16.11722F;
            legend1.Position.X = 80.88278F;
            this.boundaryChart.Legends.Add(legend1);
            this.boundaryChart.Location = new System.Drawing.Point(302, 3);
            this.boundaryChart.Name = "boundaryChart";
            series1.ChartArea = "ChartArea1";
            series1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series1.Legend = "Legend1";
            series1.Name = "Observe";
            series2.ChartArea = "ChartArea1";
            series2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series2.Legend = "Legend1";
            series2.Name = "Forecast";
            series2.YAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Date of Forecast";
            this.boundaryChart.Series.Add(series1);
            this.boundaryChart.Series.Add(series2);
            this.boundaryChart.Series.Add(series3);
            this.boundaryChart.Size = new System.Drawing.Size(1410, 890);
            this.boundaryChart.TabIndex = 8;
            this.boundaryChart.Text = "boundaryChart";
            title1.Name = "Title1";
            this.boundaryChart.Titles.Add(title1);
            this.boundaryChart.Click += new System.EventHandler(this.boundaryChart_Click);
            // 
            // listBox_WL
            // 
            this.listBox_WL.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listBox_WL.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_WL.FormattingEnabled = true;
            this.listBox_WL.ItemHeight = 18;
            this.listBox_WL.Location = new System.Drawing.Point(3, 3);
            this.listBox_WL.Name = "listBox_WL";
            this.listBox_WL.Size = new System.Drawing.Size(293, 886);
            this.listBox_WL.TabIndex = 9;
            this.listBox_WL.SelectedIndexChanged += new System.EventHandler(this.listBox_WL_SelectedIndexChanged);
            // 
            // Forecast_Hydrograph
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1724, 895);
            this.Controls.Add(this.listBox_WL);
            this.Controls.Add(this.boundaryChart);
            this.Name = "Forecast_Hydrograph";
            this.Text = "Flood_Hydrograph";
            this.Load += new System.EventHandler(this.Forecast_Hydrograph_Load);
            ((System.ComponentModel.ISupportInitialize)(this.boundaryChart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart boundaryChart;
        private System.Windows.Forms.ListBox listBox_WL;
    }
}