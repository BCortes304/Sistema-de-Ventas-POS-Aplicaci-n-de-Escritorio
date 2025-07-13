using Macdonals.dao;
using Macdonals.diseño;
using Macdonals.entidades;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace Macdonals.vistas
{
    public partial class GestionUsuario : Form
    {
        //llamar a instancia
        private ErrorProvider errorProvider = new ErrorProvider();
        public GestionUsuario()
        {
            InitializeComponent();
        }


        private void ActualizarListView()
        {
            lvUsuarios.View = View.Details; // Asegurar que esté en vista de detalles
            lvUsuarios.FullRowSelect = true; // Resaltar toda la fila
            lvUsuarios.GridLines = true; // Líneas de cuadrícula
            lvUsuarios.BackColor = Color.White; // Fondo blanco

            // Cambiar el estilo de los encabezados
            lvUsuarios.OwnerDraw = true;
            lvUsuarios.DrawColumnHeader += (sender, e) =>
            {
                using (Brush brush = new SolidBrush(Color.FromArgb(204, 255, 204))) // Verde claro (estilo Excel)
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                }
                e.Graphics.DrawRectangle(Pens.Gray, e.Bounds); // Borde gris
                e.Graphics.DrawString(e.Header.Text, lvUsuarios.Font, Brushes.Black, e.Bounds);
            };

            // Cambiar el estilo de las celdas
            lvUsuarios.DrawSubItem += (sender, e) =>
            {
                e.DrawBackground();
                e.Graphics.DrawString(e.SubItem.Text, lvUsuarios.Font, Brushes.Black, e.Bounds);
            };
        }
        private void GestionUsuario_Load(object sender, EventArgs e)
        {
            ActualizarListView();
            Designer designer = new Designer();
            groupBoxPermisosDeUsuario.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxPermisosDeUsuario.BackColor = Color.WhiteSmoke;  // Fondo interior claro
            designer.RedondearGroupBox(groupBoxPermisosDeUsuario);

            // Cambiar apariencia de botones
            Button[] botones = { btnAgregarPermisos, btnEliminarUsuario, btnReporte, btnSalir };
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
                    boton.Font = new Font(boton.Font.FontFamily, boton.Font.Size + 1, FontStyle.Bold);
                };
                boton.MouseLeave += (s, ev) =>
                {
                    boton.BackColor = Color.FromArgb(0, 150, 255); // Regresa a azul normal
                    boton.Font = new Font(boton.Font.FontFamily, boton.Font.Size - 1, FontStyle.Bold);
                };
            }

            actualizarLista();
            string admin = "Administrador";
            string supervisor = "Supervisor";
            string vendedor = "Vendedor";
            cboListaDePermisos.Items.Add(admin);
            cboListaDePermisos.Items.Add(supervisor);
            cboListaDePermisos.Items.Add(vendedor);
            AjustarColumnas();
        }

        private void actualizarLista()
        {
            lvUsuarios.Items.Clear();
            UsuarioDao baseDeDatos = new UsuarioDao();
            List<Usuario> listaDb = baseDeDatos.obtenerlistadoDeEmpleados();
            foreach (Usuario usuario in listaDb)
            {
                // Crear un nuevo ListViewItem con la primera columna (Nombre)
                ListViewItem item = new ListViewItem(usuario.Nombre);
                // Agregar las columnas adicionales como subelementos
                item.SubItems.Add(usuario.Apellido);   // Segunda columna (Apellido)
                item.SubItems.Add(usuario.Documento); // Tercera columna (Documento)
                // Agregar el elemento completo al ListView
                lvUsuarios.Items.Add(item);
            }
        }
        private void AjustarColumnas()
        {
            int anchoTotal = lvUsuarios.ClientSize.Width;
            int anchoColumna = anchoTotal / lvUsuarios.Columns.Count;

            foreach (ColumnHeader columna in lvUsuarios.Columns)
            {
                columna.Width = anchoColumna;
            }
        }
        private void cboListaDePermisos_SelectedIndexChanged(object sender, EventArgs e) { }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            SistemaDeSeguridad sistemaDeSeguridad = new SistemaDeSeguridad();
            sistemaDeSeguridad.Show();
            this.Hide();
        }
        private void btnEliminarUsuario_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                errorProvider.SetError(txtDocumento, "El campo no puede estar vacio");
                MessageBox.Show("\"El campo documento no puede estar vacio\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (int.TryParse(txtDocumento.Text, out int documento))
            {
                ConfirmacionEliminarUsuario confirmacionEliminarUsuario = new ConfirmacionEliminarUsuario();
                confirmacionEliminarUsuario.ShowDialog();
                if (confirmacionEliminarUsuario.BontonPresionado)
                {
                    Usuario usuario = new Usuario();
                    usuario.Documento = txtDocumento.Text;
                    UsuarioDao baseDeDatos = new UsuarioDao();
                    baseDeDatos.Eliminar(usuario);
                    actualizarLista();
                    if (baseDeDatos.filasEliminadas == true) { txtDocumento.Text = ""; }
                }
            }
            else
            {
                MessageBox.Show("El código de seguridad debe contener únicamente caracteres numéricos enteros.\ncódigo de seguridad es incorrecto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarPermisos_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocumento1.Text))
            {
                errorProvider.SetError(txtDocumento1, "El campo no puede estar vacio");
                MessageBox.Show("\"El campo documento no puede estar vacio\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (cboListaDePermisos.SelectedIndex == -1)
            {
                errorProvider.SetError(cboListaDePermisos, "El campo no puede estar vacio");
                MessageBox.Show("\"Debes asignar un permiso\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
                if (cboListaDePermisos.Text == "Administrador")
                {
                    string documento = txtDocumento1.Text;
                    string vendedor = "1";

                    Usuario usuario = new Usuario();
                    usuario.Documento = documento;
                    usuario.permisos_usuarios_id = vendedor;
                    UsuarioDao baseDeDatos = new UsuarioDao();
                    baseDeDatos.updatePermisosDeUusuario(usuario);
                    if (baseDeDatos.filasDePermisosActualizada)
                    {
                        MessageBox.Show("Los permisos se han agregado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Logger.RegistrarError($"Los permisos se han agregado con éxito (Administrador).");
                    }

                    if (baseDeDatos.filasEliminadas == true) { txtDocumento1.Text = ""; }
                }

                if (cboListaDePermisos.Text == "Supervisor")
                {
                    string documento = txtDocumento1.Text;
                    string vendedor = "2";

                    Usuario usuario = new Usuario();
                    usuario.Documento = documento;
                    usuario.permisos_usuarios_id = vendedor;
                    UsuarioDao baseDeDatos = new UsuarioDao();
                    baseDeDatos.updatePermisosDeUusuario(usuario);

                    if (baseDeDatos.filasDePermisosActualizada)
                    {
                        MessageBox.Show("Los permisos se han agregado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Logger.RegistrarError($"Los permisos se han agregado con éxito (Supervisor).");
                    }
                    if (baseDeDatos.filasEliminadas == true) { txtDocumento1.Text = ""; }
                }

                if (cboListaDePermisos.Text == "Vendedor")
                {
                    string documento = txtDocumento1.Text;
                    string vendedor = "3";

                    Usuario usuario = new Usuario();
                    usuario.Documento = documento;
                    usuario.permisos_usuarios_id = vendedor;
                    UsuarioDao baseDeDatos = new UsuarioDao();
                    baseDeDatos.updatePermisosDeUusuario(usuario);

                    if (baseDeDatos.filasDePermisosActualizada)
                    {
                        MessageBox.Show("Los permisos se han agregado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Logger.RegistrarError($"Los permisos se han agregado con éxito (Vendedor).");
                    }
                    if (baseDeDatos.filasEliminadas == true) { txtDocumento1.Text = ""; }
                }
            }

        }

        private void btnReporte_Click(object sender, EventArgs e)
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
                for (int i = 0; i < lvUsuarios.Columns.Count; i++)
                {
                    worksheet.Cells[1, i + 1] = lvUsuarios.Columns[i].Text; // Encabezados
                }

                // Agregar datos del ListView al Excel
                for (int i = 0; i < lvUsuarios.Items.Count; i++) // Filas
                {
                    for (int j = 0; j < lvUsuarios.Items[i].SubItems.Count; j++) // Columnas
                    {
                        worksheet.Cells[i + 2, j + 1] = lvUsuarios.Items[i].SubItems[j].Text; // Datos
                    }
                }

                // Determinar el rango dinámico basado en los datos
                int filas = lvUsuarios.Items.Count + 1; // Total filas (encabezados + datos)
                int columnas = lvUsuarios.Columns.Count; // Total columnas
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
    }
}
