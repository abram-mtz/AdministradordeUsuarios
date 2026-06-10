namespace AdministradordeUsuarios
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            tablaUsuarios = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            button2 = new Button();
            button3 = new Button();
            btnAgregar = new Button();
            Usuario = new Label();
            label2 = new Label();
            cmbRol = new ComboBox();
            txtNuevoUsuario = new TextBox();
            ((System.ComponentModel.ISupportInitialize)tablaUsuarios).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(245, 21);
            label1.Name = "label1";
            label1.Size = new Size(319, 30);
            label1.TabIndex = 0;
            label1.Text = "Sistema de Usuarios y Permisos";
            // 
            // tablaUsuarios
            // 
            tablaUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablaUsuarios.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            tablaUsuarios.Location = new Point(198, 143);
            tablaUsuarios.Name = "tablaUsuarios";
            tablaUsuarios.Size = new Size(437, 198);
            tablaUsuarios.TabIndex = 1;
            tablaUsuarios.CellClick += tablaUsuarios_CellClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "ID";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Usuario";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Rol";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Estado";
            Column4.Name = "Column4";
            // 
            // button2
            // 
            button2.Location = new Point(361, 347);
            button2.Name = "button2";
            button2.Size = new Size(134, 23);
            button2.TabIndex = 3;
            button2.Text = "Editar usuario";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(501, 347);
            button3.Name = "button3";
            button3.Size = new Size(134, 23);
            button3.TabIndex = 4;
            button3.Text = "Eliminar usuario";
            button3.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(504, 64);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(131, 23);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "Agregar Usuario";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // Usuario
            // 
            Usuario.AutoSize = true;
            Usuario.Location = new Point(171, 68);
            Usuario.Name = "Usuario";
            Usuario.Size = new Size(47, 15);
            Usuario.TabIndex = 6;
            Usuario.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(330, 68);
            label2.Name = "label2";
            label2.Size = new Size(24, 15);
            label2.TabIndex = 7;
            label2.Text = "Rol";
            // 
            // cmbRol
            // 
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(373, 64);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(99, 23);
            cmbRol.TabIndex = 8;
            // 
            // txtNuevoUsuario
            // 
            txtNuevoUsuario.Location = new Point(224, 64);
            txtNuevoUsuario.Name = "txtNuevoUsuario";
            txtNuevoUsuario.Size = new Size(100, 23);
            txtNuevoUsuario.TabIndex = 9;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 450);
            Controls.Add(txtNuevoUsuario);
            Controls.Add(cmbRol);
            Controls.Add(label2);
            Controls.Add(Usuario);
            Controls.Add(btnAgregar);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(tablaUsuarios);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Panel de Administración";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)tablaUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView tablaUsuarios;
        private Button button2;
        private Button button3;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Button btnAgregar;
        private Label Usuario;
        private Label label2;
        private ComboBox cmbRol;
        private TextBox txtNuevoUsuario;
    }
}