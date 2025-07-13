using Macdonals.dao;
using Macdonals.entidades;
using Macdonals.vistas;
using Macdonals.vistas.ingresoDeDatos;
using System.Diagnostics.Eventing.Reader;
using System.Security.Cryptography; //using Agregados para encriptar la contraseña
using System.Text;//using Agregados para encriptar la contraseña

//diseño
using System.Drawing.Drawing2D; // <--- Importante arriba
using System.Drawing.Drawing2D;
using Macdonals.diseño; // muy importante arriba


namespace Macdonals
{
    public partial class SistemaDeSeguridad : Form
    {
        public bool BotonPresionadoRegistrate { get; private set; } // Propiedad pública que indica si se presionó el botón Registrate
        public bool OlvideContrasena { get; private set; }// Propiedad pública que indica si se presionó el botón Olvide contraseña

        public ErrorProvider errorProvider = new ErrorProvider();// Crear una instancia de ErrorProvider (puedes agregarlo desde el diseñador)
        int codigo;
        public SistemaDeSeguridad()
        {
            InitializeComponent();
        }
        //Diseño
          
         
        public void SistemaDeSeguridad_Load(object sender, EventArgs e)
        {
            Designer designer = new Designer();
          
            groupBoxLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxLogin.BackColor = Color.WhiteSmoke;  // Fondo interior claro

            designer.RedondearGroupBox(groupBoxLogin);

            // Cambiar apariencia de botones
            Button[] botones = { btnIngresar, btnLimpiar, btnRegistrate, btnOlvideContrasena };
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
            
            // Labels principales
            // Hacer el Label transparente
            lblMacdonals.Parent = this; // El formulario debe ser su "padre"
            lblMacdonals.BackColor = Color.Transparent;
            lblMacdonals.ForeColor = Color.White;
            
            // Labels internos
            lblUsuario.ForeColor = Color.FromArgb(34, 36, 49);
            label2.ForeColor = Color.FromArgb(34, 36, 49);
            label1.ForeColor = Color.FromArgb(34, 36, 49);

            // Botones
            btnIngresar.BackColor = Color.FromArgb(0, 122, 204);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.FlatAppearance.BorderSize = 0;

            btnLimpiar.BackColor = Color.FromArgb(0, 122, 204);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;

            btnOlvideContrasena.BackColor = Color.FromArgb(0, 122, 204);
            btnOlvideContrasena.ForeColor = Color.White;
            btnOlvideContrasena.FlatStyle = FlatStyle.Flat;
            btnOlvideContrasena.FlatAppearance.BorderSize = 0;

            btnRegistrate.BackColor = Color.FromArgb(0, 122, 204);
            btnRegistrate.ForeColor = Color.White;
            btnRegistrate.FlatStyle = FlatStyle.Flat;
            btnRegistrate.FlatAppearance.BorderSize = 0;
        }
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            // Limpiar mensajes de error anteriores
            errorProvider.SetError(txtUsuario, string.Empty);
            errorProvider.SetError(txtContrasena, string.Empty);

            // Validar si los campos están vacíos
            bool camposValidos = true;
            if (string.IsNullOrWhiteSpace(usuario))
            {
                errorProvider.SetError(txtUsuario, "El campo no puede estar vacío.");
                camposValidos = false;
                Logger.RegistrarError($"El campo usuario no puede estar vacío: ");
            }


            if (string.IsNullOrWhiteSpace(contrasena))
            {
                errorProvider.SetError(txtContrasena, "El campo no puede estar vacío.");
                camposValidos = false;
                Logger.RegistrarError($"El campo contraseña no puede estar vacío: ");
            }

            // Detener la ejecución si hay errores en los campos
            if (!camposValidos)
            {
                return;
            }

            // Encriptar contraseña
            using (SHA256 tipoDeEcriptado = SHA256.Create())
            {
                byte[] bytes = tipoDeEcriptado.ComputeHash(Encoding.UTF8.GetBytes(contrasena));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                contrasena = builder.ToString();
            }

            UsuarioDao usuarioDao = new UsuarioDao();
            int rol = usuarioDao.ObtenerRolUsuario(usuario, contrasena);

            // Registrar el intento de acceso
            Logger.RegistrarError($"Intento de inicio de sesión para usuario: {usuario}"); //--------------------

            if (rol >= 0)
            {
                // Pasar el rol al menú principal
                Menu menu = new Menu(rol);
                menu.Show();
                this.Hide();
            }
            else
            {
                Logger.RegistrarError($"Acceso denegado para el usuario: {usuario}");
                lblAcessoDenegado.Text = "Acceso Denegado";
            }

        }
        private void btnLimpiar_Click(object sender, EventArgs e) //Metodo para limpiar textbox
        {
            txtUsuario.Text = "";
            txtContrasena.Text = "";
            lblAcessoDenegado.Text = "";
            txtValidarCodigo.Text = "";


            errorProvider.SetError(txtUsuario, "");
            errorProvider.SetError(txtContrasena, "");
            Logger.RegistrarError($"Se presiono el botón de (Limpiar): ");
        }
        private void btnRegistrate_Click(object sender, EventArgs e)
        {
            BotonPresionadoRegistrate = true;
            filtrosDeSeguridad();
            Logger.RegistrarError($"Se presiono el botón de (Registrate): ");
        }
        private void btnOlvideContrasena_Click(object sender, EventArgs e)
        {
            OlvideContrasena = true;
            filtrosDeSeguridad();
        }
        private void filtrosDeSeguridad()
        {
            //string.IsNullOrWhiteSpace
            //errorProvider.SetError(txtContrasena, "El campo no puede estar vacio.");
            if (string.IsNullOrWhiteSpace(txtValidarCodigo.Text))
            {
                errorProvider.SetError(txtValidarCodigo, "El campo no puede estar vacio");
                MessageBox.Show("\"Por favor, póngase en contacto con el administrador\npara solicitar el código de seguridad.\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                errorProvider.SetError(txtValidarCodigo, "");
                Logger.RegistrarError($"El campo codigo de seguridad no puede estar vacio: ");
            }
            else
            {

                if (int.TryParse(txtValidarCodigo.Text, out codigo))
                {
                    UsuarioDao usuarioDao = new UsuarioDao();
                    // Validar codigo
                    if (usuarioDao.ValidarCodigo(codigo))
                    {
                        switch (true)
                        {
                            case bool _ when BotonPresionadoRegistrate:
                                RegistroDeUsuarioNuevo registroDeUsuarioNuevo = new RegistroDeUsuarioNuevo();
                                registroDeUsuarioNuevo.Show();
                                this.Hide();
                                break;

                            case bool _ when OlvideContrasena:
                                ContrasenaOlvidada contrasenaOlvidada = new ContrasenaOlvidada();
                                contrasenaOlvidada.Show();
                                this.Hide();
                                break;

                            default:
                                // Si no se cumple ninguna de las condiciones anteriores
                                break;
                        }
                        usuarioDao.actualizar_codigo();// Actualizar el código después de la validación
                    }// Si el código no es correcto
                    else
                    {
                        MessageBox.Show("\"El código de seguridad es incorrecto.\nPor favor, inténtelo nuevamente.\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Logger.RegistrarError($"El código de seguridad es incorrecto");
                    }
                }// Si el código no es un número entero
                else
                {
                    MessageBox.Show("El código de seguridad debe contener únicamente caracteres numéricos enteros.\ncódigo de seguridad es incorrecto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Logger.RegistrarError($"El código de seguridad debe contener únicamente caracteres numéricos enteros.");
                }
            }
        }

        private void label1_Click(object sender, EventArgs e){ }
    }
}
