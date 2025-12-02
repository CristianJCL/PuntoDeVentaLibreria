namespace PuntoDeVentaLibreria.Forms
{
    partial class ReporteLibrosVendidos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReporteLibrosVendidos));
            label1 = new Label();
            label2 = new Label();
            cmbMes = new ComboBox();
            numericUpDown1 = new NumericUpDown();
            dataGridView1 = new DataGridView();
            btnExportarExcel = new Button();
            lblEstado = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(124, 78);
            label1.Name = "label1";
            label1.Size = new Size(61, 32);
            label1.TabIndex = 0;
            label1.Text = "Mes";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(118, 133);
            label2.Name = "label2";
            label2.Size = new Size(68, 32);
            label2.TabIndex = 1;
            label2.Text = "AÑO";
            // 
            // cmbMes
            // 
            cmbMes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMes.FormattingEnabled = true;
            cmbMes.Items.AddRange(new object[] { "Enero ", "Febrero ", "Marzo ", "Abril ", "Mayo", "Junio ", "Julio ", "Agosto ", "Septiembre ", "Octubre ", "Noviembre ", "Diciembre " });
            cmbMes.Location = new Point(216, 70);
            cmbMes.Name = "cmbMes";
            cmbMes.Size = new Size(182, 33);
            cmbMes.TabIndex = 2;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(205, 131);
            numericUpDown1.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(180, 31);
            numericUpDown1.TabIndex = 3;
            numericUpDown1.Value = new decimal(new int[] { 2025, 0, 0, 0 });
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 208);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1006, 225);
            dataGridView1.TabIndex = 4;
            // 
            // btnExportarExcel
            // 
            btnExportarExcel.BackgroundImage = (Image)resources.GetObject("btnExportarExcel.BackgroundImage");
            btnExportarExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportarExcel.Location = new Point(558, 70);
            btnExportarExcel.Name = "btnExportarExcel";
            btnExportarExcel.Size = new Size(224, 86);
            btnExportarExcel.TabIndex = 5;
            btnExportarExcel.Text = "GENERAR REPORTE ";
            btnExportarExcel.UseVisualStyleBackColor = true;
            btnExportarExcel.Click += btnExportarExcel_Click;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.BackColor = Color.Transparent;
            lblEstado.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.Location = new Point(418, 465);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(83, 32);
            lblEstado.TabIndex = 6;
            lblEstado.Text = "label3";
            // 
            // ReporteLibrosVendidos
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1067, 532);
            Controls.Add(lblEstado);
            Controls.Add(btnExportarExcel);
            Controls.Add(dataGridView1);
            Controls.Add(numericUpDown1);
            Controls.Add(cmbMes);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ReporteLibrosVendidos";
            Text = "ReporteLibrosVendidos";
            Load += ReporteLibrosVendidos_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cmbMes;
        private NumericUpDown numericUpDown1;
        private DataGridView dataGridView1;
        private Button btnExportarExcel;
        private Label lblEstado;
    }
}