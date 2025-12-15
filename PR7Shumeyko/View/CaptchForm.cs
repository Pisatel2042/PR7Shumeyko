using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR7Shumeyko.View
{
    public partial class CaptchForm : Form
    {
        public CaptchForm()
        {
            InitializeComponent();
        }
        private string Captch;
        private void timer1_Tick(object sender, EventArgs e)
        {
            createCapth();
        }

        private void textBoxCapch_TextChanged(object sender, EventArgs e)
        {
            if (textBoxCapch.Text == Captch)
            {
                Close();
            }



        }

        private void CaptchForm_Load(object sender, EventArgs e)
        {
            createCapth();
        }

        
        void createCapth()
        {
            timer1.Stop();
            string comb = "0123456789йцукенгшщзх";
            Captch = null;
            Random r = new Random();

            for (int i = 0; i < 5; i++)
            {
                Captch += comb[r.Next(comb.Length)];
                labelCapch.Text = Captch;
                timer1.Start();
            }

        }
    }
}
