using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FMISC.OtherForm
{
    public partial class PopUpWindow : Form
    {
        public PopUpWindow()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
        }
        static string appPath = Application.StartupPath;
        static string[] motherPath = File.ReadAllLines("ModelPath.txt");
        static string sht = motherPath[0];

        private void PopUpWindow_Load(object sender, EventArgs e)
        {
            var errorFile = File.ReadAllLines(motherPath[0] + @"\MIKE11\Simulation\FF-Model-NAM_OPRTATION.Log");

            richTextBox1.SelectionColor = Color.Red;
            foreach (var item in errorFile)
            {
                richTextBox1.AppendText("\n" + item);
            }
            Application.DoEvents();
            richTextBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Process.Start(motherPath[0] + @"\MIKE11\Simulation\FF-Model-NAM_OPRTATION.sim11");
        }
    }
}
