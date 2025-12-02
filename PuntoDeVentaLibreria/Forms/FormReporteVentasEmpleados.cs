using MySql.Data.MySqlClient;
using OfficeOpenXml; 
using PuntoDeVentaLibreria.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;


namespace PuntoDeVentaLibreria.Forms
{
    /// <summary>
    /// Formulario que genera y exporta un reporte del monto total vendido por cada empleado
    /// filtrado entre un rango de fechas específico.
    /// 
    /// Funciones clave:
    /// - Consultar ventas agrupadas por empleado mediante <see cref="VentaDAO"/>.
    /// - Eliminar duplicados por empleado (tomando el mayor monto vendido).
    /// - Mostrar los datos ordenados en un <see cref="DataGridView"/>.
    /// - Exportar el reporte a un archivo Excel usando la librería <c>EPPlus</c>.
    ///
    /// Reglas:
    /// No elimina ni modifica registros históricos de ventas.
    /// Exporta solo datos ya calculados (subtotal, IVA, total).
    /// Se respeta el constraint FK de MySQL para empleados que no pueden eliminarse si tienen ventas.
    /// </summary>
    public partial class FormReporteVentasEmpleados : Form
    {
        
        private readonly ReporteDAO reporteDAO = new ReporteDAO();
        private readonly VentaDAO ventaDAO = new VentaDAO();
        public FormReporteVentasEmpleados()
        {
            InitializeComponent();
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

        }
        /// <summary>
        /// Genera la consulta de ventas por empleado entre fechas y exporta los datos a un archivo Excel (.xlsx).
        /// 
        /// Flujo
        /// 1. Leer fechas desde <see cref="DateTimePicker"/>
        /// 2. Consultar datos desde MySQL
        /// 3. Agrupar y ordenar por monto descendente
        /// 4. Pintar grid en UI
        /// 5. Guardar archivo Excel si el usuario lo autoriza
        ///
        /// No altera Insertar ni Actualizar existentes
        /// Solo exporta información CONSULTADA y ordenada
        /// </summary>

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                //  licencia para EPPlus 7+
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                DateTime inicio = dtpFechaInicio.Value.Date;
                DateTime fin = dtpFechaFin.Value.Date;

                // Consultar datos desde BD
                var data = ventaDAO.ObtenerVentasPorEmpleadoEntreFechas(inicio, fin);

                //  Eliminar duplicados por ID y tomar el que tenga mayor monto
                var dataUnica = data
                    .GroupBy(x => x.idEmpleado)
                    .Select(g => g.OrderByDescending(x => x.montoVendido).First())
                    .OrderByDescending(x => x.montoVendido)
                    .ToList();

                // Llenar el DataGridView ordenado
                dgvVentasEmpleados.Rows.Clear();
                foreach (var item in dataUnica)
                {
                    dgvVentasEmpleados.Rows.Add(
                        item.idEmpleado,
                        item.nombre,
                        item.montoVendido.ToString("0.00")
                    );
                }

                lblEstado.Text = $"Mostrando ventas del {inicio:d} al {fin:d} ✅";

                // --- EXPORTAR A EXCEL ---
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                    sfd.FileName = $"Reporte_Ventas_Empleados_{inicio:yyyyMMdd}_{fin:yyyyMMdd}.xlsx";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        FileInfo file = new FileInfo(sfd.FileName);

                        using (var package = new ExcelPackage())
                        {
                            var sheet = package.Workbook.Worksheets.Add("VentasPorEmpleado");

                            // Encabezados
                            sheet.Cells[1, 1].Value = "ID Empleado";
                            sheet.Cells[1, 2].Value = "Nombre";
                            sheet.Cells[1, 3].Value = "Monto Vendido";

                            // Llenar datos desde grid (ya vienen ordenados)
                            int row = 2;
                            foreach (DataGridViewRow r in dgvVentasEmpleados.Rows)
                            {
                                sheet.Cells[row, 1].Value = r.Cells[0].Value;
                                sheet.Cells[row, 2].Value = r.Cells[1].Value;
                                sheet.Cells[row, 3].Value = r.Cells[2].Value;
                                row++;
                            }

                            sheet.Cells[sheet.Dimension.Address].AutoFitColumns();

                            package.SaveAs(file);
                        }

                        MessageBox.Show("✅ Reporte generado en Excel y ordenado por monto (mayor a menor)",
                                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        lblEstado.Text += " | Excel exportado 📊";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Error al exportar Excel:\n" + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblEstado.Text = "Error ❌";
            }
        }
    }
}

