namespace PuntoDeVentaLibreria.Forms
{
    partial class FormVentas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVentas));
            txtISBN = new TextBox();
            label1 = new Label();
            btnAgregarProducto = new Button();
            dgvCarrito = new DataGridView();
            label2 = new Label();
            lblSubtotal = new Label();
            label7 = new Label();
            label8 = new Label();
            btnFinalizarVenta = new Button();
            btnCancelarVenta = new Button();
            txtSubTotal = new TextBox();
            txtIVA = new TextBox();
            txtTotal = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            SuspendLayout();
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(245, 70);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(188, 31);
            txtISBN.TabIndex = 0;
            txtISBN.TextChanged += txtISBN_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(67, 73);
            label1.Name = "label1";
            label1.Size = new Size(85, 38);
            label1.TabIndex = 1;
            label1.Text = "ISBN";
            // 
            // btnAgregarProducto
            // 
            btnAgregarProducto.BackgroundImage = (Image)resources.GetObject("btnAgregarProducto.BackgroundImage");
            btnAgregarProducto.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregarProducto.Location = new Point(490, 73);
            btnAgregarProducto.Name = "btnAgregarProducto";
            btnAgregarProducto.Size = new Size(230, 46);
            btnAgregarProducto.TabIndex = 2;
            btnAgregarProducto.Text = "Agregar producto";
            btnAgregarProducto.UseVisualStyleBackColor = true;
            btnAgregarProducto.Click += btnAgregarProducto_Click;
            // 
            // dgvCarrito
            // 
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrito.Location = new Point(42, 138);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.RowHeadersWidth = 62;
            dgvCarrito.Size = new Size(898, 225);
            dgvCarrito.TabIndex = 3;
            dgvCarrito.CellContentClick += dgvCarrito_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(67, 393);
            label2.Name = "label2";
            label2.Size = new Size(129, 32);
            label2.TabIndex = 4;
            label2.Text = "SUBTOTAL";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(346, 402);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(0, 25);
            lblSubtotal.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            label7.ForeColor = Color.White;
            label7.Location = new Point(67, 503);
            label7.Name = "label7";
            label7.Size = new Size(100, 32);
            label7.TabIndex = 9;
            label7.Text = "TOTAL ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
            label8.ForeColor = Color.White;
            label8.Location = new Point(67, 450);
            label8.Name = "label8";
            label8.Size = new Size(132, 32);
            label8.TabIndex = 10;
            label8.Text = "IVA (16%)";
            // 
            // btnFinalizarVenta
            // 
            btnFinalizarVenta.BackgroundImage = (Image)resources.GetObject("btnFinalizarVenta.BackgroundImage");
            btnFinalizarVenta.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFinalizarVenta.Location = new Point(56, 579);
            btnFinalizarVenta.Name = "btnFinalizarVenta";
            btnFinalizarVenta.Size = new Size(250, 57);
            btnFinalizarVenta.TabIndex = 11;
            btnFinalizarVenta.Text = "FINALIZAR VENTA ";
            btnFinalizarVenta.UseVisualStyleBackColor = true;
            btnFinalizarVenta.Click += btnFinalizarVenta_Click;
            // 
            // btnCancelarVenta
            // 
            btnCancelarVenta.BackgroundImage = (Image)resources.GetObject("btnCancelarVenta.BackgroundImage");
            btnCancelarVenta.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCancelarVenta.Location = new Point(421, 579);
            btnCancelarVenta.Name = "btnCancelarVenta";
            btnCancelarVenta.Size = new Size(243, 57);
            btnCancelarVenta.TabIndex = 12;
            btnCancelarVenta.Text = "CANCELAR VENTA ";
            btnCancelarVenta.UseVisualStyleBackColor = true;
            btnCancelarVenta.Click += btnCancelarVenta_Click;
            // 
            // txtSubTotal
            // 
            txtSubTotal.Location = new Point(234, 387);
            txtSubTotal.Name = "txtSubTotal";
            txtSubTotal.Size = new Size(150, 31);
            txtSubTotal.TabIndex = 13;
            // 
            // txtIVA
            // 
            txtIVA.Location = new Point(245, 450);
            txtIVA.Name = "txtIVA";
            txtIVA.Size = new Size(150, 31);
            txtIVA.TabIndex = 14;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(245, 503);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(150, 31);
            txtTotal.TabIndex = 15;
            // 
            // FormVentas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1067, 671);
            Controls.Add(txtTotal);
            Controls.Add(txtIVA);
            Controls.Add(txtSubTotal);
            Controls.Add(btnCancelarVenta);
            Controls.Add(btnFinalizarVenta);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(lblSubtotal);
            Controls.Add(label2);
            Controls.Add(dgvCarrito);
            Controls.Add(btnAgregarProducto);
            Controls.Add(label1);
            Controls.Add(txtISBN);
            Name = "FormVentas";
            Text = "FormVentas";
            Load += FormVentas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtISBN;
        private Label label1;
        private Button btnAgregarProducto;
        private DataGridView dgvCarrito;
        private Label label2;
        private Label lblSubtotal;
        private Label label7;
        private Label label8;
        private Button btnFinalizarVenta;
        private Button btnCancelarVenta;
        private TextBox txtSubTotal;
        private TextBox txtIVA;
        private TextBox txtTotal;
    }
}