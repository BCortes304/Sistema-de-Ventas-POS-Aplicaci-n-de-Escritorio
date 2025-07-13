using Macdonals.dao;
using Macdonals.diseño;
using Macdonals.entidades;
using Macdonals.vistas.ingresoDeDatos;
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

namespace Macdonals.vistas
{
    public partial class ContrasenaOlvidada : Form
    {
        //llamar a instancia
        private ErrorProvider errorProvider = new ErrorProvider();
        public ContrasenaOlvidada()
        {
            InitializeComponent();
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            SistemaDeSeguridad sistemaDeSeguridad = new SistemaDeSeguridad();
            sistemaDeSeguridad.Show();
            this.Hide();
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtDocumentoABuscar.Text = "";
            txtContrasenaNueva.Text = "";
            txtConfirmacionDeContrasena.Text = "";
            errorProvider.SetError(txtDocumentoABuscar, "");
            errorProvider.SetError(txtContrasenaNueva, "");
            errorProvider.SetError(txtConfirmacionDeContrasena, "");
        }
        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDocumentoABuscar.Text)) { errorProvider.SetError(txtDocumentoABuscar, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtContrasenaNueva.Text)) { errorProvider.SetError(txtContrasenaNueva, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtConfirmacionDeContrasena.Text)) { errorProvider.SetError(txtConfirmacionDeContrasena, "El campo no puede estar vacio."); }
            // Crear una lista de los TextBox a validar
            var campos = new List<TextBox> { txtDocumentoABuscar, txtContrasenaNueva, txtConfirmacionDeContrasena };
            if (campos.Any(campo => string.IsNullOrEmpty(campo.Text)))
            {
                await Task.Delay(3000); // Retrasar 3 segundos (3000 milisegundos)
                MessageBox.Show("Los campos están incompletos. Por favor, diligéncielos completamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (txtContrasenaNueva.Text == txtConfirmacionDeContrasena.Text)
                {
                    Usuario usuario = new Usuario();
                    usuario.Documento = txtDocumentoABuscar.Text;
                    usuario.Contrasena = txtContrasenaNueva.Text;

                    UsuarioDao baseDeDatos = new UsuarioDao();
                    baseDeDatos.update(usuario);

                    if (baseDeDatos.filasActualizada)
                    {
                        MessageBox.Show("\"La contraseña se ha actualizado con éxito\"", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnLimpiar_Click(sender, new EventArgs());
                        Logger.RegistrarError($"La contraseña se ha actualizado con éxito");
                    }
                    else
                    {
                        MessageBox.Show("\"El documento ingresado no existe. Por favor, verifíquelo e inténtelo nuevamente.\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Logger.RegistrarError($"El documento ingresado no existe. Por favor, verifíquelo e inténtelo nuevamente.");
                    }
                }
                else
                {
                    MessageBox.Show("Las contraseñas ingresadas no coinciden. Por favor, verifique e intente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Logger.RegistrarError($"Las contraseñas ingresadas no coinciden. Por favor, verifique e intente nuevamente.");
                }
            }
        }
        private void txtDocumentoABuscar_TextChanged(object sender, EventArgs e) { }


       
        private void ContrasenaOlvidada_Load(object sender, EventArgs e)
        {
            Designer designer = new Designer();
            groupBoxContrasenaOlvidada.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxContrasenaOlvidada.BackColor = Color.WhiteSmoke;  // Fondo interior claro
            designer.RedondearGroupBox(groupBoxContrasenaOlvidada);


            // Cambiar apariencia de botones
            Button[] botones = { btnLimpiar, btnEnviar, btnSalir };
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
        }
    }
}
