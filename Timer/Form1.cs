using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timer
{
    public partial class Form1 : Form
    {
        int contador=0;
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (contador > 0)
            {
                contador--;
                label1.Text=contador.ToString();
            }
            else
            {
                contador++;
                label1.Text = contador.ToString();
            }
            if (contador == 0)
                {
                    timer1.Stop();
                    MessageBox.Show("Termino el timer");
                }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            contador = int.Parse(textBox1.Text);
            label1.Text = contador.ToString();
            timer1.Start();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
