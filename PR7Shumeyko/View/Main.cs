using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PR7Shumeyko.Model;

namespace PR7Shumeyko
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }
        ModelER modelER = new ModelER();    
        private void buttonEnter_Click(object sender, EventArgs e)
        {
            if(new ModelER().Users.Any(x => x.Login == LogintextBox.Text && x.Password == PasswordtextBox.Text))
            {
                MessageBox.Show("Пользователь найти");
                return;
            }
            MessageBox.Show("Пользователь  не найти");
            return;
        }
    }
}
