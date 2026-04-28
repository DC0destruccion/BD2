using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BD2.GUI
{
    public partial class gui_menu : Form
    {
        public gui_menu()
        {
            InitializeComponent();
        }

        private void btt_respaldar_Click(object sender, EventArgs e)
        {
            try
            {
                BD.RespaldoBD respaldo = new BD.RespaldoBD();
                respaldo.CrearRespaldo(@"C:\Respaldos\BD2.bak");
                MessageBox.Show("Respaldo creado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear respaldo: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btt_serrar_Click(object sender, EventArgs e)
        {
            // Crear instancia del formulario de login
            gui_login login = new gui_login();

            // Mostrar el login
            login.Show();

            // Cerrar el menú actual
            this.Close();
        }
    }
}
