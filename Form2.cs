using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace AdministradordeUsuarios
{
    public partial class Form2 : Form
    {
        public string usuarioActivo = "";

        public Form2()
        {
            InitializeComponent();
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            label1.Text = "Bienvenido " + usuarioActivo;

            cmbRol.Items.Add("Administrador");
            cmbRol.Items.Add("Usuario");
            cmbRol.Items.Add("Editor");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string usuario = Usuario.Text;
            string rol = cmbRol.Text;

            tablaUsuarios.Rows.Add(
                tablaUsuarios.Rows.Count,
                usuario,
                rol,
                "Activo"
            );
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void tablaUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tablaUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
          
        
            if (e.RowIndex >= 0 &&
                tablaUsuarios.Rows[e.RowIndex].Cells[1].Value != null)
            {
                txtNuevoUsuario.Text =
                    tablaUsuarios.Rows[e.RowIndex].Cells[1].Value.ToString();

                cmbRol.Text =
                    tablaUsuarios.Rows[e.RowIndex].Cells[2].Value.ToString();
            }
        
    }
    }
}
