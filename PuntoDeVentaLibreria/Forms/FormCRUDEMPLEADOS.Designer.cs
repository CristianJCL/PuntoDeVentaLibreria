namespace PuntoDeVentaLibreria.Forms
{
    partial class FormCRUDEMPLEADOS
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCRUDEMPLEADOS));
            label1 = new Label();
            dgvEmpleados = new DataGridView();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtClave = new TextBox();
            txtContrasena = new TextBox();
            txtNombre = new TextBox();
            btnGuardar = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            cmbTipoUsuario = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(186, 9);
            label1.Name = "label1";
            label1.Size = new Size(663, 65);
            label1.TabIndex = 0;
            label1.Text = "CATÁLOGO DE EMPLEADOS ";
            // 
            // dgvEmpleados
            // 
            dgvEmpleados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpleados.Location = new Point(12, 103);
            dgvEmpleados.Name = "dgvEmpleados";
            dgvEmpleados.RowHeadersWidth = 62;
            dgvEmpleados.Size = new Size(1018, 111);
            dgvEmpleados.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(276, 235);
            label2.Name = "label2";
            label2.Size = new Size(277, 32);
            label2.TabIndex = 2;
            label2.Text = "DATOS DEL EMPLEADO";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(33, 461);
            label4.Name = "label4";
            label4.Size = new Size(175, 32);
            label4.TabIndex = 4;
            label4.Text = "CONTRASEÑA";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(33, 343);
            label5.Name = "label5";
            label5.Size = new Size(125, 32);
            label5.TabIndex = 5;
            label5.Text = "NOMBRE ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(33, 288);
            label6.Name = "label6";
            label6.Size = new Size(94, 32);
            label6.TabIndex = 6;
            label6.Text = "CLAVE ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(33, 400);
            label7.Name = "label7";
            label7.Size = new Size(126, 32);
            label7.TabIndex = 7;
            label7.Text = "USUARIO ";
            // 
            // txtClave
            // 
            txtClave.Location = new Point(214, 285);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(292, 31);
            txtClave.TabIndex = 8;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(226, 461);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(286, 31);
            txtContrasena.TabIndex = 9;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(226, 337);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(286, 31);
            txtNombre.TabIndex = 11;
            // 
            // btnGuardar
            // 
            btnGuardar.BackgroundImage = (Image)resources.GetObject("btnGuardar.BackgroundImage");
            btnGuardar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGuardar.Location = new Point(627, 303);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(122, 42);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Agregar ";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackgroundImage = (Image)resources.GetObject("btnEliminar.BackgroundImage");
            btnEliminar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(637, 459);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(119, 57);
            btnEliminar.TabIndex = 15;
            btnEliminar.Text = "Eliminar ";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackgroundImage = (Image)resources.GetObject("btnEditar.BackgroundImage");
            btnEditar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.Location = new Point(627, 381);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(112, 44);
            btnEditar.TabIndex = 16;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // cmbTipoUsuario
            // 
            cmbTipoUsuario.FormattingEnabled = true;
            cmbTipoUsuario.Items.AddRange(new object[] { "admin", "empleado " });
            cmbTipoUsuario.Location = new Point(244, 406);
            cmbTipoUsuario.Name = "cmbTipoUsuario";
            cmbTipoUsuario.Size = new Size(281, 33);
            cmbTipoUsuario.TabIndex = 17;
            // 
            // FormCRUDEMPLEADOS
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1042, 588);
            Controls.Add(cmbTipoUsuario);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(txtNombre);
            Controls.Add(txtContrasena);
            Controls.Add(txtClave);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(dgvEmpleados);
            Controls.Add(label1);
            Name = "FormCRUDEMPLEADOS";
            Text = "FormCRUDEMPLEADOS";
            Load += FormCRUDEMPLEADOS_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvEmpleados;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtClave;
        private TextBox txtContrasena;
        private TextBox txtUsuario;
        private TextBox txtNombre;
        private ComboBox cboTipoUsuario;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnEliminar;
        private Button btnEditar;
        private ComboBox cmbTipoUsuario;
    }
}