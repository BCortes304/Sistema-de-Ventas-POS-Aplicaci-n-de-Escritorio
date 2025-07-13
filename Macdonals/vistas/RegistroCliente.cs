using Macdonals.dao;
using Macdonals.diseño;
using Macdonals.entidades;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Macdonals.vistas
{
    public partial class RegistroCliente : Form
    {
        public int CedulaCliente { get; set; }
        public bool ClienteRegistradoConExito { get; set; } = true;
        public RegistroCliente()
        {
            InitializeComponent();
            ClienteRegistradoConExito =true;    
        }
        private void pictureBoxDatosCliente_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtNombreCliente.Text) ||
                string.IsNullOrWhiteSpace(txtCelularCliente.Text) ||
                string.IsNullOrWhiteSpace(txtCorreoCliente.Text) ||
                string.IsNullOrWhiteSpace(txtCedulaCliente.Text))
            {
                MessageBox.Show("Por favor complete todos los campos antes de registrar al cliente.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCedulaCliente.Text, out int cedula))
            {
                MessageBox.Show("La cédula debe ser un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            //int.TryParse(txtCedulaCliente.Text, out int cedula);
            //CedulaCliente = cedula;
            Usuario usuario = new Usuario();
            usuario.NombreCliente = txtNombreCliente.Text;
            usuario.CelularCliente = txtCelularCliente.Text;
            usuario.CorreoCliente = txtCorreoCliente.Text;
            usuario.CedulaCliente = cedula;

            UsuarioDao usuarioDao = new UsuarioDao();
            //usuarioDao.datosCliente(usuario);
            bool registroExitoso = usuarioDao.datosCliente(usuario);

            if (!registroExitoso)
            {
                ClienteRegistradoConExito = false; //fallo
                
                return; // Detiene si falló el registro
            }
            //Ventas ventas = new Ventas();
            this.DialogResult = DialogResult.OK;

            
            this.Close(); // Puedes cerrar la ventana si ya terminaste de registrar
        }
        private void pictureBoxLimpiar_Click(object sender, EventArgs e)
        {
            txtCedulaCliente.Clear();
            txtCelularCliente.Clear();
            txtCorreoCliente.Clear();
            txtNombreCliente.Clear();
        }

        private void RegistroCliente_Load(object sender, EventArgs e)
        {
            Designer designer = new Designer();

            groupBoxClienteNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxClienteNuevo.BackColor = Color.WhiteSmoke;  // Fondo interior claro

            designer.RedondearGroupBox(groupBoxClienteNuevo);
        }
    }
}
