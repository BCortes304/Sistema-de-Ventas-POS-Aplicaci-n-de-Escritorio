using Macdonals.dao;
using Macdonals.diseño;
using Macdonals.entidades;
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

namespace Macdonals.vistas.ingresoDeDatos
{
    public partial class RegistroDeUsuarioNuevo : Form
    {
        //llamar a instancia
        private ErrorProvider errorProvider = new ErrorProvider();
        public RegistroDeUsuarioNuevo()
        {
            InitializeComponent();
        }
        public void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtUsuario.Text = "";
            txtContrasena.Text = "";
            txtConfirmarContrasena.Text = "";
            txtDocumento.Text = "";
            //error provider
            errorProvider.SetError(txtNombre, "");
            errorProvider.SetError(txtApellido, "");
            errorProvider.SetError(txtUsuario, "");
            errorProvider.SetError(txtDocumento, "");
            errorProvider.SetError(txtContrasena, "");
            errorProvider.SetError(txtConfirmarContrasena, "");

        }
        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            iconoError();
            // Crear una lista de los TextBox a validar
            var campos = new List<TextBox> { txtNombre, txtApellido, txtUsuario, txtContrasena, txtConfirmarContrasena,txtDocumento };
            // Verificar si alguno de los campos está vacío
            if (campos.Any(campo => string.IsNullOrEmpty(campo.Text)))
            {
                await Task.Delay(3000); // Retrasar 3 segundos (3000 milisegundos)
                MessageBox.Show("Los campos están incompletos. Por favor, diligéncielos completamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.RegistrarError($"Los campos están incompletos. Por favor, diligéncielos completamente");
            }
            else
            {

                if (txtContrasena.Text == txtConfirmarContrasena.Text)
                {
                    UsuarioDao usuarioDao = new UsuarioDao();
                    Confirmacion confirmacion = new Confirmacion();
                    confirmacion.ShowDialog();

                    if (confirmacion.BotonPresionado)
                    {
                        // enviar_registro_bd();
                        bool registroExitoso = enviar_registro_bd();

                        if (registroExitoso)
                        {
                            btnLimpiar_Click(this, EventArgs.Empty);
                        }

                    }
                }
                else
                {
                    MessageBox.Show("Las contraseñas ingresadas no coinciden. Por favor, verifique e intente nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Logger.RegistrarError($"Las contraseñas ingresadas no coinciden. Por favor, verifique e intente nuevamente.");
                }

            }
        }
        private void iconoError()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { errorProvider.SetError(txtNombre, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtApellido.Text)) { errorProvider.SetError(txtApellido, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtUsuario.Text)) { errorProvider.SetError(txtUsuario, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtDocumento.Text)) { errorProvider.SetError(txtDocumento, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtContrasena.Text)) { errorProvider.SetError(txtContrasena, "El campo no puede estar vacio."); }
            if (string.IsNullOrWhiteSpace(txtConfirmarContrasena.Text)) { errorProvider.SetError(txtConfirmarContrasena, "El campo no puede estar vacio."); }
        }
        public bool enviar_registro_bd()
        {
            try
            {
                Usuario usuario = new Usuario();
                usuario.Nombre = txtNombre.Text;
                usuario.Apellido = txtApellido.Text;
                usuario.usuario1 = txtUsuario.Text;
                usuario.Contrasena = txtContrasena.Text;
                usuario.Documento = txtDocumento.Text;

                UsuarioDao usuarioDao = new UsuarioDao();
                return usuarioDao.insert(usuario); // retorna true o false
            }
            catch (Exception ex)
            {
                Logger.RegistrarError("Error al enviar el registro a la base de datos: " + ex.Message);
                return false; // <-- ¡Aquí está el return que te faltaba!
            }

        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            SistemaDeSeguridad sistemaDeSeguridad = new SistemaDeSeguridad();
            sistemaDeSeguridad.Show();
            this.Hide();
        }
        //Diseño   
        private void RegistroDeUsuarioNuevo_Load(object sender, EventArgs e)
        {
            Designer designer = new Designer();
            groupBoxUsuarioNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxUsuarioNuevo.BackColor = Color.WhiteSmoke;  // Fondo interior claro
            designer.RedondearGroupBox(groupBoxUsuarioNuevo);


            // Cambiar apariencia de botones
            Button[] botones = { btnLimpiar, btnAgregar, btnSalir};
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
