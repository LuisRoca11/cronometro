using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cronometro
{
    public partial class Form1 : Form
    {
        private int segundos = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            segundos++;
            TimeSpan tiempo = TimeSpan.FromSeconds(segundos);
            numCronometro.Text = tiempo.ToString(@"hh\:mm\:ss");
        }

        private void btnParar_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            segundos = 0;
            numCronometro.Text = segundos.ToString();
        }
    }
}
