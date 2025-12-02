namespace PuntoDeVentaLibreria.Forms
{
    partial class FormReporteVentasEmpleados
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormReporteVentasEmpleados));
            label1 = new Label();
            label2 = new Label();
            dtpFechaInicio = new DateTimePicker();
            dtpFechaFin = new DateTimePicker();
            btnExportarExcel = new Button();
            dgvVentasEmpleados = new DataGridView();
            idEmpleado = new DataGridViewTextBoxColumn();
            nombre = new DataGridViewTextBoxColumn();
            monto = new DataGridViewTextBoxColumn();
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVentasEmpleados).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 67);
            label1.Name = "label1";
            label1.Size = new Size(217, 32);
            label1.TabIndex = 0;
            label1.Text = "FECHA DE INICIO ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(38, 134);
            label2.Name = "label2";
            label2.Size = new Size(173, 32);
            label2.TabIndex = 1;
            label2.Text = "FECHA DE FIN";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Location = new Point(279, 75);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(300, 31);
            dtpFechaInicio.TabIndex = 2;
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Location = new Point(279, 134);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(300, 31);
            dtpFechaFin.TabIndex = 3;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.BackgroundImage = (Image)resources.GetObject("btnExportarExcel.BackgroundImage");
            btnExportarExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportarExcel.Location = new Point(621, 67);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(215, 71);
            btnExportarExcel.TabIndex = 4;
            btnExportarExcel.Text = "generar reporte";
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // dgvVentasEmpleados
            // 
            dgvVentasEmpleados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVentasEmpleados.Columns.AddRange(new DataGridViewColumn[] { idEmpleado, nombre, monto });
            dgvVentasEmpleados.Location = new Point(64, 227);
            dgvVentasEmpleados.Name = "dgvVentasEmpleados";
            dgvVentasEmpleados.RowHeadersWidth = 62;
            dgvVentasEmpleados.Size = new Size(745, 225);
            dgvVentasEmpleados.TabIndex = 5;
            // 
            // idEmpleado
            // 
            idEmpleado.HeaderText = "Clave";
            idEmpleado.MinimumWidth = 8;
            idEmpleado.Name = "idEmpleado";
            idEmpleado.ReadOnly = true;
            idEmpleado.Width = 150;
            // 
            // nombre
            // 
            nombre.HeaderText = "Nombre ";
            nombre.MinimumWidth = 8;
            nombre.Name = "nombre";
            nombre.ReadOnly = true;
            nombre.Width = 150;
            // 
            // monto
            // 
            monto.HeaderText = "Monto vendido";
            monto.MinimumWidth = 8;
            monto.Name = "monto";
            monto.ReadOnly = true;
            monto.Width = 150;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.BackColor = Color.Transparent;
            lblEstado.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(400, 474);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(83, 32);
            lblEstado.TabIndex = 6;
            lblEstado.Text = "label3";
            // 
            // FormReporteVentasEmpleados
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(986, 533);
            Controls.Add(lblEstado);
            Controls.Add(dgvVentasEmpleados);
            Controls.Add(btnExportarExcel);
            Controls.Add(dtpFechaFin);
            Controls.Add(dtpFechaInicio);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormReporteVentasEmpleados";
            Text = "FormReporteVentasEmpleados";
            ((System.ComponentModel.ISupportInitialize)dgvVentasEmpleados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker dtpFechaInicio;
        private DateTimePicker dtpFechaFin;
        private Button btnExportarExcel;
        private DataGridView dgvVentasEmpleados;
        private DataGridViewTextBoxColumn idEmpleado;
        private DataGridViewTextBoxColumn nombre;
        private DataGridViewTextBoxColumn monto;
        private Label lblEstado;
    }
}