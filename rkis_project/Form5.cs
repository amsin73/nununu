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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            // Клик по форме
            this.Click += Form5_Click;
            // Клик по Label, чтобы тоже работало
            label1.Click += Form5_Click;
        }
        private void Form5_Load(object sender, EventArgs e)
        {
            // Центрируем Label по форме
            label1.Left = (this.ClientSize.Width - label1.Width) / 2;
            label1.Top = (this.ClientSize.Height - label1.Height) / 2;
        }
        private void Form5_Click(object sender, EventArgs e)
        {
            Application.Exit(); // полностью завершает проект
        }
    }
}
