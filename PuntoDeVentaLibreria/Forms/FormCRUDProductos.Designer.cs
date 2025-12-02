namespace PuntoDeVentaLibreria.Forms
{
    partial class FormCRUDProductos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCRUDProductos));
            label1 = new Label();
            dgvProductos = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtISBN = new TextBox();
            txtStock = new TextBox();
            txtPrecio = new TextBox();
            txtDescripcion = new TextBox();
            txtNombre = new TextBox();
            btnEliminar = new Button();
            btnGuardar = new Button();
            cmbTipoPasta = new ComboBox();
            btnActualizar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(388, 11);
            label1.Name = "label1";
            label1.Size = new Size(449, 54);
            label1.TabIndex = 0;
            label1.Text = "LISTA DE PRODUCTOS ";
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(12, 68);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 62;
            dgvProductos.Size = new Size(1128, 196);
            dgvProductos.TabIndex = 1;
            dgvProductos.CellContentClick += dgvProductos_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(12, 287);
            label2.Name = "label2";
            label2.Size = new Size(83, 32);
            label2.TabIndex = 2;
            label2.Text = "ISBN  ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(471, 303);
            label3.Name = "label3";
            label3.Size = new Size(187, 32);
            label3.TabIndex = 3;
            label3.Text = "TIPO DE PASTA";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(12, 555);
            label4.Name = "label4";
            label4.Size = new Size(96, 32);
            label4.TabIndex = 4;
            label4.Text = "STOCK ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(12, 485);
            label5.Name = "label5";
            label5.Size = new Size(106, 32);
            label5.TabIndex = 5;
            label5.Text = "PRECIO ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Transparent;
            label6.Location = new Point(12, 418);
            label6.Name = "label6";
            label6.Size = new Size(135, 25);
            label6.TabIndex = 6;
            label6.Text = "DESCRIPCIÓN ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Transparent;
            label7.Location = new Point(12, 352);
            label7.Name = "label7";
            label7.Size = new Size(132, 32);
            label7.TabIndex = 7;
            label7.Text = "NOMBRE  ";
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(127, 287);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(286, 31);
            txtISBN.TabIndex = 8;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(127, 555);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(286, 31);
            txtStock.TabIndex = 11;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(137, 479);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(286, 31);
            txtPrecio.TabIndex = 12;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(147, 418);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(266, 31);
            txtDescripcion.TabIndex = 13;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(147, 352);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(266, 31);
            txtNombre.TabIndex = 14;
            // 
            // btnEliminar
            // 
            btnEliminar.BackgroundImage = (Image)resources.GetObject("btnEliminar.BackgroundImage");
            btnEliminar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(810, 494);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(138, 46);
            btnEliminar.TabIndex = 18;
            btnEliminar.Text = "Eliminar ";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackgroundImage = (Image)resources.GetObject("btnGuardar.BackgroundImage");
            btnGuardar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.Location = new Point(799, 303);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(123, 60);
            btnGuardar.TabIndex = 19;
            btnGuardar.Text = "Guardar ";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // cmbTipoPasta
            // 
            cmbTipoPasta.FormattingEnabled = true;
            cmbTipoPasta.Items.AddRange(new object[] { "Tapa dura", "Tapa blanda" });
            cmbTipoPasta.Location = new Point(476, 377);
            cmbTipoPasta.Name = "cmbTipoPasta";
            cmbTipoPasta.Size = new Size(182, 33);
            cmbTipoPasta.TabIndex = 20;
            // 
            // btnActualizar
            // 
            btnActualizar.BackgroundImage = (Image)resources.GetObject("btnActualizar.BackgroundImage");
            btnActualizar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizar.Location = new Point(799, 398);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(149, 45);
            btnActualizar.TabIndex = 21;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // FormCRUDProductos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1144, 611);
            Controls.Add(btnActualizar);
            Controls.Add(cmbTipoPasta);
            Controls.Add(btnGuardar);
            Controls.Add(btnEliminar);
            Controls.Add(txtNombre);
            Controls.Add(txtDescripcion);
            Controls.Add(txtPrecio);
            Controls.Add(txtStock);
            Controls.Add(txtISBN);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dgvProductos);
            Controls.Add(label1);
            Name = "FormCRUDProductos";
            Text = "FormCRUDProductos";
            Load += FormCRUDProductos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvProductos;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtISBN;
        private TextBox txtStock;
        private TextBox txtPrecio;
        private TextBox txtDescripcion;
        private TextBox txtNombre;
        private Button btnEliminar;
        private Button btnGuardar;
        private ComboBox cmbTipoPasta;
        private Button btnActualizar;
    }
}