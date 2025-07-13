using Macdonals.dao;
using Macdonals.entidades;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;


using iTextSharp.text.pdf;
using iTextSharp.text;
using Macdonals.diseño;

namespace Macdonals.vistas
{
    public partial class Contabilidad : Form
    {

        public Contabilidad()
        {
            InitializeComponent();

        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {

            DateTime fechaInicio = dtpInicio.Value;
            DateTime fechaFin = dtpFin.Value;

            if (fechaInicio > fechaFin)
            {
                MessageBox.Show("La fecha de inicio no puede ser mayor que la fecha de fin.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                // Lógica para continuar con las fechas seleccionadas


                string fechaInicioStr = fechaInicio.ToString("yyyy-MM-dd HH:mm:ss");
                string fechaFinStr = fechaFin.ToString("yyyy-MM-dd HH:mm:ss");
                label4.Text = fechaInicioStr;
                label5.Text = fechaFinStr;

                Usuario usuario = new Usuario();
                usuario.FechaInicio = fechaInicio;
                usuario.FechaFinal = fechaFin;

                UsuarioDao baseDeDatos = new UsuarioDao();
                List<Usuario> listaDb = baseDeDatos.obtenerlistadoDeVentasPorFecha(usuario);


                actualizarLista(listaDb);


            }

        }

        private void LimpiarListaVentas() { lvVentas.Items.Clear(); }

        

        private void actualizarLista()
        {


            UsuarioDao baseDeDatos = new UsuarioDao();
            List<Usuario> listaDb = baseDeDatos.obtenerlistadoDeVentas();
            lvVentas.Items.Clear();

            decimal sumaTotal = 0; // Variable para acumular la suma del Total


            foreach (Usuario usuario in listaDb)
            {
                // Crear un nuevo ListViewItem con la primera columna (IdTicket)
                ListViewItem item = new ListViewItem(usuario.IdTicket.ToString());


                item.SubItems.Add(usuario.Fecha.ToString("yyyy-MM-dd HH:mm")); // Segunda columna
                item.SubItems.Add(usuario.Descuento.ToString("C"));             // Tercera columna (formato moneda)
                item.SubItems.Add(usuario.Recargo.ToString("C"));               // Cuarta columna (formato moneda)
                item.SubItems.Add(usuario.Total.ToString("C"));                 // Quinta columna (formato moneda)
                item.SubItems.Add(usuario.MedioDePago);                         // Sexta columna

                lvVentas.Items.Add(item);
                sumaTotal += usuario.Total; // Acumular total
            }
            lblTotal.Text = sumaTotal.ToString("C"); // Mostrar en formato moneda
            lblCantidad.Text = listaDb.Count.ToString();
            AjustarColumnas();

        }

        private void actualizarLista(List<Usuario> listaDb)
        {
            lvVentas.Items.Clear();

            decimal sumaTotal = 0;

            foreach (Usuario usuario in listaDb)
            {
                ListViewItem item = new ListViewItem(usuario.IdTicket.ToString());
                item.SubItems.Add(usuario.Fecha.ToString("yyyy-MM-dd HH:mm"));
                item.SubItems.Add(usuario.Descuento.ToString("C"));
                item.SubItems.Add(usuario.Recargo.ToString("C"));
                item.SubItems.Add(usuario.Total.ToString("C"));
                item.SubItems.Add(usuario.MedioDePago);

                lvVentas.Items.Add(item);
                sumaTotal += usuario.Total;
            }

            lblTotal.Text = sumaTotal.ToString("C");
            lblCantidad.Text = listaDb.Count.ToString();
            AjustarColumnas();
        }

        private void AjustarColumnas()
        {
            int anchoTotal = lvVentas.ClientSize.Width;
            int anchoColumna = anchoTotal / lvVentas.Columns.Count;

            foreach (ColumnHeader columna in lvVentas.Columns)
            {
                columna.Width = anchoColumna;
            }
        }

        private void pictureReporteVentas_Click(object sender, EventArgs e)
        {
            try
            {
                // Crear la aplicación de Excel
                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = false; // No mostrar la aplicación mientras se crea el archivo

                // Crear un nuevo libro y hoja
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];

                worksheet.Name = "Reporte Usuarios";

                // Agregar encabezados (columnas del ListView)
                for (int i = 0; i < lvVentas.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = lvVentas.Columns[i].Text; // Encabezados
                }

                // Agregar datos del ListView al Excel
                for (int i = 0; i < lvVentas.Items.Count; i++) // Filas
                {
                    for (int j = 0; j < lvVentas.Items[i].SubItems.Count; j++) // Columnas
                    {
                        worksheet.Cells[i + 2, j + 1] = lvVentas.Items[i].SubItems[j].Text; // Datos
                    }
                }

                // Determinar el rango dinámico basado en los datos
                int filas = lvVentas.Items.Count + 1; // Total filas (encabezados + datos)
                int columnas = lvVentas.Columns.Count; // Total columnas
                Excel.Range rangoDatos = worksheet.Range[
                    worksheet.Cells[1, 1],
                    worksheet.Cells[filas, columnas]
                ];

                // Crear la tabla en el rango dinámico
                Excel.ListObject tabla = worksheet.ListObjects.Add(
                    Excel.XlListObjectSourceType.xlSrcRange,
                    rangoDatos,
                    Type.Missing,
                    Excel.XlYesNoGuess.xlYes,
                    Type.Missing
                );


                // Aplicar un estilo de tabla (puedes cambiarlo a tu preferencia)
                tabla.TableStyle = "TableStyleMedium1";

                // Ajustar automáticamente las columnas
                rangoDatos.Columns.AutoFit();

                // Guardar el archivo
                //string rutaArchivo = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\ReporteUsuarios.xlsx";
                //workbook.SaveAs(rutaArchivo);

                string rutaDirectorio = @"C:\Reportes";
                string rutaArchivo = rutaDirectorio + @"\ReporteUsuarios.xlsx";

                if (!System.IO.Directory.Exists(rutaDirectorio))
                {
                    System.IO.Directory.CreateDirectory(rutaDirectorio);
                }

                // Cerrar Excel y liberar recursos
                workbook.Close();
                excelApp.Quit();

                MessageBox.Show("Reporte generado con éxito. Archivo guardado en: " + rutaArchivo, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureReporteTicket_Click(object sender, EventArgs e)
        {

            int.TryParse(txtIdTicket.Text, out int idTicket);
            Usuario usuario = new Usuario();
            usuario.Ticketid = idTicket;

            UsuarioDao usuarioDao = new UsuarioDao();
            int idVenta = usuarioDao.traerIdDeTicketEnEspecifico(usuario);

            if (idVenta == -1)
            {
                MessageBox.Show($"El ticket consultado no existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //------------------
            Cliente cliente = null;
            //Cliente cliente = new Cliente();
            cliente = usuarioDao.ObtenerDatosCliente(usuarioDao.TraerIdDeClienteEspecifico(idVenta));


            List<DetalleVenta> detallesVenta = usuarioDao.ObtenerDetallesVenta(idVenta);
            Ticket ticket = usuarioDao.ObtenerDatosTicket(idVenta);

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF Files|*.pdf";
            saveFileDialog.Title = "Guardar Factura";
            saveFileDialog.FileName = "Factura.pdf";


            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;
                Document document = new Document(PageSize.A4, 15, 15, 10, 10); // Márgenes más pequeños
                try
                {
                    PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                    document.Open();

                    // Fuente Courier New
                    iTextSharp.text.Font courierNew10 = iTextSharp.text.FontFactory.GetFont("Courier New", 10);
                    iTextSharp.text.Font courierNew10Bold = iTextSharp.text.FontFactory.GetFont("Courier New", 10, iTextSharp.text.Font.BOLD);
                    iTextSharp.text.Font courierNew12Bold = iTextSharp.text.FontFactory.GetFont("Courier New", 12, iTextSharp.text.Font.BOLD);

                    // Alineación centrada
                    Paragraph p = new Paragraph();
                    p.Alignment = Element.ALIGN_CENTER;

                    // Encabezado
                    p.Add(new iTextSharp.text.Chunk("FACTURA ELECTRONICA DE VENTA\n", courierNew12Bold));
                    p.Add(new iTextSharp.text.Chunk("----------------------\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Cadena Comercial prueba\nColombia S.A.S\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Nit. ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk("999999999-1\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("-----------------------\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("cra15 -15 -06 Bogotá D.C\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("-------------------------\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Teléfono: ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk($"{3045776694}\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Duvany8@gmail.com\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("-------------------------\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Factura Electrónica de venta:\n", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk("Código: ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk($"{idVenta}\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("---------------------\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Fecha: ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk($"{usuarioDao.traerFechaEnEspecifico(usuario)}\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("-----------------------\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Cajero: ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk($"anonimo\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Id: ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk($"9999999999\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("------------------------\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Cliente: ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk($"{cliente?.NombreCliente ?? "Anónimo"}\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Celular: ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk($"{cliente?.CelularCliente ?? "999999"}\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Correo: ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk($"{cliente?.CorreoCliente ?? "No aplica"}\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("-----------------------\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Forma de pago: ", courierNew10Bold));
                    string formaPago = usuarioDao.traerMedioDePagoEnEspecifico(usuario);///---------------------
                    p.Add(new iTextSharp.text.Chunk($"{formaPago}\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("--------------------------\n", courierNew10));
                    document.Add(p);

                    // Detalles de la Venta
                    PdfPTable table = new PdfPTable(3);
                    float[] widths = new float[] { 40f, 25f, 40f }; // Ajustar anchos de columna (suman 100)
                    table.SetWidths(widths);

                    // Calcular el ancho disponible para la tabla
                    float availableWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                    float tableWidth = availableWidth * 0.85f; // Usar el 85% del ancho disponible


                    table.HorizontalAlignment = Element.ALIGN_CENTER;
                    table.WidthPercentage = 38; // Ajustar ancho total de la tabla
                                                //table.DefaultCell.Border = Rectangle.NO_BORDER; // Quitar bordes de celda
                    table.DefaultCell.Border = iTextSharp.text.Rectangle.NO_BORDER; // Quitar bordes de celda


                    table.AddCell(new Phrase("Artículo", courierNew10Bold));
                    table.AddCell(new Phrase("Cantidad", courierNew10Bold));
                    table.AddCell(new Phrase("Valor", courierNew10Bold));


                    foreach (var detalle in detallesVenta)
                    {
                        table.AddCell(new Phrase(detalle.Producto, courierNew10));
                        table.AddCell(new Phrase(detalle.Cantidad.ToString(), courierNew10));
                        table.AddCell(new Phrase(detalle.Total.ToString("C"), courierNew10));
                    }

                    document.Add(table);
                    document.Add(new Paragraph("-------------------------", courierNew10) { Alignment = Element.ALIGN_CENTER });

                    Paragraph totales = new Paragraph();
                    totales.Alignment = Element.ALIGN_CENTER;
                    totales.Add(new iTextSharp.text.Chunk("Descuento: ", courierNew10Bold));
                    totales.Add(new iTextSharp.text.Chunk($"{ticket.Descuento:C}\n", courierNew10));
                    totales.Add(new iTextSharp.text.Chunk("Recargo: ", courierNew10Bold));
                    totales.Add(new iTextSharp.text.Chunk($"{ticket.Recargo:C}\n", courierNew10));
                    totales.Add(new iTextSharp.text.Chunk("Valor Total: ", courierNew10Bold));
                    totales.Add(new iTextSharp.text.Chunk($"{ticket.Total:C}\n", courierNew10Bold));
                    totales.Add(new iTextSharp.text.Chunk("--------------------------\n", courierNew10));
                    totales.Add(new iTextSharp.text.Chunk("Muchas Gracias Por su Compra", courierNew10));
                    document.Add(totales);
                    totales.Alignment = Element.ALIGN_CENTER;

                    document.Close();

                    MessageBox.Show("Factura generada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    /*
                    if (MessageBox.Show("¿Desea abrir la factura?", "Abrir PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(filePath);
                    }*/
                    if (MessageBox.Show("¿Desea abrir la factura?", "Abrir PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        try
                        {
                            var psi = new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = filePath,
                                UseShellExecute = true // Esto abre el archivo con la app asociada del sistema
                            };
                            System.Diagnostics.Process.Start(psi);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("No se pudo abrir el archivo PDF: " + ex.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al generar la factura: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            txtIdTicket.Text = "";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            SistemaDeSeguridad sistemaDeSeguridad = new SistemaDeSeguridad();
            sistemaDeSeguridad.Show();
            this.Hide();
        }

        private void ActualizarListView()
        {
            lvVentas.View = View.Details; // Asegurar que esté en vista de detalles
            lvVentas.FullRowSelect = true; // Resaltar toda la fila
            lvVentas.GridLines = true; // Líneas de cuadrícula
            lvVentas.BackColor = Color.White; // Fondo blanco

            // Cambiar el estilo de los encabezados
            lvVentas.OwnerDraw = true;
            lvVentas.DrawColumnHeader += (sender, e) =>
            {
                using (Brush brush = new SolidBrush(Color.FromArgb(204, 255, 204))) // Verde claro (estilo Excel)
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                }
                e.Graphics.DrawRectangle(Pens.Gray, e.Bounds); // Borde gris
                e.Graphics.DrawString(e.Header.Text, lvVentas.Font, Brushes.Black, e.Bounds);
            };

            // Cambiar el estilo de las celdas
            lvVentas.DrawSubItem += (sender, e) =>
            {
                e.DrawBackground();
                e.Graphics.DrawString(e.SubItem.Text, lvVentas.Font, Brushes.Black, e.Bounds);
            };
        }
        private void Contabilidad_Load(object sender, EventArgs e)
        {
            ActualizarListView();
            lblFecha.Text = DateTime.Today.ToString("d");
            actualizarLista();
            dtpInicio.Format = DateTimePickerFormat.Custom;
            dtpInicio.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            dtpFin.Format = DateTimePickerFormat.Custom;
            dtpFin.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            Designer designer = new Designer();
            //pictureReporteProveedor
            pictureReporteTicket.MouseEnter += pictureReporteTicket_MouseEnter;
            pictureReporteTicket.MouseLeave += pictureReporteTicket_MouseLeave;
            //pictureLimpiarProveedor
            pictureReporteVentas.MouseEnter += pictureReporteVentas_MouseEnter;
            pictureReporteVentas.MouseLeave += pictureReporteVentas_MouseLeave;

            groupBoxVentas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxVentas.BackColor = Color.White;  // Fondo interior claro

            designer.RedondearGroupBox(groupBoxVentas);
            // Cambiar apariencia de botones
            System.Windows.Forms.Button[] botones = { btnSalir, btnConsultar };
            foreach (var boton in botones)
            {
                boton.BackColor = Color.FromArgb(0, 150, 255); // Azul bonito
                boton.ForeColor = Color.WhiteSmoke;
                boton.FlatStyle = FlatStyle.Flat;
                boton.FlatAppearance.BorderSize = 0;
                boton.Cursor = Cursors.Hand;
                designer.AplicarBordesRedondeados(boton);

                // Efecto hover
                boton.MouseEnter += (s, ev) =>
                {
                    boton.BackColor = Color.FromArgb(0, 180, 255); // Azul aún más claro al pasar
                    boton.Font = new System.Drawing.Font(boton.Font.FontFamily, boton.Font.Size + 1, FontStyle.Bold);
                };
                boton.MouseLeave += (s, ev) =>
                {
                    boton.BackColor = Color.FromArgb(0, 150, 255); // Regresa a azul normal
                    boton.Font = new System.Drawing.Font(boton.Font.FontFamily, boton.Font.Size - 1, FontStyle.Bold);
                };
            }

        }

        // Evento cuando el mouse entra al PictureBox
        private void pictureReporteTicket_MouseEnter(object sender, EventArgs e)
        {
            pictureReporteTicket.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureReporteTicket.Size = new Size(
                pictureReporteTicket.Width + 10,
                pictureReporteTicket.Height + 10
            );
            pictureReporteTicket.Location = new System.Drawing.Point(
                pictureReporteTicket.Location.X - 5,
                pictureReporteTicket.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureReporteTicket_MouseLeave(object sender, EventArgs e)
        {
            pictureReporteTicket.BackColor = Color.Transparent; // Restaurar fondo
            pictureReporteTicket.Size = new Size(
                pictureReporteTicket.Width - 10,
                pictureReporteTicket.Height - 10
            );
            pictureReporteTicket.Location = new System.Drawing.Point(
                pictureReporteTicket.Location.X + 5,
                pictureReporteTicket.Location.Y + 5
            );
        }

        // Evento cuando el mouse entra al PictureBox
        private void pictureReporteVentas_MouseEnter(object sender, EventArgs e)
        {
            pictureReporteVentas.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureReporteVentas.Size = new Size(
                pictureReporteVentas.Width + 10,
                pictureReporteVentas.Height + 10
            );
            pictureReporteVentas.Location = new System.Drawing.Point(
                pictureReporteVentas.Location.X - 5,
                pictureReporteVentas.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureReporteVentas_MouseLeave(object sender, EventArgs e)
        {
            pictureReporteVentas.BackColor = Color.Transparent; // Restaurar fondo
            pictureReporteVentas.Size = new Size(
                pictureReporteVentas.Width - 10,
                pictureReporteVentas.Height - 10
            );
            pictureReporteVentas.Location = new System.Drawing.Point(
                pictureReporteVentas.Location.X + 5,
                pictureReporteVentas.Location.Y + 5
            );
        }
    }
}
