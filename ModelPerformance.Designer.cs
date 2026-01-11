namespace FMISC.OtherForm
{
    partial class ModelPerformance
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModelPerformance));
            this.forecastStationListBox = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.R1_textBox = new System.Windows.Forms.TextBox();
            this.MAE1_textBox2 = new System.Windows.Forms.TextBox();
            this.NSE1_textBox3 = new System.Windows.Forms.TextBox();
            this.RMSE1_textBox4 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.RMSE2_textBox5 = new System.Windows.Forms.TextBox();
            this.NSE2_textBox6 = new System.Windows.Forms.TextBox();
            this.MAE2_textBox7 = new System.Windows.Forms.TextBox();
            this.R2_textBox8 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.RMSE3_textBox9 = new System.Windows.Forms.TextBox();
            this.NSE3_textBox10 = new System.Windows.Forms.TextBox();
            this.MAE3_textBox11 = new System.Windows.Forms.TextBox();
            this.R3_textBox12 = new System.Windows.Forms.TextBox();
            this.btn_performance_Report = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // forecastStationListBox
            // 
            this.forecastStationListBox.FormattingEnabled = true;
            this.forecastStationListBox.Location = new System.Drawing.Point(59, 67);
            this.forecastStationListBox.Name = "forecastStationListBox";
            this.forecastStationListBox.Size = new System.Drawing.Size(190, 498);
            this.forecastStationListBox.TabIndex = 0;
            this.forecastStationListBox.SelectedIndexChanged += new System.EventHandler(this.forecastStationListBox_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(111, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Station List";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(709, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Parameter";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label3.Location = new System.Drawing.Point(558, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "R2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label4.Location = new System.Drawing.Point(723, 126);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "MAE";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label5.Location = new System.Drawing.Point(898, 126);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 20);
            this.label5.TabIndex = 5;
            this.label5.Text = "NSE";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label6.Location = new System.Drawing.Point(1051, 126);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 20);
            this.label6.TabIndex = 6;
            this.label6.Text = "RMSE";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label7.Location = new System.Drawing.Point(365, 126);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 20);
            this.label7.TabIndex = 7;
            this.label7.Text = "Day";
            // 
            // R1_textBox
            // 
            this.R1_textBox.Location = new System.Drawing.Point(530, 224);
            this.R1_textBox.Name = "R1_textBox";
            this.R1_textBox.Size = new System.Drawing.Size(76, 20);
            this.R1_textBox.TabIndex = 8;
            // 
            // MAE1_textBox2
            // 
            this.MAE1_textBox2.Location = new System.Drawing.Point(702, 224);
            this.MAE1_textBox2.Name = "MAE1_textBox2";
            this.MAE1_textBox2.Size = new System.Drawing.Size(76, 20);
            this.MAE1_textBox2.TabIndex = 9;
            // 
            // NSE1_textBox3
            // 
            this.NSE1_textBox3.Location = new System.Drawing.Point(881, 224);
            this.NSE1_textBox3.Name = "NSE1_textBox3";
            this.NSE1_textBox3.Size = new System.Drawing.Size(76, 20);
            this.NSE1_textBox3.TabIndex = 10;
            // 
            // RMSE1_textBox4
            // 
            this.RMSE1_textBox4.Location = new System.Drawing.Point(1031, 224);
            this.RMSE1_textBox4.Name = "RMSE1_textBox4";
            this.RMSE1_textBox4.Size = new System.Drawing.Size(76, 20);
            this.RMSE1_textBox4.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label8.Location = new System.Drawing.Point(365, 224);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(51, 20);
            this.label8.TabIndex = 12;
            this.label8.Text = "Day-1";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label9.Location = new System.Drawing.Point(365, 342);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(51, 20);
            this.label9.TabIndex = 17;
            this.label9.Text = "Day-2";
            // 
            // RMSE2_textBox5
            // 
            this.RMSE2_textBox5.Location = new System.Drawing.Point(1031, 342);
            this.RMSE2_textBox5.Name = "RMSE2_textBox5";
            this.RMSE2_textBox5.Size = new System.Drawing.Size(76, 20);
            this.RMSE2_textBox5.TabIndex = 16;
            // 
            // NSE2_textBox6
            // 
            this.NSE2_textBox6.Location = new System.Drawing.Point(881, 342);
            this.NSE2_textBox6.Name = "NSE2_textBox6";
            this.NSE2_textBox6.Size = new System.Drawing.Size(76, 20);
            this.NSE2_textBox6.TabIndex = 15;
            // 
            // MAE2_textBox7
            // 
            this.MAE2_textBox7.Location = new System.Drawing.Point(702, 342);
            this.MAE2_textBox7.Name = "MAE2_textBox7";
            this.MAE2_textBox7.Size = new System.Drawing.Size(76, 20);
            this.MAE2_textBox7.TabIndex = 14;
            // 
            // R2_textBox8
            // 
            this.R2_textBox8.Location = new System.Drawing.Point(530, 342);
            this.R2_textBox8.Name = "R2_textBox8";
            this.R2_textBox8.Size = new System.Drawing.Size(76, 20);
            this.R2_textBox8.TabIndex = 13;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.WindowText;
            this.label10.Location = new System.Drawing.Point(365, 467);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(51, 20);
            this.label10.TabIndex = 22;
            this.label10.Text = "Day-3";
            // 
            // RMSE3_textBox9
            // 
            this.RMSE3_textBox9.Location = new System.Drawing.Point(1031, 467);
            this.RMSE3_textBox9.Name = "RMSE3_textBox9";
            this.RMSE3_textBox9.Size = new System.Drawing.Size(76, 20);
            this.RMSE3_textBox9.TabIndex = 21;
            // 
            // NSE3_textBox10
            // 
            this.NSE3_textBox10.Location = new System.Drawing.Point(881, 467);
            this.NSE3_textBox10.Name = "NSE3_textBox10";
            this.NSE3_textBox10.Size = new System.Drawing.Size(76, 20);
            this.NSE3_textBox10.TabIndex = 20;
            // 
            // MAE3_textBox11
            // 
            this.MAE3_textBox11.Location = new System.Drawing.Point(702, 467);
            this.MAE3_textBox11.Name = "MAE3_textBox11";
            this.MAE3_textBox11.Size = new System.Drawing.Size(76, 20);
            this.MAE3_textBox11.TabIndex = 19;
            // 
            // R3_textBox12
            // 
            this.R3_textBox12.Location = new System.Drawing.Point(530, 467);
            this.R3_textBox12.Name = "R3_textBox12";
            this.R3_textBox12.Size = new System.Drawing.Size(76, 20);
            this.R3_textBox12.TabIndex = 18;
            // 
            // btn_performance_Report
            // 
            this.btn_performance_Report.Location = new System.Drawing.Point(686, 541);
            this.btn_performance_Report.Name = "btn_performance_Report";
            this.btn_performance_Report.Size = new System.Drawing.Size(103, 33);
            this.btn_performance_Report.TabIndex = 23;
            this.btn_performance_Report.Text = "Report";
            this.btn_performance_Report.UseVisualStyleBackColor = true;
            this.btn_performance_Report.Click += new System.EventHandler(this.btn_performance_Report_Click);
            // 
            // ModelPerformance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1257, 595);
            this.Controls.Add(this.btn_performance_Report);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.RMSE3_textBox9);
            this.Controls.Add(this.NSE3_textBox10);
            this.Controls.Add(this.MAE3_textBox11);
            this.Controls.Add(this.R3_textBox12);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.RMSE2_textBox5);
            this.Controls.Add(this.NSE2_textBox6);
            this.Controls.Add(this.MAE2_textBox7);
            this.Controls.Add(this.R2_textBox8);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.RMSE1_textBox4);
            this.Controls.Add(this.NSE1_textBox3);
            this.Controls.Add(this.MAE1_textBox2);
            this.Controls.Add(this.R1_textBox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.forecastStationListBox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ModelPerformance";
            this.Text = "ModelPerformance";
            this.Load += new System.EventHandler(this.ModelPerformance_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox forecastStationListBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox R1_textBox;
        private System.Windows.Forms.TextBox MAE1_textBox2;
        private System.Windows.Forms.TextBox NSE1_textBox3;
        private System.Windows.Forms.TextBox RMSE1_textBox4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox RMSE2_textBox5;
        private System.Windows.Forms.TextBox NSE2_textBox6;
        private System.Windows.Forms.TextBox MAE2_textBox7;
        private System.Windows.Forms.TextBox R2_textBox8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox RMSE3_textBox9;
        private System.Windows.Forms.TextBox NSE3_textBox10;
        private System.Windows.Forms.TextBox MAE3_textBox11;
        private System.Windows.Forms.TextBox R3_textBox12;
        private System.Windows.Forms.Button btn_performance_Report;
    }
}