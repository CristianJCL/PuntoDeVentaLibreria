namespace PuntoDeVentaLibreria.Forms
{
    partial class FormPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            btnVentas = new Button();
            btnReporteVentasEmpleado = new Button();
            btnCerrarsesión = new Button();
            btnReporteLibrosVendidos = new Button();
            btnMonitoreo = new Button();
            btnEmpleados = new Button();
            btnProductos = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnVentas
            // 
            btnVentas.BackgroundImage = (Image)resources.GetObject("btnVentas.BackgroundImage");
            btnVentas.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVentas.Location = new Point(248, 242);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(254, 92);
            btnVentas.TabIndex = 0;
            btnVentas.Text = "Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            btnVentas.Click += btnVentas_Click;
            // 
            // btnReporteVentasEmpleado
            // 
            btnReporteVentasEmpleado.BackgroundImage = (Image)resources.GetObject("btnReporteVentasEmpleado.BackgroundImage");
            btnReporteVentasEmpleado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReporteVentasEmpleado.Location = new Point(41, 361);
            btnReporteVentasEmpleado.Name = "btnReporteVentasEmpleado";
            btnReporteVentasEmpleado.Size = new Size(181, 67);
            btnReporteVentasEmpleado.TabIndex = 1;
            btnReporteVentasEmpleado.Text = "Reporte ventas empleado ";
            btnReporteVentasEmpleado.UseVisualStyleBackColor = true;
            btnReporteVentasEmpleado.Click += btnReporteVentasEmpleado_Click;
            // 
            // btnCerrarsesión
            // 
            btnCerrarsesión.BackgroundImage = (Image)resources.GetObject("btnCerrarsesión.BackgroundImage");
            btnCerrarsesión.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCerrarsesión.Location = new Point(300, 392);
            btnCerrarsesión.Name = "btnCerrarsesión";
            btnCerrarsesión.Size = new Size(182, 36);
            btnCerrarsesión.TabIndex = 2;
            btnCerrarsesión.Text = "Cerrar sesión";
            btnCerrarsesión.UseVisualStyleBackColor = true;
            btnCerrarsesión.Click += btnCerrarsesión_Click;
            // 
            // btnReporteLibrosVendidos
            // 
            btnReporteLibrosVendidos.BackgroundImage = (Image)resources.GetObject("btnReporteLibrosVendidos.BackgroundImage");
            btnReporteLibrosVendidos.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnReporteLibrosVendidos.Location = new Point(571, 375);
            btnReporteLibrosVendidos.Name = "btnReporteLibrosVendidos";
            btnReporteLibrosVendidos.Size = new Size(194, 69);
            btnReporteLibrosVendidos.TabIndex = 3;
            btnReporteLibrosVendidos.Text = "Reporte libros vendidos ";
            btnReporteLibrosVendidos.UseVisualStyleBackColor = true;
            btnReporteLibrosVendidos.Click += btnReporteLibrosVendidos_Click;
            // 
            // btnMonitoreo
            // 
            btnMonitoreo.BackgroundImage = (Image)resources.GetObject("btnMonitoreo.BackgroundImage");
            btnMonitoreo.Font = new Font("Segoe UI Black", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMonitoreo.Location = new Point(51, 142);
            btnMonitoreo.Name = "btnMonitoreo";
            btnMonitoreo.Size = new Size(191, 61);
            btnMonitoreo.TabIndex = 4;
            btnMonitoreo.Text = "Monitoreo";
            btnMonitoreo.UseVisualStyleBackColor = true;
            btnMonitoreo.Click += btnMonitoreo_Click;
            // 
            // btnEmpleados
            // 
            btnEmpleados.BackgroundImage = (Image)resources.GetObject("btnEmpleados.BackgroundImage");
            btnEmpleados.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmpleados.Location = new Point(571, 145);
            btnEmpleados.Name = "btnEmpleados";
            btnEmpleados.Size = new Size(162, 61);
            btnEmpleados.TabIndex = 5;
            btnEmpleados.Text = "Empleados";
            btnEmpleados.UseVisualStyleBackColor = true;
            btnEmpleados.Click += btnEmpleados_Click;
            // 
            // btnProductos
            // 
            btnProductos.BackgroundImage = (Image)resources.GetObject("btnProductos.BackgroundImage");
            btnProductos.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProductos.Location = new Point(315, 138);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(141, 68);
            btnProductos.TabIndex = 6;
            btnProductos.Text = "Productos";
            btnProductos.UseVisualStyleBackColor = true;
            btnProductos.Click += btnProductos_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(219, 28);
            label1.Name = "label1";
            label1.Size = new Size(403, 74);
            label1.TabIndex = 7;
            label1.Text = "BIENVENIDOS";
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 460);
            Controls.Add(label1);
            Controls.Add(btnProductos);
            Controls.Add(btnEmpleados);
            Controls.Add(btnMonitoreo);
            Controls.Add(btnReporteLibrosVendidos);
            Controls.Add(btnCerrarsesión);
            Controls.Add(btnReporteVentasEmpleado);
            Controls.Add(btnVentas);
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            Load += FormPrincipal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnVentas;
        private Button btnReporteVentasEmpleado;
        private Button btnCerrarsesión;
        private Button btnReporteLibrosVendidos;
        private Button btnMonitoreo;
        private Button btnEmpleados;
        private Button btnProductos;
        private Label label1;
    }
}