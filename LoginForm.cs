namespace AdministradordeUsuarios
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void Usuario(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;

            if (usuario == "abram.martinez" && contraseña == "12345")
            {
                MessageBox.Show("Bienvenido " + usuario);

                Form2 ventana = new Form2();
                ventana.usuarioActivo = usuario;
                ventana.Show();
                this.Hide();
            }
            else {
                MessageBox.Show("Usuario o contraseña incorrectos");
                    }
        }
    }
}
