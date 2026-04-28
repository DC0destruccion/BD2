using BD2.GUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BD2
{

    public partial class gui_login : Form
    {
        public gui_login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                BD.UsuarioDAO dao = new BD.UsuarioDAO();

                bool valido = dao.ValidarLogin(txt_usuario.Text, txt_clave.Text);

                if (valido)
                {
                    gui_menu menu = new gui_menu();
                    menu.Show();
                    this.Hide(); // Oculta el login
                }
                else
                {
                    MessageBox.Show("Usuario o clave incorrectos", "Error de inicio de sesión",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al intentar iniciar sesión: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
