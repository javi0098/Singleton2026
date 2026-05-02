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

namespace Patron_Singleton
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            var sesion = Sesion.ObtenerInstancia();

            if (sesion.EstaLogueado())
            {
                label1.Text = "Usuario: "+sesion.Usuario;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Sesion.ObtenerInstancia().Logout();

            Form1 login = new Form1();
            login.Show();
            this.Close();
        }
    }
}
