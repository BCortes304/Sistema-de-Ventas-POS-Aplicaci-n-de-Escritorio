using Macdonals.dao;
using Macdonals.diseño;
using Macdonals.entidades;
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

namespace Macdonals.vistas
{
    public partial class GestionCliente : Form
    {
        public GestionCliente()
        {
            InitializeComponent();
        }

        private void ActualizarListView()
        {
            lvClientes.View = View.Details; // Asegurar que esté en vista de detalles
            lvClientes.FullRowSelect = true; // Resaltar toda la fila
            lvClientes.GridLines = true; // Líneas de cuadrícula
            lvClientes.BackColor = Color.White; // Fondo blanco

            // Cambiar el estilo de los encabezados
            lvClientes.OwnerDraw = true;
            lvClientes.DrawColumnHeader += (sender, e) =>
            {
                using (Brush brush = new SolidBrush(Color.FromArgb(204, 255, 204))) // Verde claro (estilo Excel)
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                }
                e.Graphics.DrawRectangle(Pens.Gray, e.Bounds); // Borde gris
                e.Graphics.DrawString(e.Header.Text, lvClientes.Font, Brushes.Black, e.Bounds);
            };

            // Cambiar el estilo de las celdas
            lvClientes.DrawSubItem += (sender, e) =>
            {
                e.DrawBackground();
                e.Graphics.DrawString(e.SubItem.Text, lvClientes.Font, Brushes.Black, e.Bounds);
            };
        }

        // Evento cuando el mouse entra al PictureBox
        private void pictureReporteCliente_MouseEnter(object sender, EventArgs e)
        {
            pictureReporteCliente.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureReporteCliente.Size = new Size(
                pictureReporteCliente.Width + 10,
                pictureReporteCliente.Height + 10
            );
            pictureReporteCliente.Location = new System.Drawing.Point(
                pictureReporteCliente.Location.X - 5,
                pictureReporteCliente.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureReporteCliente_MouseLeave(object sender, EventArgs e)
        {
            pictureReporteCliente.BackColor = Color.Transparent; // Restaurar fondo
            pictureReporteCliente.Size = new Size(
                pictureReporteCliente.Width - 10,
                pictureReporteCliente.Height - 10
            );
            pictureReporteCliente.Location = new System.Drawing.Point(
                pictureReporteCliente.Location.X + 5,
                pictureReporteCliente.Location.Y + 5
            );
        }
        private void GestionCliente_Load(object sender, EventArgs e)
        {
            ActualizarListView();
            actualizarLista();

            Designer designer = new Designer();
            //pictureReporteCliente
            pictureReporteCliente.MouseEnter += pictureReporteCliente_MouseEnter;
            pictureReporteCliente.MouseLeave += pictureReporteCliente_MouseLeave;
            groupBoxClientes.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxClientes.BackColor = Color.White;  // Fondo interior claro

            designer.RedondearGroupBox(groupBoxClientes);
            // Cambiar apariencia de botones
            System.Windows.Forms.Button[] botones = { btnSalir, btnEliminar};
            foreach (var boton in botones)
            {
                boton.BackColor = Color.FromArgb(0, 150, 255); // Azul bonito
                boton.ForeColor = Color.White;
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

        private void actualizarLista()
        {
            UsuarioDao usuarioDao = new UsuarioDao();
            List<Usuario> listaDb = usuarioDao.obtenerlistadoDeClientes();
            lvClientes.Items.Clear();
            foreach (Usuario usuario in listaDb)
            {
                // Crear un nuevo ListViewItem con la primera columna (IdCliente)
                ListViewItem item = new ListViewItem(usuario.IdCliente.ToString());

                // Agregar las columnas adicionales como subelementos
                item.SubItems.Add(usuario.NombreClientet);   // Segunda columna (nombreCliente)
                item.SubItems.Add(usuario.Celulart); // Tercera columna (celular)
                item.SubItems.Add(usuario.CorreoClientet);   // cuarta columna (correoCliente)
                item.SubItems.Add(usuario.FechaClientet.ToString("yyyy-MM-dd HH:mm")); // Quinta columna (fechaCliente)
                // Agregar el elemento completo al ListView
                lvClientes.Items.Add(item);
            }
            AjustarColumnas();
        }
        private void AjustarColumnas()
        {
            int anchoTotal = lvClientes.ClientSize.Width;
            int anchoColumna = anchoTotal / lvClientes.Columns.Count;

            foreach (ColumnHeader columna in lvClientes.Columns)
            {
                columna.Width = anchoColumna;
            }
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            SistemaDeSeguridad sistemaDeSeguridad = new SistemaDeSeguridad();
            sistemaDeSeguridad.Show();
            this.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                errorProvider1.SetError(txtDocumento, "El campo no puede estar vacio");
                MessageBox.Show("\"El campo documento no puede estar vacio\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (int.TryParse(txtDocumento.Text, out int documento))
            {
                ConfirmacionEliminarCliente confirmacionEliminarCliente = new ConfirmacionEliminarCliente();
                confirmacionEliminarCliente.ShowDialog();
                if (confirmacionEliminarCliente.BotonPresionado)
                {
                    Usuario usuario = new Usuario();
                    usuario.Documento = txtDocumento.Text;
                    UsuarioDao baseDeDatos = new UsuarioDao();
                    baseDeDatos.EliminarCliente(usuario);
                    actualizarLista();
                    if (baseDeDatos.filasEliminadas == true) { txtDocumento.Text = ""; }
                }
            }

            else { MessageBox.Show("El código de seguridad debe contener únicamente caracteres numéricos enteros.\ncódigo de seguridad es incorrecto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void pictureReporteCliente_Click(object sender, EventArgs e)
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
                for (int i = 0; i < lvClientes.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = lvClientes.Columns[i].Text; // Encabezados
                }

                // Agregar datos del ListView al Excel
                for (int i = 0; i < lvClientes.Items.Count; i++) // Filas
                {
                    for (int j = 0; j < lvClientes.Items[i].SubItems.Count; j++) // Columnas
                    {
                        worksheet.Cells[i + 2, j + 1] = lvClientes.Items[i].SubItems[j].Text; // Datos
                    }
                }

                // Determinar el rango dinámico basado en los datos
                int filas = lvClientes.Items.Count + 1; // Total filas (encabezados + datos)
                int columnas = lvClientes.Columns.Count; // Total columnas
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
    }
}
