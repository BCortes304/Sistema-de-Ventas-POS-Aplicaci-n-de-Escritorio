using iTextSharp.text.pdf;
using iTextSharp.text;
using Macdonals.dao;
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
using System.Globalization;

using System.Drawing;
using System.Drawing.Drawing2D;
using FontPDF = iTextSharp.text.Font;
using FontWinForms = System.Drawing.Font;

using Macdonals.diseño; 



namespace Macdonals.vistas
{
    public partial class Ventas : Form
    {
        //propiedad tipo boolenas
        public double ClienteNoDeseaRegistrarse { get; set; }
        public bool pictureBoxAgregarSeleccionado { get; private set; }
        public bool seleccionoMedioPagoSinAgregarProducto { get; private set; }
        //public bool clienteDeseaComprar { get; private set; }
        public bool pictureBoxTarjetaSeleccionada { get; private set; }
        public bool usuarioNoEstaRegistrado { get; private set; }
        public bool usuarioEstaRegistrado { get; private set; }
        public bool usuarioNoDeseaRegistrarse { get; private set; }
        public bool ventaRealizadaConExito { get; private set; }
        //variables generales de acceso publico
        string metodoDePagoSeleccionado;
        double total;
        double precioFinal;
        decimal precioProducto;
        decimal precioFinalitems;
        double recargo;
        public Ventas()
        {
            InitializeComponent();
            ReiniciarEstadoDeVentaCompleto();
            /*
            pictureBoxAgregarSeleccionado = false;
            pictureBoxTarjetaSeleccionada = false;
            usuarioNoEstaRegistrado = false;
            usuarioEstaRegistrado = false;
            ventaRealizadaConExito = false;
            usuarioNoDeseaRegistrarse = false;
            seleccionoMedioPagoSinAgregarProducto = false;
            //clienteDeseaComprar = false;
            */
        }





     
        private async void pictureBoxAgregar_Click(object sender, EventArgs e)
        {
            pictureBoxAgregarSeleccionado = true;
            
            if (string.IsNullOrWhiteSpace(txtIdProducto.Text)) { errorProvider1.SetError(txtIdProducto, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtCantidad.Text)) { errorProvider1.SetError(txtCantidad, "El campo no puede estar vacio."); }
            // Crear una lista de los TextBox a validar
            var campos = new List<TextBox> { txtIdProducto, txtCantidad };
            if (campos.Any(campo => string.IsNullOrEmpty(campo.Text)))
            {
                await Task.Delay(2000); // Retrasar 3 segundos (3000 milisegundos)
                MessageBox.Show("Los campos están incompletos. Por favor, diligéncielos completamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            if (int.TryParse(txtIdProducto.Text, out int idProducto))
            {
                UsuarioDao usuarioDao = new UsuarioDao();
                //decimal precioProducto = usuarioDao.traerPrecio(idProducto);
                precioProducto = usuarioDao.traerPrecio(idProducto);
                if (precioProducto != -1)
                {
                    lblPrecio.Text = $"${precioProducto:F2}"; // Mostrar el precio con dos decimales

                    if (int.TryParse(txtCantidad.Text, out int cantidad))
                    {
                        Usuario usuario = new Usuario();
                        usuario.IdProducto = idProducto;
                        usuario.CantidadProducto = cantidad;
                        //usuarioDao.comprobarCantidad(usuario);
                        bool stockDisponible = usuarioDao.comprobarCantidad(usuario);
                        
                        
                        if (stockDisponible == false)
                        {
                            
                            MessageBox.Show("Stock insuficiente, por favor recargar el stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            string Producto = usuarioDao.traerProducto(idProducto);
                            //decimal precioFinal = precioProducto * cantidad;//Procesar Calculos
                            precioFinalitems = precioProducto * cantidad;//Procesar Calculos

                            if (Producto != "") //Agregar Columnas a listCargarProducto
                            {
                                ListViewItem fila = new ListViewItem(Producto);
                                fila.SubItems.Add(cantidad.ToString());
                                fila.SubItems.Add(precioProducto.ToString());
                                fila.SubItems.Add(precioFinalitems.ToString());
                                listCargarProducto.Items.Add(fila);
                                seleccionoMedioPagoSinAgregarProducto = true;
                            }
                            else { MessageBox.Show($"Error inesperado comuniquese con soporte ti", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }

                        }
                        
                    }
                    else
                    {
                        MessageBox.Show($"Valor incorrecto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else { MessageBox.Show($"Producto no existe, verifique el ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else { MessageBox.Show($"El ID producto debe contener únicamente caracteres numéricos enteros", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }

            pictureLimpiar_Click_2(sender, e);
        }
        private void AjustarColumnas() //Ajustar columnas a listCargarProducto
        {
            int anchoTotal = listCargarProducto.ClientSize.Width;
            int anchoColumna = anchoTotal / listCargarProducto.Columns.Count;

            foreach (ColumnHeader columna in listCargarProducto.Columns)
            {
                columna.Width = anchoColumna;
            }
        }

        private void ActualizarListView()
        {
            listCargarProducto.View = View.Details; // Asegurar que esté en vista de detalles
            listCargarProducto.FullRowSelect = true; // Resaltar toda la fila
            listCargarProducto.GridLines = true; // Líneas de cuadrícula
            listCargarProducto.BackColor = Color.White; // Fondo blanco

            // Cambiar el estilo de los encabezados
            listCargarProducto.OwnerDraw = true;
            listCargarProducto.DrawColumnHeader += (sender, e) =>
            {
                using (Brush brush = new SolidBrush(Color.FromArgb(204, 255, 204))) // Verde claro (estilo Excel)
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                }
                e.Graphics.DrawRectangle(Pens.Gray, e.Bounds); // Borde gris
                e.Graphics.DrawString(e.Header.Text, listCargarProducto.Font, Brushes.Black, e.Bounds);
            };

            // Cambiar el estilo de las celdas
            listCargarProducto.DrawSubItem += (sender, e) =>
            {
                e.DrawBackground();
                e.Graphics.DrawString(e.SubItem.Text, listCargarProducto.Font, Brushes.Black, e.Bounds);
            };
        }
        private void LimpiarListaProductos()
        { 
            listCargarProducto.Items.Clear();
            lblPrecio.Text = "";
        }
        public void btnTotal_Click(object sender, EventArgs e)
        {
            if (listCargarProducto.Items.Count == 0)
            {
                MessageBox.Show("No hay productos agregados a la lista.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Salir del método para evitar continuar el proceso
            }
            if (pictureBoxAgregarSeleccionado == false)
            {
                MessageBox.Show("Debe agregar un producto antes de continuar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Salir del método para que no continúe
            }
            // Verificar qué PictureBox está seleccionado
            bool efectivoSeleccionado = pictureBoxEfectivo.BorderStyle == BorderStyle.Fixed3D;
            bool tarjetaSeleccionada = pictureBoxTarjeta.BorderStyle == BorderStyle.Fixed3D;
            bool depositoSeleccionado = pictureBoxDepositoElectronico.BorderStyle == BorderStyle.Fixed3D;

            metodoDePagoSeleccionado = ""; // Variable para almacenar el método de pago seleccionado

            // Asignar el método de pago según la selección
            if (efectivoSeleccionado)
                metodoDePagoSeleccionado = "Efectivo";
            else if (tarjetaSeleccionada)
                metodoDePagoSeleccionado = "Tarjeta";
            else if (depositoSeleccionado)
                metodoDePagoSeleccionado = "Depósito Electrónico";
            total = 0;
            // Contar cuántos están seleccionados
            int seleccionados = (efectivoSeleccionado ? 1 : 0) +
                                (tarjetaSeleccionada ? 1 : 0) +
                                (depositoSeleccionado ? 1 : 0);
            // Validar si ninguno está seleccionado
            if (seleccionados == 0)
            {
                MessageBox.Show("Debe seleccionar un método de pago antes de continuar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Salir del método para que no continúe
            }
            // Si el usuario intenta seleccionar más de uno, también mostramos un error
            if (seleccionados > 1)
            {
                MessageBox.Show("Solo puede seleccionar un método de pago.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                // Iterar a través de cada elemento en el ListView para obtener los precios
                foreach (ListViewItem item in listCargarProducto.Items)
                {
                    double precioFinal;
                    if (double.TryParse(item.SubItems[3].Text, out precioFinal))
                    // Suponiendo que el precio final está en la 4 columna columna
                    {
                        total += precioFinal;
                        ClienteNoDeseaRegistrarse += precioFinal;
                    }
                }

                // Reiniciar banderas antes de la decisión
                usuarioEstaRegistrado = false;
                usuarioNoEstaRegistrado = false;
                usuarioNoDeseaRegistrarse = false;

                

                // Mensaje para preguntarle al usuario
                DialogResult resultado1 = MessageBox.Show(
                    "¿El cliente está registrado?",
                    "Confirmar registro de cliente",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );
                if (resultado1 == DialogResult.Yes)
                {

                    usuarioEstaRegistrado = true;
                    //clienteDeseaComprar = true;
                    insertarVenta();
                    //LimpiarListaProductos();
                    ventaRealizadaConExito = true;

                    if (ventaRealizadaConExito == true)
                    {
                        UsuarioDao usuarioDao = new UsuarioDao();
                        int idVenta = usuarioDao.TraerIdDeUltimaVenta();

                        foreach (ListViewItem item in listCargarProducto.Items)
                        {
                            string producto = item.SubItems[0].Text;
                            int cantidad = int.Parse(item.SubItems[1].Text);
                            decimal precioUnitario = decimal.Parse(item.SubItems[2].Text);
                            decimal total = decimal.Parse(item.SubItems[3].Text);

                            usuarioDao.InsertarDetallesVenta(idVenta, producto, cantidad, precioUnitario, total);
                            ReiniciarEstadoDeVentaCompleto();
                        }
                        LimpiarListaProductos();
                        pictureLimpiar_Click_1(this, EventArgs.Empty);  //------------------------------------------------------
                    }
                    else
                    {
                        MessageBox.Show("Error al obtener el ID de la última venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    ClienteNoDeseaRegistrarse = 0;
                    // Llamar al método para reiniciar la selección o volver al estado inicial
                    ReiniciarSeleccion();
                    ReiniciarTodo();

                }
               
                else if (resultado1 == DialogResult.No)
                {

                  

                    // Mensaje para preguntarle al usuario
                    DialogResult resultado = MessageBox.Show(
                        "¿El cliente desea registrarse?",
                        "Confirmar registro de cliente",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question
                    );                   

                    if (resultado == DialogResult.Yes)
                    {
                        
                        usuarioNoEstaRegistrado = true;
                        insertarVenta();

                        //LimpiarListaProductos();
                        ventaRealizadaConExito = true;



                        //-----------
                        if (ventaRealizadaConExito == true)
                        {
                            UsuarioDao usuarioDao = new UsuarioDao();
                            int idVenta = usuarioDao.TraerIdDeUltimaVenta();

                            foreach (ListViewItem item in listCargarProducto.Items)
                            {
                                string producto = item.SubItems[0].Text;
                                int cantidad = int.Parse(item.SubItems[1].Text);
                                decimal precioUnitario = decimal.Parse(item.SubItems[2].Text);
                                decimal total = decimal.Parse(item.SubItems[3].Text);

                                usuarioDao.InsertarDetallesVenta(idVenta, producto, cantidad, precioUnitario, total);
                                ReiniciarEstadoDeVentaCompleto();
                            }
                            LimpiarListaProductos();
                            pictureLimpiar_Click_1(this, EventArgs.Empty);
                        }
                        else
                        {
                            MessageBox.Show("Error al obtener el ID de la última venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        ClienteNoDeseaRegistrarse = 0;
                        // Llamar al método para reiniciar la selección o volver al estado inicial
                        ReiniciarSeleccion();
                        ReiniciarTodo();


                    }
                    else if (resultado == DialogResult.No)
                    {



                        if (pictureBoxTarjetaSeleccionada == true)
                        {
                            recargo = total * 0.1;
                            precioFinal = total + recargo;


                            MessageBox.Show($"Total antes del recargo: {total:C}\nRecargo aplicado: {recargo:C}\nTotal a pagar: {precioFinal:C}",
                                        "Descuento aplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            pictureLimpiar_Click_1(this, EventArgs.Empty);
                            //LimpiarListaProductos();
                            usuarioNoDeseaRegistrarse = true;
                            insertarVenta();
                            ventaRealizadaConExito = true;

                            if (ventaRealizadaConExito == true)
                            {
                                UsuarioDao usuarioDao = new UsuarioDao();
                                int idVenta = usuarioDao.TraerIdDeUltimaVenta();

                                foreach (ListViewItem item in listCargarProducto.Items)
                                {
                                    string producto = item.SubItems[0].Text;
                                    int cantidad = int.Parse(item.SubItems[1].Text);
                                    decimal precioUnitario = decimal.Parse(item.SubItems[2].Text);
                                    decimal total = decimal.Parse(item.SubItems[3].Text);

                                    usuarioDao.InsertarDetallesVenta(idVenta, producto, cantidad, precioUnitario, total);
                                    ReiniciarEstadoDeVentaCompleto();
                                }
                                LimpiarListaProductos();
                                pictureLimpiar_Click_1(this, EventArgs.Empty);
                            }
                            else
                            {
                                MessageBox.Show("Error al obtener el ID de la última venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            ClienteNoDeseaRegistrarse = 0;
                            // Llamar al método para reiniciar la selección o volver al estado inicial
                            ReiniciarSeleccion();
                            ReiniciarTodo();
                        }
                        else
                        {

                            MessageBox.Show($"Total A Pagar: {total:C}", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            pictureLimpiar_Click_1(this, EventArgs.Empty);
                            //LimpiarListaProductos();
                            usuarioNoDeseaRegistrarse = true;
                            //clienteDeseaComprar = true;
                            insertarVenta();
                            ventaRealizadaConExito = true;

                            if (ventaRealizadaConExito == true)
                            {
                                UsuarioDao usuarioDao = new UsuarioDao();
                                int idVenta = usuarioDao.TraerIdDeUltimaVenta();

                                foreach (ListViewItem item in listCargarProducto.Items)
                                {
                                    string producto = item.SubItems[0].Text;
                                    int cantidad = int.Parse(item.SubItems[1].Text);
                                    decimal precioUnitario = decimal.Parse(item.SubItems[2].Text);
                                    decimal total = decimal.Parse(item.SubItems[3].Text);

                                    usuarioDao.InsertarDetallesVenta(idVenta, producto, cantidad, precioUnitario, total);
                                    ReiniciarEstadoDeVentaCompleto();
                                }
                                LimpiarListaProductos();
                                pictureLimpiar_Click_1(this, EventArgs.Empty);
                            }
                            else
                            {
                                MessageBox.Show("Error al obtener el ID de la última venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            ClienteNoDeseaRegistrarse = 0;
                            // Llamar al método para reiniciar la selección o volver al estado inicial
                            ReiniciarSeleccion();
                            ReiniciarTodo();

                        }
                    }

                    else if (resultado == DialogResult.Cancel)
                    {

                        ventaRealizadaConExito = false;
                        ReiniciarEstadoDeVentaCompleto();
                        /*
                        LimpiarListaProductos();
                        pictureLimpiar_Click_1(this, EventArgs.Empty);
                        ReiniciarSeleccion();
                        ReiniciarTodo();*/
                        MessageBox.Show("No se puede continuar con la venta si el cliente se retira.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // Detener todo
                    }
                

                }

                else if (resultado1 == DialogResult.Cancel)
                {
                    ventaRealizadaConExito = false;
                    ReiniciarEstadoDeVentaCompleto();
                    /*
                    LimpiarListaProductos();
                    pictureLimpiar_Click_1(this, EventArgs.Empty);
                    ReiniciarSeleccion();
                    ReiniciarTodo();*/
                   
                    MessageBox.Show("No se puede continuar con la venta si el cliente se retira.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Detener todo


                }








            }
        }

        private void insertarVenta()
        {
            Usuario usuario = new Usuario();
            usuario.MediodePagoTicket = metodoDePagoSeleccionado;
           
            if (pictureBoxTarjetaSeleccionada == true)
            {
                if (usuarioNoEstaRegistrado == true)
                {

                    //RegistroCliente registro = new RegistroCliente();

                    RegistroCliente registro = new RegistroCliente();
                    var result = registro.ShowDialog();
                    //UsuarioDao usuarioDao = new UsuarioDao();

                    if (result != DialogResult.OK)
                    {
                        ventaRealizadaConExito = false;
                        ReiniciarEstadoDeVentaCompleto();
                        /*
                        LimpiarListaProductos();
                        pictureLimpiar_Click_1(this, EventArgs.Empty);
                        ReiniciarSeleccion();
                        ReiniciarTodo();
                        */
                        // El usuario cerró el formulario o no aceptó
                        return; // Detener la ejecución del método actual
                    }

                    // Aquí llamas al método booleano



                    UsuarioDao usuarioDao1 = new UsuarioDao();
                    usuarioDao1.ventaFormularioRegistro();

                    usuario.descuentoTicket = usuarioDao1.descuento;
                    usuario.recargoTicket = usuarioDao1.recargo;
                    usuario.TotalTicket = usuarioDao1.precioFinal;
                    usuario.cliente_id = usuarioDao1.TraerIdDeUltimoCliente();
                    pictureLimpiar_Click_1(this, EventArgs.Empty);
                }
                else if (usuarioEstaRegistrado == true)

                {
                    // Si el usuario está registrado, abre el formulario de login
                    IdCliente login = new IdCliente();
                    var result = login.ShowDialog();  // Aquí se detiene el flujo hasta que el formulario se cierre

                    if (result != DialogResult.OK)
                    {
                        /*
                        LimpiarListaProductos();
                        pictureLimpiar_Click_1(this, EventArgs.Empty);
                        ReiniciarSeleccion();
                        ReiniciarTodo(); */
                        ReiniciarEstadoDeVentaCompleto();
                        // El usuario cerró el formulario o no aceptó
                        return; // Detener la ejecución del método actual
                    }
                    //login.ShowDialog();
                    //IdCliente idCliente = new IdCliente();
                    usuario.descuentoTicket = login.descuento;
                    usuario.recargoTicket = login.recargo;
                    usuario.TotalTicket = login.precioFinal;
                    usuario.cliente_id = login.clienteid;
                    //MessageBox.Show($"{login.clienteid}");
                    pictureLimpiar_Click_1(this, EventArgs.Empty);
                    
                    
                }
                else if (usuarioNoDeseaRegistrarse == true)
                {
                    int idCliente = 0;
                    double descuento = 0;
                    usuario.descuentoTicket = descuento;
                    usuario.recargoTicket = recargo;
                    usuario.TotalTicket = precioFinal;
                    usuario.cliente_id = idCliente;
                  
                }
            }
            else
            {
                if (usuarioNoEstaRegistrado == true)
                {
                   // RegistroCliente registroCliente = new RegistroCliente();

                    RegistroCliente registro = new RegistroCliente();
                    var result = registro.ShowDialog();
                    //UsuarioDao usuarioDao = new UsuarioDao();

                    if (result != DialogResult.OK)
                    {
                        ventaRealizadaConExito = false;
                        LimpiarListaProductos();
                        pictureLimpiar_Click_1(this, EventArgs.Empty);
                        ReiniciarSeleccion();
                        ReiniciarTodo();

                        // El usuario cerró el formulario o no aceptó
                        return; // Detener la ejecución del método actual
                    }

                    // Aquí llamas al método booleano




                    
                    


                    UsuarioDao usuarioDao1 = new UsuarioDao();
                    usuarioDao1.ventaFormularioRegistro();
                    double recargo = 0;
                    usuario.descuentoTicket = usuarioDao1.descuento;
                    usuario.recargoTicket = recargo;
                    usuario.TotalTicket = usuarioDao1.totalConDescuento;
                    usuario.cliente_id = usuarioDao1.TraerIdDeUltimoCliente();
                    //usuario.cliente_id = registroCliente.identificacionCliente();
                    pictureLimpiar_Click_1(this, EventArgs.Empty);

                }
                else if (usuarioEstaRegistrado == true)
                {
                    // Si el usuario está registrado, abre el formulario de login
                    IdCliente login = new IdCliente();
                    var result = login.ShowDialog();
                    //MessageBox.Show($"Resultado del login: {result}");
                    if (result != DialogResult.OK)
                    {
                        LimpiarListaProductos();
                        pictureLimpiar_Click_1(this, EventArgs.Empty);
                        ReiniciarSeleccion();
                        ReiniciarTodo();
                        // El usuario cerró el formulario o no aceptó
                        return; // Detener la ejecución del método actual
                    }
                    double recargo = 0;
                    //IdCliente idCliente = new IdCliente();
                    usuario.descuentoTicket = login.descuento;
                    usuario.recargoTicket = recargo;
                    usuario.TotalTicket = login.totalConDescuento;
                    usuario.cliente_id = login.clienteid;
                    pictureLimpiar_Click_1(this, EventArgs.Empty);
                   
                    
                }

                else if (usuarioNoDeseaRegistrarse == true)
                {
                    int idCliente = 0;
                    double descuento = 0;
                    double recargo = 0;
                    usuario.descuentoTicket = descuento;
                    usuario.recargoTicket = recargo;
                    usuario.TotalTicket = total;
                    usuario.cliente_id = idCliente;
                   
                    
                }

            }

             
            UsuarioDao usuarioDao = new UsuarioDao();
            usuarioDao.insertarTicket(usuario);
        }
        // Método para quitar la selección de los demás

        private void ReiniciarTodo()
        {
            pictureBoxTarjetaSeleccionada = false;
            pictureBoxAgregarSeleccionado = false;
            usuarioEstaRegistrado = false;
            usuarioNoEstaRegistrado = false;
            usuarioNoDeseaRegistrarse = false;
            ventaRealizadaConExito = false;
            metodoDePagoSeleccionado = string.Empty;
            seleccionoMedioPagoSinAgregarProducto = false;
            //clienteDeseaComprar = false;
        }
        private void ReiniciarSeleccion()
        {
       

            //diseño
            pictureBoxEfectivo.BorderStyle = BorderStyle.None;
            pictureBoxEfectivo.BackColor = Color.Transparent;

            pictureBoxTarjeta.BorderStyle = BorderStyle.None;
            pictureBoxTarjeta.BackColor = Color.Transparent;

            pictureBoxDepositoElectronico.BorderStyle = BorderStyle.None;
            pictureBoxDepositoElectronico.BackColor = Color.Transparent;
        }
        private void pictureBoxEfectivo_Click(object sender, EventArgs e)
        {
            if (seleccionoMedioPagoSinAgregarProducto == true)
            {
                ReiniciarSeleccion();
                pictureBoxEfectivo.BorderStyle = BorderStyle.Fixed3D; // Seleccionar este
                pictureBoxEfectivo.BackColor = Color.LightBlue; // Fondo azul claro
            }
            else
            {
                MessageBox.Show("Por favor, agregue al menos un producto antes de seleccionar el método de pago.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void pictureBoxTarjeta_Click(object sender, EventArgs e)
        {
            if (seleccionoMedioPagoSinAgregarProducto == true)
            {
                ReiniciarSeleccion();
                pictureBoxTarjeta.BorderStyle = BorderStyle.Fixed3D;
                pictureBoxTarjeta.BackColor = Color.LightBlue;
                pictureBoxTarjetaSeleccionada = true;
            }
            else
            {
                MessageBox.Show("Por favor, agregue al menos un producto antes de seleccionar el método de pago.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }
        private void pictureBoxDepositoElectronico_Click(object sender, EventArgs e)
        {
            if(seleccionoMedioPagoSinAgregarProducto == true)
            {
                ReiniciarSeleccion();
                pictureBoxDepositoElectronico.BorderStyle = BorderStyle.Fixed3D;
                pictureBoxDepositoElectronico.BackColor = Color.LightBlue;
            }
            else
            {
               
                MessageBox.Show("Por favor, agregue al menos un producto antes de seleccionar el método de pago.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
           
        }
        private void btnSalir_Click(object sender, EventArgs e)        {   }

        private void pictureBoxBorrar_Click(object sender, EventArgs e) { LimpiarListaProductos(); }



        private void btnSalir1_Click(object sender, EventArgs e)
        {
            SistemaDeSeguridad sistemaDeSeguridad = new SistemaDeSeguridad();
            sistemaDeSeguridad.Show();
            this.Hide();
        }

        private void pictureLimpiar_Click_1(object sender, EventArgs e)
        {
            txtIdProducto.Text = "";
            txtCantidad.Text = "";
            errorProvider1.SetError(txtIdProducto, "");
            errorProvider1.SetError(txtCantidad, "");
            lblPrecio.Text = "";
        }

        private void pictureLimpiar_Click_2(object sender, EventArgs e)
        {
            txtIdProducto.Text = "";
            txtCantidad.Text = "";
            errorProvider1.SetError(txtIdProducto, "");
            errorProvider1.SetError(txtCantidad, "");

        }

        private void label1_Click(object sender, EventArgs e) { }
        private void lblFecha_Click(object sender, EventArgs e) { }


        private void ReiniciarEstadoDeVentaCompleto()
        {
            // Reiniciar propiedades booleanas
            pictureBoxAgregarSeleccionado = false;
            pictureBoxTarjetaSeleccionada = false;
            seleccionoMedioPagoSinAgregarProducto = false;
            usuarioNoEstaRegistrado = false;
            usuarioEstaRegistrado = false;
            usuarioNoDeseaRegistrarse = false;
            ventaRealizadaConExito = false;

            // Reiniciar variables numéricas
            total = 0;
            precioFinal = 0;
            precioProducto = 0; // O el valor inicial adecuado si no es 0
            precioFinalitems = 0; // O el valor inicial adecuado si no es 0
            recargo = 0;
            ClienteNoDeseaRegistrarse = 0; // Renombra esta variable para mayor claridad, ej. totalSinDescuentoNiRecargo

            // Reiniciar variable de string
            metodoDePagoSeleccionado = string.Empty;

            // Limpiar los controles visuales
            LimpiarListaProductos(); // Esto ya limpia listCargarProducto y lblPrecio
            pictureLimpiar_Click_1(this, EventArgs.Empty); // Limpia txtIdProducto, txtCantidad, errorProvider
            ReiniciarSeleccion(); // Limpia el estilo de los PictureBox de pago
        }


        private void btnFactura_Click(object sender, EventArgs e)
        {

            UsuarioDao usuarioDao = new UsuarioDao();
            int idVenta = usuarioDao.TraerIdDeUltimaVentas();
            //MessageBox.Show($"{usuarioDao.TraerIdDeCliente()}");
            if (idVenta == -1)
            {
                MessageBox.Show("No se pudo obtener el ID de la última venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Cliente cliente = null;
            //cliente = usuarioDao.ObtenerDatosCliente(usuarioDao.TraerIdDeCliente());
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
                    p.Add(new iTextSharp.text.Chunk("ZentechSolutions@gmail.com\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("-------------------------\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Factura Electrónica de venta:\n", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk("Código: ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk($"{idVenta}\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("---------------------\n", courierNew10));
                    p.Add(new iTextSharp.text.Chunk("Fecha: ", courierNew10Bold));
                    p.Add(new iTextSharp.text.Chunk($"{lblFecha.Text}\n", courierNew10));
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
                    string formaPago = metodoDePagoSeleccionado == "Depósito Electrónico" ? "Depósito Electrónico " : metodoDePagoSeleccionado;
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
        }



        private void Ventas_Load(object sender, EventArgs e) //Cuando se cargue el formulario se ajustan las columnas de listCargarProducto y el diseño , color
        {


            AjustarColumnas();
            ActualizarListView();
            lblFecha.Text = DateTime.Today.ToString("d");

            Designer designer = new Designer();
            //pictureBoxBorrar
            pictureBoxBorrar.MouseEnter += pictureBoxBorrar_MouseEnter;
            pictureBoxBorrar.MouseLeave += pictureBoxBorrar_MouseLeave;
            //pictureBoxAgregar
            pictureBoxAgregar.MouseEnter += pictureBoxAgregar_MouseEnter;
            pictureBoxAgregar.MouseLeave += pictureBoxAgregar_MouseLeave;

            //pictureLimpiar
            pictureLimpiar.MouseEnter += pictureLimpiar_MouseEnter;
            pictureLimpiar.MouseLeave += pictureLimpiar_MouseLeave;

            //pictureBoxDepositoElectronico
            pictureBoxDepositoElectronico.MouseEnter += pictureBoxDepositoElectronico_MouseEnter;
            pictureBoxDepositoElectronico.MouseLeave += pictureBoxDepositoElectronico_MouseLeave;

            //pictureBoxTarjeta
            pictureBoxTarjeta.MouseEnter += pictureBoxTarjeta_MouseEnter;
            pictureBoxTarjeta.MouseLeave += pictureBoxTarjeta_MouseLeave;

            //pictureBoxEfectivo
            pictureBoxEfectivo.MouseEnter += pictureBoxEfectivo_MouseEnter;
            pictureBoxEfectivo.MouseLeave += pictureBoxEfectivo_MouseLeave;

            groupBoxVentas.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxVentas.BackColor = Color.WhiteSmoke;  // Fondo interior claro
            designer.RedondearGroupBox(groupBoxVentas);

            // Cambiar apariencia de botones
            Button[] botones = { btnFactura, btnTotal, btnSalir1 };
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
        private void pictureBoxBorrar_MouseEnter(object sender, EventArgs e)
        {
            pictureBoxBorrar.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureBoxBorrar.Size = new Size(
                pictureBoxBorrar.Width + 10,
                pictureBoxBorrar.Height + 10
            );
            pictureBoxBorrar.Location = new Point(
                pictureBoxBorrar.Location.X - 5,
                pictureBoxBorrar.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureBoxBorrar_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxBorrar.BackColor = Color.Transparent; // Restaurar fondo
            pictureBoxBorrar.Size = new Size(
                pictureBoxBorrar.Width - 10,
                pictureBoxBorrar.Height - 10
            );
            pictureBoxBorrar.Location = new Point(
                pictureBoxBorrar.Location.X + 5,
                pictureBoxBorrar.Location.Y + 5
            );
        }



        // Evento cuando el mouse entra al PictureBox
        private void pictureBoxAgregar_MouseEnter(object sender, EventArgs e)
        {
            pictureBoxAgregar.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureBoxAgregar.Size = new Size(
                pictureBoxAgregar.Width + 10,
                pictureBoxAgregar.Height + 10
            );
            pictureBoxAgregar.Location = new Point(
                pictureBoxAgregar.Location.X - 5,
                pictureBoxAgregar.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureBoxAgregar_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxAgregar.BackColor = Color.Transparent; // Restaurar fondo
            pictureBoxAgregar.Size = new Size(
                pictureBoxAgregar.Width - 10,
                pictureBoxAgregar.Height - 10
            );
            pictureBoxAgregar.Location = new Point(
                pictureBoxAgregar.Location.X + 5,
                pictureBoxAgregar.Location.Y + 5
            );
        }


        // Evento cuando el mouse entra al PictureBox
        private void pictureLimpiar_MouseEnter(object sender, EventArgs e)
        {
            pictureLimpiar.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureLimpiar.Size = new Size(
                pictureLimpiar.Width + 10,
                pictureLimpiar.Height + 10
            );
            pictureLimpiar.Location = new Point(
                pictureLimpiar.Location.X - 5,
                pictureLimpiar.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureLimpiar_MouseLeave(object sender, EventArgs e)
        {
            pictureLimpiar.BackColor = Color.Transparent; // Restaurar fondo
            pictureLimpiar.Size = new Size(
                pictureLimpiar.Width - 10,
                pictureLimpiar.Height - 10
            );
            pictureLimpiar.Location = new Point(
                pictureLimpiar.Location.X + 5,
                pictureLimpiar.Location.Y + 5
            );
        }



        // Evento cuando el mouse entra al PictureBox
        private void pictureBoxDepositoElectronico_MouseEnter(object sender, EventArgs e)
        {
            pictureBoxDepositoElectronico.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureBoxDepositoElectronico.Size = new Size(
                pictureBoxDepositoElectronico.Width + 10,
                pictureBoxDepositoElectronico.Height + 10
            );
            pictureBoxDepositoElectronico.Location = new Point(
                pictureBoxDepositoElectronico.Location.X - 5,
                pictureBoxDepositoElectronico.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureBoxDepositoElectronico_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxDepositoElectronico.BackColor = Color.Transparent; // Restaurar fondo
            pictureBoxDepositoElectronico.Size = new Size(
                pictureBoxDepositoElectronico.Width - 10,
                pictureBoxDepositoElectronico.Height - 10
            );
            pictureBoxDepositoElectronico.Location = new Point(
                pictureBoxDepositoElectronico.Location.X + 5,
                pictureBoxDepositoElectronico.Location.Y + 5
            );
        }



        // Evento cuando el mouse entra al PictureBox
        private void pictureBoxTarjeta_MouseEnter(object sender, EventArgs e)
        {
            pictureBoxTarjeta.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureBoxTarjeta.Size = new Size(
                pictureBoxTarjeta.Width + 10,
                pictureBoxTarjeta.Height + 10
            );
            pictureBoxTarjeta.Location = new Point(
                pictureBoxTarjeta.Location.X - 5,
                pictureBoxTarjeta.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureBoxTarjeta_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxTarjeta.BackColor = Color.Transparent; // Restaurar fondo
            pictureBoxTarjeta.Size = new Size(
                pictureBoxTarjeta.Width - 10,
                pictureBoxTarjeta.Height - 10
            );
            pictureBoxTarjeta.Location = new Point(
                pictureBoxTarjeta.Location.X + 5,
                pictureBoxTarjeta.Location.Y + 5
            );
        }


        // Evento cuando el mouse entra al PictureBox
        private void pictureBoxEfectivo_MouseEnter(object sender, EventArgs e)
        {
            pictureBoxEfectivo.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureBoxEfectivo.Size = new Size(
                pictureBoxEfectivo.Width + 10,
                pictureBoxEfectivo.Height + 10
            );
            pictureBoxEfectivo.Location = new Point(
                pictureBoxEfectivo.Location.X - 5,
                pictureBoxEfectivo.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureBoxEfectivo_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxEfectivo.BackColor = Color.Transparent; // Restaurar fondo
            pictureBoxEfectivo.Size = new Size(
                pictureBoxEfectivo.Width - 10,
                pictureBoxEfectivo.Height - 10
            );
            pictureBoxEfectivo.Location = new Point(
                pictureBoxEfectivo.Location.X + 5,
                pictureBoxEfectivo.Location.Y + 5
            );
        }
    }
}
