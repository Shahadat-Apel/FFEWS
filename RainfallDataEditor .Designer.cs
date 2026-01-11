
namespace FMISC.OtherForm
{
    partial class RainfallDataEditor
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
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RainfallDataEditor));
            this.chart2_RFProcessing = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dataGridView3_Processing_RF = new System.Windows.Forms.DataGridView();
            this.listBox_ListProcessing = new System.Windows.Forms.ListBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1_StationName = new System.Windows.Forms.TextBox();
            this.textBox2_date = new System.Windows.Forms.TextBox();
            this.textBox3_RFValue = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox4_UpdateRFValue = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.Search_Box = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chart2_RFProcessing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3_Processing_RF)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // chart2_RFProcessing
            // 
            this.chart2_RFProcessing.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "ChartArea1";
            this.chart2_RFProcessing.ChartAreas.Add(chartArea1);
            legend1.Name = "Rainfall";
            legend1.Position.Auto = false;
            legend1.Position.Height = 2.749141F;
            legend1.Position.Width = 9.67033F;
            legend1.Position.X = 87.32967F;
            this.chart2_RFProcessing.Legends.Add(legend1);
            this.chart2_RFProcessing.Location = new System.Drawing.Point(595, 87);
            this.chart2_RFProcessing.Name = "chart2_RFProcessing";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Rainfall";
            series1.Name = "Series1";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime;
            this.chart2_RFProcessing.Series.Add(series1);
            this.chart2_RFProcessing.Size = new System.Drawing.Size(1253, 834);
            this.chart2_RFProcessing.TabIndex = 0;
            this.chart2_RFProcessing.Text = "chart1";
            title1.Name = "Title1";
            this.chart2_RFProcessing.Titles.Add(title1);
            // 
            // dataGridView3_Processing_RF
            // 
            this.dataGridView3_Processing_RF.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridView3_Processing_RF.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3_Processing_RF.Location = new System.Drawing.Point(264, 55);
            this.dataGridView3_Processing_RF.Name = "dataGridView3_Processing_RF";
            this.dataGridView3_Processing_RF.Size = new System.Drawing.Size(330, 866);
            this.dataGridView3_Processing_RF.TabIndex = 1;
            this.dataGridView3_Processing_RF.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView3_Processing_RF_CellContentClick);
            // 
            // listBox_ListProcessing
            // 
            this.listBox_ListProcessing.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listBox_ListProcessing.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_ListProcessing.FormattingEnabled = true;
            this.listBox_ListProcessing.ItemHeight = 18;
            this.listBox_ListProcessing.Location = new System.Drawing.Point(12, 55);
            this.listBox_ListProcessing.Name = "listBox_ListProcessing";
            this.listBox_ListProcessing.Size = new System.Drawing.Size(246, 868);
            this.listBox_ListProcessing.TabIndex = 4;
            this.listBox_ListProcessing.SelectedIndexChanged += new System.EventHandler(this.listBox_ListProcessing_SelectedIndexChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1127, 14);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(88, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "Update Data";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1_StationName
            // 
            this.textBox1_StationName.Location = new System.Drawing.Point(67, 19);
            this.textBox1_StationName.Name = "textBox1_StationName";
            this.textBox1_StationName.Size = new System.Drawing.Size(226, 20);
            this.textBox1_StationName.TabIndex = 6;
            this.textBox1_StationName.TextChanged += new System.EventHandler(this.textBox1_StationName_TextChanged);
            // 
            // textBox2_date
            // 
            this.textBox2_date.Location = new System.Drawing.Point(418, 19);
            this.textBox2_date.Name = "textBox2_date";
            this.textBox2_date.Size = new System.Drawing.Size(161, 20);
            this.textBox2_date.TabIndex = 7;
            // 
            // textBox3_RFValue
            // 
            this.textBox3_RFValue.Location = new System.Drawing.Point(726, 18);
            this.textBox3_RFValue.Name = "textBox3_RFValue";
            this.textBox3_RFValue.Size = new System.Drawing.Size(100, 20);
            this.textBox3_RFValue.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Sation:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(374, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Date:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(678, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Rainfall:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(899, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "New Rainfall:";
            // 
            // textBox4_UpdateRFValue
            // 
            this.textBox4_UpdateRFValue.Location = new System.Drawing.Point(974, 16);
            this.textBox4_UpdateRFValue.Name = "textBox4_UpdateRFValue";
            this.textBox4_UpdateRFValue.Size = new System.Drawing.Size(100, 20);
            this.textBox4_UpdateRFValue.TabIndex = 12;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.textBox4_UpdateRFValue);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.textBox3_RFValue);
            this.panel1.Controls.Add(this.textBox2_date);
            this.panel1.Controls.Add(this.textBox1_StationName);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Location = new System.Drawing.Point(595, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1253, 55);
            this.panel1.TabIndex = 16;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(353, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(85, 23);
            this.button2.TabIndex = 14;
            this.button2.Text = "Remove CRF";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Search_Box
            // 
            this.Search_Box.Location = new System.Drawing.Point(12, 15);
            this.Search_Box.Name = "Search_Box";
            this.Search_Box.Size = new System.Drawing.Size(233, 20);
            this.Search_Box.TabIndex = 15;
            this.Search_Box.Text = "Search by Station Name";
            this.Search_Box.TextChanged += new System.EventHandler(this.Search_Box_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(350, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(93, 13);
            this.label5.TabIndex = 17;
            this.label5.Text = "Rainfall Data (mm)";
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(1518, 59);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(174, 23);
            this.button3.TabIndex = 18;
            this.button3.Text = "Delete_Rainall Station from csv list";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(1722, 59);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(110, 23);
            this.button4.TabIndex = 19;
            this.button4.Text = "csv_upload";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(774, 61);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(228, 20);
            this.dateTimePicker1.TabIndex = 14;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(1167, 61);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(228, 20);
            this.dateTimePicker2.TabIndex = 20;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(706, 64);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 13);
            this.label7.TabIndex = 28;
            this.label7.Text = "Start Date";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1092, 64);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 13);
            this.label8.TabIndex = 29;
            this.label8.Text = "End Date";
            // 
            // RainfallDataEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1860, 933);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Search_Box);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.listBox_ListProcessing);
            this.Controls.Add(this.dataGridView3_Processing_RF);
            this.Controls.Add(this.chart2_RFProcessing);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "RainfallDataEditor";
            this.Text = "Rainfall Data Editor";
            this.Load += new System.EventHandler(this.RainfallDataEditor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart2_RFProcessing)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3_Processing_RF)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chart2_RFProcessing;
        private System.Windows.Forms.DataGridView dataGridView3_Processing_RF;
        private System.Windows.Forms.ListBox listBox_ListProcessing;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1_StationName;
        private System.Windows.Forms.TextBox textBox2_date;
        private System.Windows.Forms.TextBox textBox3_RFValue;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox4_UpdateRFValue;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox Search_Box;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}