using Macdonals.dao;
using Macdonals.diseño;
using Macdonals.entidades;
using Microsoft.Office.Interop.Excel;
using MySql.Data.MySqlClient;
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
//using TextBox = Microsoft.Office.Interop.Excel.TextBox;
namespace Macdonals.vistas
{
    public partial class Stock : Form
    {
        public Stock()
        {
            InitializeComponent();
        }
        private async void pictureAgregarProveedor_Click(object sender, EventArgs e)
        {

            //validar si los campos estan vacios avisar al usuario
            if (string.IsNullOrWhiteSpace(txtIdProveedor.Text)) { errorProvider1.SetError(txtIdProveedor, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtNombreProveedor.Text)) { errorProvider1.SetError(txtNombreProveedor, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtTelefonoProveedor.Text)) { errorProvider1.SetError(txtTelefonoProveedor, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtCorreoProveedor.Text)) { errorProvider1.SetError(txtCorreoProveedor, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtDireccionProveedor.Text)) { errorProvider1.SetError(txtDireccionProveedor, "El campo no puede estar vacio."); }
            //Crear una lista de los textbox a validar
            List<string> list = new List<string>();
            var campos = new List<System.Windows.Forms.TextBox> { txtIdProveedor, txtNombreProveedor, txtTelefonoProveedor, txtCorreoProveedor, txtDireccionProveedor };
            if (campos.Any(campo => string.IsNullOrEmpty(campo.Text)))
            {
                await Task.Delay(3000); //Retrasar 3 segundos
                MessageBox.Show("Los campos están incompletos. Por favor, diligéncielos completamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
                int.TryParse(txtIdProveedor.Text, out int idProveedor);
                //Enviamos informacion a la clase usuario 
                Usuario usuario = new Usuario();
                usuario.IdProveedor = idProveedor;
                usuario.NombreProveedor = txtNombreProveedor.Text;
                usuario.TelefonoProveedor = txtTelefonoProveedor.Text;
                usuario.CorreoProveedor = txtCorreoProveedor.Text;
                usuario.DireccionProveedor = txtDireccionProveedor.Text;

                UsuarioDao usuarioDao = new UsuarioDao();
                usuarioDao.insertProveedor(usuario);
                if (usuarioDao.proveedorAgregado)
                {
                    pictureLimpiarProveedor_Click(this, EventArgs.Empty);
                }

            }

        }
        public void pictureLimpiarProveedor_Click(object sender, EventArgs e)
        {
            txtIdProveedor.Clear();
            txtNombreProveedor.Clear();
            txtTelefonoProveedor.Clear();
            txtCorreoProveedor.Clear();
            txtDireccionProveedor.Clear();
        }

        private void pictureReporteProveedor_Click(object sender, EventArgs e)
        {
            try
            {
                // Crear la conexión a la base de datos
                UsuarioDao usuarioDao = new UsuarioDao();
                MySqlConnection conexion = usuarioDao.Conectar();

                if (conexion == null)
                {
                    MessageBox.Show("No se pudo conectar a la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Consulta SQL para obtener los proveedores
                string query = "SELECT id, nombre_proveedor, telefono, correo, direccion FROM proveedores";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                MySqlDataReader reader = comando.ExecuteReader();

                // Crear aplicación de Excel
                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = false;

                // Crear un libro y una hoja de Excel
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];
                worksheet.Name = "Reporte Proveedores";

                // Agregar encabezados
                string[] encabezados = { "ID", "Nombre Proveedor", "Teléfono", "Correo", "Dirección" };
                for (int i = 0; i < encabezados.Length; i++)
                {
                    worksheet.Cells[1, i + 1] = encabezados[i];
                }

                // Agregar los datos desde la base de datos
                int fila = 2;
                while (reader.Read())
                {
                    worksheet.Cells[fila, 1] = reader["id"].ToString();
                    worksheet.Cells[fila, 2] = reader["nombre_proveedor"].ToString();
                    worksheet.Cells[fila, 3] = reader["telefono"].ToString();
                    worksheet.Cells[fila, 4] = reader["correo"].ToString();
                    worksheet.Cells[fila, 5] = reader["direccion"].ToString();
                    fila++;
                }

                // Cerrar conexión a la base de datos
                reader.Close();
                conexion.Close();

                // Formatear como tabla
                Excel.Range rangoDatos = worksheet.Range["A1", $"E{fila - 1}"];
                rangoDatos.Columns.AutoFit(); // Ajustar ancho de columnas
                Excel.ListObject tabla = worksheet.ListObjects.Add(
                    Excel.XlListObjectSourceType.xlSrcRange,
                    rangoDatos,
                    Type.Missing,
                    Excel.XlYesNoGuess.xlYes,
                    Type.Missing
                );
                tabla.TableStyle = "TableStyleMedium1"; // Aplicar estilo de tabla (puedes cambiarlo)

                // Guardar el archivo en la carpeta "C:\Reportes"
                string rutaDirectorio = @"C:\Reporte";
                string rutaArchivo = rutaDirectorio + @"\ReporteProveedores.xlsx";

                if (!System.IO.Directory.Exists(rutaDirectorio))
                {
                    System.IO.Directory.CreateDirectory(rutaDirectorio);
                }

                // Cerrar Excel y liberar recursos
                workbook.Close();
                excelApp.Quit();

                MessageBox.Show($"Reporte generado con éxito.\nGuardado en: {rutaArchivo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void pictureAgregarproducto_Click(object sender, EventArgs e)
        {
            //validar si los campos estan vacios avisar al usuario
            if (string.IsNullOrWhiteSpace(txtIdProducto.Text)) { errorProvider1.SetError(txtIdProducto, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtNombreProducto.Text)) { errorProvider1.SetError(txtNombreProducto, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtPrecio.Text)) { errorProvider1.SetError(txtPrecio, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtCantidad.Text)) { errorProvider1.SetError(txtCantidad, "El campo no puede estar vacio."); }

            if (cboProveedor.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboProveedor, "Debe seleccionar un proveedor.");
                MessageBox.Show("Debe seleccionar un proveedor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Crear una lista de los TextBox a validar
            var campos = new List<System.Windows.Forms.TextBox> { txtIdProducto, txtNombreProducto, txtPrecio, txtCantidad };
            // Verificar si alguno de los campos está vacío
            if (campos.Any(campo => string.IsNullOrEmpty(campo.Text)))
            {
                await Task.Delay(2000); // Retrasar 3 segundos (3000 milisegundos)
                MessageBox.Show("Los campos están incompletos. Por favor, diligéncielos completamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Reemplazar punto (.) por coma (,) si es necesario
            string precioTexto = txtPrecio.Text.Replace('.', ',');

            if (int.TryParse(txtIdProducto.Text, out int idProducto))
            {

                if (decimal.TryParse(precioTexto, out decimal precio))
                {


                    if (int.TryParse(txtCantidad.Text, out int cantidad))
                    {
                        // Convertir los valores
                        int idProveedor = Convert.ToInt32(cboProveedor.SelectedValue); // Obtener solo el ID

                        //int.TryParse(cboProveedor.Text, out int proveedor);
                        Usuario usuario = new Usuario();
                        usuario.IdProducto = idProducto;
                        usuario.NombreProducto = txtNombreProducto.Text;
                        usuario.PrecioProducto = precio;
                        usuario.CantidadProducto = cantidad;
                        //usuario.proveedor = cboProveedor.Text;
                        usuario.IdProveedor = idProveedor; // Asignar solo el ID del proveedor

                        UsuarioDao usuarioDao = new UsuarioDao();
                        usuarioDao.insertProducto(usuario);

                        if (usuarioDao.productoAgregado)
                        {
                            pictureLimpiarProducto_Click(sender, new EventArgs());
                        }
                    }
                    else
                    {

                        MessageBox.Show("La 'Cantidad' debe contener únicamente caracteres numéricos enteros", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {

                    MessageBox.Show("El 'Precio' debe contener únicamente caracteres numéricos ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("El 'idProducto' debe contener únicamente caracteres numéricos enteros", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void pictureLimpiarProducto_Click(object sender, EventArgs e)
        {
            txtIdProducto.Clear();
            txtNombreProducto.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
        }

        private void pictureReporteProducto_Click(object sender, EventArgs e)
        {

            try
            {
                //Crear conexion ala base de datos
                UsuarioDao usuarioDao = new UsuarioDao();
                MySqlConnection conexion = usuarioDao.Conectar();

                if (conexion == null)
                {
                    MessageBox.Show("No se pudo conectar ala base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Consulta SQL para obtener los productos
                string consulta = "select id,nombre_producto,precio,proveedores,cantidad from macdonals.producto p ;";
                MySqlCommand comando = new MySqlCommand(consulta, conexion);
                MySqlDataReader leer = comando.ExecuteReader();

                //Aplicacion excel
                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = false;

                //crear libro  y una hoja de excel
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];
                worksheet.Name = "Reporte Producto";

                // Agregar encabezados
                string[] encabezados = { "id", "nombre_producto", "precio", "proveedores", "cantidad" };
                for (int i = 0; i < encabezados.Length; i++)
                {
                    worksheet.Cells[1, i + 1] = encabezados[i];

                }

                //Agregar datos desde la base de datos
                int fila = 2;
                while (leer.Read())
                {
                    worksheet.Cells[fila, 1] = leer["id"].ToString();
                    worksheet.Cells[fila, 2] = leer["nombre_producto"].ToString();
                    worksheet.Cells[fila, 3] = leer["precio"].ToString();
                    worksheet.Cells[fila, 4] = leer["proveedores"].ToString();
                    worksheet.Cells[fila, 5] = leer["cantidad"].ToString();
                    fila++;
                }

                //cerrar la conexion ala base de datos
                leer.Close();
                conexion.Close();

                //Formatear la tabla
                Excel.Range rangoDatos = worksheet.Range["A1", $"E{fila - 1}"];
                rangoDatos.Columns.AutoFit();//Ajustar ancho de columnas
                Excel.ListObject tabla = worksheet.ListObjects.Add
                    (
                      Excel.XlListObjectSourceType.xlSrcRange,
                      rangoDatos,
                      Type.Missing,
                      Excel.XlYesNoGuess.xlYes,
                      Type.Missing
                    );
                tabla.TableStyle = "TableStyleMedium1"; //Aplicar estilo 

                //Guardar el archivo en la carpeta ""  C:\Reportes

                string rutaDirectorio = @"C:\Reportes";
                string rutaArchivo = rutaDirectorio + @"Reporte Producto.xlsx";

                if (!System.IO.Directory.Exists(rutaDirectorio))
                {
                    System.IO.Directory.CreateDirectory(rutaDirectorio);
                }
                //Cerrar Excel y liberar recursos
                workbook.Close();
                excelApp.Quit();
                MessageBox.Show($"Reporte generado con éxito.\nGuardado en: {rutaArchivo}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void groupBoxTransferencias_Click(object sender, EventArgs e)  //_Enter
        {
            MessageBox.Show("Este módulo estará disponible muy pronto.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            Inventario inventario = new Inventario();
            inventario.Show();
            this.Hide();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            SistemaDeSeguridad sistemaDeSeguridad = new SistemaDeSeguridad();
            sistemaDeSeguridad.Show();
            this.Hide();
        }

        private void pictureSumarproducto_Click(object sender, EventArgs e)
        {
            //validar si los campos estan vacios avisar al usuario
            if (string.IsNullOrWhiteSpace(txtIdProductoASumar.Text)) { errorProvider1.SetError(txtIdProductoASumar, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtCantidadASumar.Text)) { errorProvider1.SetError(txtCantidadASumar, "El campo no puede estar vacio."); }


            UsuarioDao usuarioDao = new UsuarioDao();

            if (int.TryParse(txtIdProductoASumar.Text, out int productoASumar))
            {
                if (int.TryParse(txtCantidadASumar.Text, out int cantidadASumar))
                {
                   bool sumarStock = usuarioDao.SumarStockProducto(productoASumar, cantidadASumar);

                    if (sumarStock)
                    {
                        pictureLimpiarProducto1_Click(sender, new EventArgs());
                    }
                    
                }
            }
            else
            {
                MessageBox.Show("Los campos solo deben contener únicamente caracteres numéricos enteros", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureLimpiarProducto1_Click(object sender, EventArgs e)
        {
            txtCantidadASumar.Clear();
            txtIdProductoASumar.Clear();
        }
        private void Stock_Load(object sender, EventArgs e)
        {
            UsuarioDao usuarioDao = new UsuarioDao();
            usuarioDao.CargarProveedores(cboProveedor);

            Designer designer = new Designer();

            //pictureReporteProveedor
            pictureReporteProveedor.MouseEnter += pictureReporteProveedor_MouseEnter;
            pictureReporteProveedor.MouseLeave += pictureReporteProveedor_MouseLeave;
            //pictureLimpiarProveedor
            pictureLimpiarProveedor.MouseEnter += pictureLimpiarProveedor_MouseEnter;
            pictureLimpiarProveedor.MouseLeave += pictureLimpiarProveedor_MouseLeave;

            //pictureAgregarProveedor
            pictureAgregarProveedor.MouseEnter += pictureAgregarProveedor_MouseEnter;
            pictureAgregarProveedor.MouseLeave += pictureAgregarProveedor_MouseLeave;

            //pictureReporteProducto
            pictureReporteProducto.MouseEnter += pictureReporteProducto_MouseEnter;
            pictureReporteProducto.MouseLeave += pictureReporteProducto_MouseLeave;

            //pictureLimpiarProducto
            pictureLimpiarProducto.MouseEnter += pictureLimpiarProducto_MouseEnter;
            pictureLimpiarProducto.MouseLeave += pictureLimpiarProducto_MouseLeave;

            //pictureAgregarproducto
            pictureAgregarproducto.MouseEnter += pictureAgregarproducto_MouseEnter;
            pictureAgregarproducto.MouseLeave += pictureAgregarproducto_MouseLeave;

            //pictureSumarproducto
            pictureSumarproducto.MouseEnter += pictureSumarproducto_MouseEnter;
            pictureSumarproducto.MouseLeave += pictureSumarproducto_MouseLeave;

            //pictureLimpiarProducto1
            pictureLimpiarProducto1.MouseEnter += pictureLimpiarProducto1_MouseEnter;
            pictureLimpiarProducto1.MouseLeave += pictureLimpiarProducto1_MouseLeave;


            groupBoxStock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxStock.BackColor = Color.White;  // Fondo interior claro

            designer.RedondearGroupBox(groupBoxStock);
            // Cambiar apariencia de botones
            System.Windows.Forms.Button[] botones = { btnAdministrador, btnAtras, btnSalir };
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


        // Evento cuando el mouse entra al PictureBox
        private void pictureReporteProveedor_MouseEnter(object sender, EventArgs e)
        {
            pictureReporteProveedor.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureReporteProveedor.Size = new Size(
                pictureReporteProveedor.Width + 10,
                pictureReporteProveedor.Height + 10
            );
            pictureReporteProveedor.Location = new System.Drawing.Point(
                pictureReporteProveedor.Location.X - 5,
                pictureReporteProveedor.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureReporteProveedor_MouseLeave(object sender, EventArgs e)
        {
            pictureReporteProveedor.BackColor = Color.Transparent; // Restaurar fondo
            pictureReporteProveedor.Size = new Size(
                pictureReporteProveedor.Width - 10,
                pictureReporteProveedor.Height - 10
            );
            pictureReporteProveedor.Location = new System.Drawing.Point(
                pictureReporteProveedor.Location.X + 5,
                pictureReporteProveedor.Location.Y + 5
            );
        }


        // Evento cuando el mouse entra al PictureBox
        private void pictureLimpiarProveedor_MouseEnter(object sender, EventArgs e)
        {
            pictureLimpiarProveedor.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureLimpiarProveedor.Size = new Size(
                pictureLimpiarProveedor.Width + 10,
                pictureLimpiarProveedor.Height + 10
            );
            pictureLimpiarProveedor.Location = new System.Drawing.Point(
                pictureLimpiarProveedor.Location.X - 5,
                pictureLimpiarProveedor.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureLimpiarProveedor_MouseLeave(object sender, EventArgs e)
        {
            pictureLimpiarProveedor.BackColor = Color.Transparent; // Restaurar fondo
            pictureLimpiarProveedor.Size = new Size(
                pictureLimpiarProveedor.Width - 10,
                pictureLimpiarProveedor.Height - 10
            );
            pictureLimpiarProveedor.Location = new System.Drawing.Point(
                pictureLimpiarProveedor.Location.X + 5,
                pictureLimpiarProveedor.Location.Y + 5
            );
        }



        // Evento cuando el mouse entra al PictureBox
        private void pictureAgregarProveedor_MouseEnter(object sender, EventArgs e)
        {
            pictureAgregarProveedor.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureAgregarProveedor.Size = new Size(
                pictureAgregarProveedor.Width + 10,
                pictureAgregarProveedor.Height + 10
            );
            pictureAgregarProveedor.Location = new System.Drawing.Point(
                pictureAgregarProveedor.Location.X - 5,
                pictureAgregarProveedor.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureAgregarProveedor_MouseLeave(object sender, EventArgs e)
        {
            pictureAgregarProveedor.BackColor = Color.Transparent; // Restaurar fondo
            pictureAgregarProveedor.Size = new Size(
                pictureAgregarProveedor.Width - 10,
                pictureAgregarProveedor.Height - 10
            );
            pictureAgregarProveedor.Location = new System.Drawing.Point(
                pictureAgregarProveedor.Location.X + 5,
                pictureAgregarProveedor.Location.Y + 5
            );
        }

        // Evento cuando el mouse entra al PictureBox
        private void pictureReporteProducto_MouseEnter(object sender, EventArgs e)
        {
            pictureReporteProducto.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureReporteProducto.Size = new Size(
                pictureReporteProducto.Width + 10,
                pictureReporteProducto.Height + 10
            );
            pictureReporteProducto.Location = new System.Drawing.Point(
                pictureReporteProducto.Location.X - 5,
                pictureReporteProducto.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureReporteProducto_MouseLeave(object sender, EventArgs e)
        {
            pictureReporteProducto.BackColor = Color.Transparent; // Restaurar fondo
            pictureReporteProducto.Size = new Size(
                pictureReporteProducto.Width - 10,
                pictureReporteProducto.Height - 10
            );
            pictureReporteProducto.Location = new System.Drawing.Point(
                pictureReporteProducto.Location.X + 5,
                pictureReporteProducto.Location.Y + 5
            );
        }

        // Evento cuando el mouse entra al PictureBox
        private void pictureLimpiarProducto_MouseEnter(object sender, EventArgs e)
        {
            pictureLimpiarProducto.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureLimpiarProducto.Size = new Size(
                pictureLimpiarProducto.Width + 10,
                pictureLimpiarProducto.Height + 10
            );
            pictureLimpiarProducto.Location = new System.Drawing.Point(
                pictureLimpiarProducto.Location.X - 5,
                pictureLimpiarProducto.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureLimpiarProducto_MouseLeave(object sender, EventArgs e)
        {
            pictureLimpiarProducto.BackColor = Color.Transparent; // Restaurar fondo
            pictureLimpiarProducto.Size = new Size(
                pictureLimpiarProducto.Width - 10,
                pictureLimpiarProducto.Height - 10
            );
            pictureLimpiarProducto.Location = new System.Drawing.Point(
                pictureLimpiarProducto.Location.X + 5,
                pictureLimpiarProducto.Location.Y + 5
            );
        }


        // Evento cuando el mouse entra al PictureBox
        private void pictureAgregarproducto_MouseEnter(object sender, EventArgs e)
        {
            pictureAgregarproducto.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureAgregarproducto.Size = new Size(
                pictureAgregarproducto.Width + 10,
                pictureAgregarproducto.Height + 10
            );
            pictureAgregarproducto.Location = new System.Drawing.Point(
                pictureAgregarproducto.Location.X - 5,
                pictureAgregarproducto.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureAgregarproducto_MouseLeave(object sender, EventArgs e)
        {
            pictureAgregarproducto.BackColor = Color.Transparent; // Restaurar fondo
            pictureAgregarproducto.Size = new Size(
                pictureAgregarproducto.Width - 10,
                pictureAgregarproducto.Height - 10
            );
            pictureAgregarproducto.Location = new System.Drawing.Point(
                pictureAgregarproducto.Location.X + 5,
                pictureAgregarproducto.Location.Y + 5
            );
        }



        // Evento cuando el mouse entra al PictureBox
        private void pictureSumarproducto_MouseEnter(object sender, EventArgs e)
        {
            pictureSumarproducto.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureSumarproducto.Size = new Size(
                pictureSumarproducto.Width + 10,
                pictureSumarproducto.Height + 10
            );
            pictureSumarproducto.Location = new System.Drawing.Point(
                pictureSumarproducto.Location.X - 5,
                pictureSumarproducto.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureSumarproducto_MouseLeave(object sender, EventArgs e)
        {
            pictureSumarproducto.BackColor = Color.Transparent; // Restaurar fondo
            pictureSumarproducto.Size = new Size(
                pictureSumarproducto.Width - 10,
                pictureSumarproducto.Height - 10
            );
            pictureSumarproducto.Location = new System.Drawing.Point(
                pictureSumarproducto.Location.X + 5,
                pictureSumarproducto.Location.Y + 5
            );
        }

        // Evento cuando el mouse entra al PictureBox
        private void pictureLimpiarProducto1_MouseEnter(object sender, EventArgs e)
        {
            pictureLimpiarProducto1.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureLimpiarProducto1.Size = new Size(
                pictureLimpiarProducto1.Width + 10,
                pictureLimpiarProducto1.Height + 10
            );
            pictureLimpiarProducto1.Location = new System.Drawing.Point(
                pictureLimpiarProducto1.Location.X - 5,
                pictureLimpiarProducto1.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureLimpiarProducto1_MouseLeave(object sender, EventArgs e)
        {
            pictureLimpiarProducto1.BackColor = Color.Transparent; // Restaurar fondo
            pictureLimpiarProducto1.Size = new Size(
                pictureLimpiarProducto1.Width - 10,
                pictureLimpiarProducto1.Height - 10
            );
            pictureLimpiarProducto1.Location = new System.Drawing.Point(
                pictureLimpiarProducto1.Location.X + 5,
                pictureLimpiarProducto1.Location.Y + 5
            );
        }

    }
}
