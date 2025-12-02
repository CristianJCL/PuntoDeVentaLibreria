namespace PuntoDeVentaLibreria.Forms
{
    partial class FormAuditoria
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAuditoria));
            label1 = new Label();
            dgvAuditoria = new DataGridView();
            btnActualizarLista = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAuditoria).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(286, 32);
            label1.Name = "label1";
            label1.Size = new Size(703, 65);
            label1.TabIndex = 0;
            label1.Text = "MONITOREO DE PRODUCTOS ";
            // 
            // dgvAuditoria
            // 
            dgvAuditoria.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAuditoria.Location = new Point(1, 135);
            dgvAuditoria.Name = "dgvAuditoria";
            dgvAuditoria.RowHeadersWidth = 62;
            dgvAuditoria.Size = new Size(1106, 225);
            dgvAuditoria.TabIndex = 1;
            dgvAuditoria.CellContentClick += dgvAuditoria_CellContentClick;
            // 
            // btnActualizarLista
            // 
            btnActualizarLista.BackgroundImage = (Image)resources.GetObject("btnActualizarLista.BackgroundImage");
            btnActualizarLista.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnActualizarLista.Location = new Point(352, 418);
            btnActualizarLista.Name = "btnActualizarLista";
            btnActualizarLista.Size = new Size(323, 79);
            btnActualizarLista.TabIndex = 2;
            btnActualizarLista.Text = "ACTUALIZAR LISTA ";
            btnActualizarLista.UseVisualStyleBackColor = true;
            btnActualizarLista.Click += btnActualizarLista_Click;
            // 
            // FormAuditoria
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1143, 602);
            Controls.Add(btnActualizarLista);
            Controls.Add(dgvAuditoria);
            Controls.Add(label1);
            Name = "FormAuditoria";
            Text = "FormAuditoria";
            Load += FormAuditoria_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAuditoria).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvAuditoria;
        private Button btnActualizarLista;
    }
}