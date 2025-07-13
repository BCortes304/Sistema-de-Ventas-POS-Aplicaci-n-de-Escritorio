using Macdonals.dao;
using Macdonals.entidades;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Macdonals.vistas
{
    public partial class IdCliente : Form
    {
        public IdCliente()
        {
            InitializeComponent();
        }
        public double precioFinal;
        public double descuento;
        public double totalConDescuento;
        public double recargo;
        public int clienteid;
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConsultarCliente.Text))
            {
                errorProvider1.SetError(txtConsultarCliente, "El campo no puede estar vacio.");
                return;
            }
            if (!int.TryParse(txtConsultarCliente.Text, out int cedulaCliente))
            {
                MessageBox.Show("Ingrese un número de cédula válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Usuario usuario = new Usuario();
            UsuarioDao usuarioDao = new UsuarioDao();

            if (usuarioDao.validarCliente(cedulaCliente))
            {
                Ventas ventatarjeta = new Ventas();
                // Obtener el total de la compra desde la clase Ventas
                Ventas ventas = (Ventas)Application.OpenForms["Ventas"];
                if (ventas != null)
                {
                    if (ventas.pictureBoxTarjetaSeleccionada) //Procesar calculos
                    {
                        int.TryParse(txtConsultarCliente.Text, out clienteid);
                        double total = ventas.ClienteNoDeseaRegistrarse;
                        recargo = total * 0.1;
                        descuento = total * 0.10;
                        precioFinal = total + recargo - descuento;
                        MessageBox.Show($"Total antes del recargo y descuento: {total:C}\nRecargo aplicado: {recargo:C}\nDescuento aplicado: {descuento:C}\nTotal a pagar: {precioFinal:C}",
                                 "Descuento aplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        int.TryParse(txtConsultarCliente.Text, out clienteid);
                        double total = ventas.ClienteNoDeseaRegistrarse;
                        descuento = total * 0.10;
                        totalConDescuento = total - descuento;

                        MessageBox.Show($"Total antes del descuento: {total:C}\nDescuento aplicado: {descuento:C}\nTotal a pagar: {totalConDescuento:C}",
                                       "Descuento aplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                ventas.ClienteNoDeseaRegistrarse = 0;
                //this.Hide();
                this.DialogResult = DialogResult.OK;

            }
            else { MessageBox.Show("Cliente no existe, verifique el ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void AplicarBordesRedondeados(Button boton)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, 20, 20, 180, 90);
            path.AddArc(boton.Width - 20, 0, 20, 20, 270, 90);
            path.AddArc(boton.Width - 20, boton.Height - 20, 20, 20, 0, 90);
            path.AddArc(0, boton.Height - 20, 20, 20, 90, 90);
            path.CloseAllFigures();
            boton.Region = new Region(path);
        }
        private void IdCliente_Load(object sender, EventArgs e)
        {
           
            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)

            // Cambiar apariencia de botones
            Button[] botones = { btnAceptar };
            foreach (var boton in botones)
            {
                boton.BackColor = Color.FromArgb(0, 150, 255); // Azul bonito
                boton.ForeColor = Color.White;
                boton.FlatStyle = FlatStyle.Flat;
                boton.FlatAppearance.BorderSize = 0;
                boton.Cursor = Cursors.Hand;
                AplicarBordesRedondeados(boton);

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
        }
    }
}
