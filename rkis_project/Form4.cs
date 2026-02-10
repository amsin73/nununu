using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace rkis_project
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        private void Form4_Load(object sender, EventArgs e)
        {
            button1.Dock = DockStyle.Fill;

        }
        private void button1_Click(object sender, EventArgs e)
        {
            var form5 = new Form5();
            form5.WindowState = FormWindowState.Maximized; // ← ВОТ ЭТА СТРОЧКА ДЕЛАЕТ МАГИЮ
            form5.Show();
            this.Hide();
        }
    }
}
