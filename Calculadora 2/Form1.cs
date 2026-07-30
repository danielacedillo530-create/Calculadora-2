using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
          if (text.Usuario.Text == "admin" && text.Contraseña.Text == "54412")
                {
                    this.Hide();
                    Form2 app = new Form2();
                    app.Show();
                }


                else
                {
                    MessageBox.Show("Sus Datos son Invalidos por favor intente de nuevo");
                }
            }
        }
    }
}
    

