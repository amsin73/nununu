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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Если кнопка в исходном состоянии — меняем на "НАЖАЛИ!!!"
            if (button1.Text == "Кнопочка" && button1.BackColor == Color.LawnGreen)
            {
                button1.Text = "НАЖАЛИ!!!";
                button1.BackColor = Color.Red;
            }
            // Если уже в состоянии "НАЖАЛИ!!!" — открываем форму
            else if (button1.Text == "НАЖАЛИ!!!" && button1.BackColor == Color.Red)
            {
                var form2 = new Form2();
                form2.Show();
                this.Hide();
                // this.Hide(); // опционально: скрыть первую форму
            }
        }
    }
}
