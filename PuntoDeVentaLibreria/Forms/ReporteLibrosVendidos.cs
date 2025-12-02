
using OfficeOpenXml;
using PuntoDeVentaLibreria.Data;
using PuntoDeVentaLibreria.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PuntoDeVentaLibreria.Forms
{
    /// <summary>
    /// Formulario para visualizar y exportar el reporte de libros vendidos,
    /// filtrado por <c>mes</c> y <c>año</c>.
    /// 
    /// - Consulta la base de datos mediante <see cref="ReporteDAO"/>.
    /// - Muestra resultados en un <see cref="DataGridView"/>.
    /// - Exporta a Excel usando <c>EPPlus</c> cuando el usuario lo solicita.
    ///
    /// Reglas
    /// No altera registros históricos de ventas.
    /// Si no hay ventas, informa al usuario sin intentar reordenar o exportar.
    /// </summary>
    public partial class ReporteLibrosVendidos : Form
    {
        /// <summary>
        /// DAO encargado de consultar información de libros vendidos agrupados por mes/año.
        /// </summary>
        private readonly ReporteDAO reporteDAO = new ReporteDAO();
        public ReporteLibrosVendidos()
        {
            InitializeComponent();
            CargarMeses();
            AsociarEventos();
            ConfigurarGrid();     
            ActualizarGrid();
        }
        /// <summary>
        /// Configura el grid para solo lectura y selección única por fila.
        /// </summary>
        private void ConfigurarGrid()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
        }
        /// <summary>
        /// Precarga los meses en el ComboBox y establece un valor inicial válido.
        /// </summary>
        private void CargarMeses()
        {
            
            cmbMes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMes.Items.AddRange(new string[]
            {
                "Enero","Febrero","Marzo","Abril","Mayo","Junio",
                "Julio","Agosto","Septiembre","Octubre","Noviembre","Diciembre"
            });
            cmbMes.SelectedIndex = 0; 
        }
        /// <summary>
        /// Asocia eventos del Mes y Año para refrescar el reporte automáticamente.
        /// </summary>
        private void AsociarEventos()
        {
            cmbMes.SelectedIndexChanged += (s, e) => ActualizarGrid();
            numericUpDown1.ValueChanged += (s, e) => ActualizarGrid();
            btnExportarExcel.Click += btnExportarExcel_Click;
        }
        /// <summary>
        /// Valida filtros antes de ejecutar la consulta a MySQL.
        /// 
        /// 
        /// </summary>
        /// <returns>True si los filtros son válidos, False si no.</returns>
        private bool ValidarFiltros()
        {

            if (cmbMes.SelectedIndex < 0)
            {
                MessageBox.Show("Debes seleccionar un mes", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMes.Focus();
                return false;
            }

            if (numericUpDown1.Value <= 0)
            {
                MessageBox.Show("Debes seleccionar un año válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDown1.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Consulta MySQL usando <see cref="ReporteDAO"/> y actualiza el grid (sin reordenar columnas inexistentes).
        /// </summary>
        private void ActualizarGrid()
        {
           
            if (!ValidarFiltros())
            {
                dataGridView1.DataSource = null;
                lblEstado.Text = "❌ Filtros no válidos";
                return;
            }

            int mes = cmbMes.SelectedIndex + 1;
            int anio = (int)numericUpDown1.Value;

            try
            {
                DataTable dt = reporteDAO.ObtenerLibrosVendidosPorMesAnio(mes, anio);

                if (dt == null || dt.Rows.Count == 0)
                {
                    dataGridView1.DataSource = null;
                    lblEstado.Text = "ℹ️ No hay ventas en ese periodo";
                    return;
                }

               
                dataGridView1.DataSource = dt;
                lblEstado.Text = "✅ Reporte actualizado";
            }
            catch (Exception ex)
            {
                dataGridView1.DataSource = null;
                lblEstado.Text = "❌ Error en BD";
                MessageBox.Show("Error al actualizar reporte:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            dataGridView1.Refresh();
        }


        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// Exporta el reporte actual a Excel sin afectar historial del POS.
        /// 
        /// - Usa SaveFileDialog para que el usuario decida dónde guardar.
        /// - Encabezados se generan dinámicamente desde el DataTable consultado.
        /// </summary>
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (!ValidarFiltros()) return;

            int mes = cmbMes.SelectedIndex + 1;
            int anio = (int)numericUpDown1.Value;

            try
            {
                // 1. Consultar BD y mostrar en grid
                DataTable dt = reporteDAO.ObtenerLibrosVendidosPorMesAnio(mes, anio);

                if (dt.Rows.Count == 0)
                {
                    dataGridView1.DataSource = null;
                    MessageBox.Show("ℹ️ No hay libros vendidos en ese periodo.", "Sin ventas",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                

                // 2. Exportar a Excel usando EPPlus
                OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                using var package = new ExcelPackage();
                var sheet = package.Workbook.Worksheets.Add("Libros Vendidos");

                // Encabezados dinámicos
                for (int i = 0; i < dt.Columns.Count; i++)
                    sheet.Cells[1, i + 1].Value = dt.Columns[i].ColumnName;

                // Datos
                for (int i = 0; i < dt.Rows.Count; i++)
                    for (int j = 0; j < dt.Columns.Count; j++)
                        sheet.Cells[i + 2, j + 1].Value = dt.Rows[i][j];

                // 3. Guardar el archivo
                using SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Archivos de Excel (*.xlsx)|*.xlsx";
                sfd.FileName = $"Reporte_Libros_{cmbMes.SelectedItem}_{anio}.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());
                    MessageBox.Show("✅ ¡Reporte Excel generado con éxito!", "Éxito",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al exportar a Excel:\n" + ex.Message, "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void ReporteLibrosVendidos_Load(object sender, EventArgs e)
        {
           
        }
    }
}
