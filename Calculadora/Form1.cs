using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        double acumulador=0;
        double numero1 = 0;
        double numero2 = 0;
        double resultado = 0;

        string operacion;
        public Form1()
        {
            InitializeComponent();
        }private void Form1_Load(object sender, EventArgs e){}

        

        private void boton0_Click(object sender, EventArgs e)
        {
            if(textBox1.Text=="0")
            {
                textBox1.Text = "0";
            }
            else 
            {
                textBox1.Text = "0";
            }
        }

        private void boton1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = "1";
            }
            else
            {
                textBox1.Text = "1";
            }
        }

        private void boton2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = "2";
            }
            else
            {
                textBox1.Text = "2";
            }
        }

        private void boton3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = "3";
            }
            else
            {
                textBox1.Text = "3";
            }
        }

        private void boton4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = "4";
            }
            else
            {
                textBox1.Text = "4";
            }
        }

        private void boton5_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = "5";
            }
            else
            {
                textBox1.Text = "5";
            }
        }

        private void boton6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = "6";
            }
            else
            {
                textBox1.Text = "6";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = "7";
            }
            else
            {
                textBox1.Text = "7";
            }
        }

        private void boton8_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = "8";
            }
            else
            {
                textBox1.Text = "8";
            }
        }

        private void boton9_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = "9";
            }
            else
            {
                textBox1.Text = "9";
            }
        }

        private void minus_Click(object sender, EventArgs e)
        {
            operacion = "-";
            numero1= double.Parse(textBox1.Text);
            textBox1.Text = "0";
            label1.Text = numero1.ToString() + operacion;
        }

        private void plus_Click(object sender, EventArgs e)
        {
            operacion = "+";
            numero1 = double.Parse(textBox1.Text);
            textBox1.Text = "0";
            label1.Text = numero1.ToString() + operacion; 
        }

        private void multi_Click(object sender, EventArgs e)
        {
            operacion = "x";
            numero1 = double.Parse(textBox1.Text);
            textBox1.Text = "0";
            label1.Text = numero1.ToString() + operacion;
        }

        private void divid_Click(object sender, EventArgs e)
        {
            operacion = "/";
            numero1 = double.Parse(textBox1.Text);
            textBox1.Text = "0";
            label1.Text = numero1.ToString() + operacion;
        }

        private void reset_Click(object sender, EventArgs e)
        {
            acumulador = 0;
            operacion = "";
            textBox1.Text = "";
            label1.Text = "0";
        }

        private void borrar_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1);
        }

        private void equal_Click(object sender, EventArgs e)
        {
            numero2 = double.Parse(textBox1.Text);
            label1.Text += numero2.ToString()+'=';
            switch(operacion)
            {
                case "+":
                    resultado=numero1+ numero2;
                    label1.Text +=resultado.ToString();
                    textBox1.Text = resultado.ToString();
                    break;
                case "-":
                    resultado=numero1- numero2;
                    label1.Text += resultado.ToString();
                    textBox1.Text = resultado.ToString();
                    break;
                case "x":
                    resultado = numero1 * numero2;
                    label1.Text += resultado.ToString();
                    textBox1.Text = resultado.ToString();
                    break;
                case "/":
                    resultado = numero1 / numero2;
                    label1.Text += resultado.ToString();
                    textBox1.Text = resultado.ToString();
                    break;
                default:
                    break;
            }
        }

    } 
}
