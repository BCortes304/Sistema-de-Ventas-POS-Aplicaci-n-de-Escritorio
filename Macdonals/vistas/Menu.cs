using Macdonals.dao;
using Macdonals.diseño;
using Macdonals.entidades;
using Macdonals.vistas;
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

namespace Macdonals
{
    public partial class Menu : Form
    {
        private int rolUsuario;
        public Menu(int rol)
        {
            InitializeComponent();
            rolUsuario = rol;

        }
        private void pictureGestionUsuario_Click(object sender, EventArgs e)
        {
          

            // Verifica si el rol tiene acceso
            if (rolUsuario == 1) // Solo el administrador tiene acceso
            {
                GestionUsuario gestionUsuario = new GestionUsuario();
                gestionUsuario.Show();
                this.Hide();
            }
            else if (rolUsuario == 0) // Usuario sin rol
            {
                MessageBox.Show("No tienes permisos asignados. Contacta al administrador.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Este módulo está restringido a supervisores y vendedores.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void pictureVentas_Click(object sender, EventArgs e)
        {
            if (rolUsuario == 1 || rolUsuario == 2 || rolUsuario == 3) // Administrador, Supervisor y Vendedor tienen acceso
            {
                Ventas ventas = new Ventas();
                ventas.Show();
                this.Hide();
            }
            else if (rolUsuario == 0) // Usuario sin rol
            {
                MessageBox.Show("No tienes permisos asignados. Contacta al administrador.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void pictureInventario_Click(object sender, EventArgs e)
        {
            if (rolUsuario == 1 || rolUsuario == 2) // Administrador, Supervisor y Vendedor tienen acceso
            {
                Inventario inventario = new Inventario();
                inventario.Show();
                this.Hide();
            }

            else if (rolUsuario == 0) // Usuario sin rol
            {
                MessageBox.Show("No tienes permisos asignados. Contacta al administrador.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Este módulo está restringido a vendedores.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void pictureContabilidad_Click(object sender, EventArgs e)
        {
            if (rolUsuario == 1) // Administrador, Supervisor y Vendedor tienen acceso
            {
                Contabilidad contabilidad = new Contabilidad();
                contabilidad.Show();
                this.Hide();
            }
            else if (rolUsuario == 0) // Usuario sin rol
            {
                MessageBox.Show("No tienes permisos asignados. Contacta al administrador.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Este módulo está restringido a supervisores y vendedores.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void pictureAyuda_Click(object sender, EventArgs e)
        {
            if (rolUsuario == 1 || rolUsuario == 2 || rolUsuario == 3) // Administrador, Supervisor y Vendedor tienen acceso
            {
                Ayuda ayuda = new Ayuda();
                ayuda.Show();
                this.Hide();
            }
            else if (rolUsuario == 0) // Usuario sin rol
            {
                MessageBox.Show("No tienes permisos asignados. Contacta al administrador.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("No tienes permisos para acceder a este módulo.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void pictureGestionCliente_Click(object sender, EventArgs e)
        {
            // Verifica si el rol tiene acceso
            if (rolUsuario == 1) // Solo el administrador tiene acceso
            {
                GestionCliente gestioncliente = new GestionCliente();
                gestioncliente.Show();
                this.Hide();
            }
            else if (rolUsuario == 0) // Usuario sin rol
            {
                MessageBox.Show("No tienes permisos asignados. Contacta al administrador.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("No tienes permisos para acceder a este módulo.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            SistemaDeSeguridad sistemaDeSeguridad = new SistemaDeSeguridad();
            sistemaDeSeguridad.Show();
            this.Hide();
        }




        //Diseño
        private void Menu_Load(object sender, EventArgs e)
        {
            Designer designer = new Designer();
            //pictureGestionUsuario
            pictureGestionUsuario.MouseEnter += pictureGestionUsuario_MouseEnter;
            pictureGestionUsuario.MouseLeave += pictureGestionUsuario_MouseLeave;
            //pictureVentas
            pictureVentas.MouseEnter += pictureVentas_MouseEnter;
            pictureVentas.MouseLeave += pictureVentas_MouseLeave;

            //pictureInventario
            pictureInventario.MouseEnter += pictureInventario_MouseEnter;
            pictureInventario.MouseLeave += pictureInventario_MouseLeave;

            //pictureContabilidad
            pictureContabilidad.MouseEnter += pictureContabilidad_MouseEnter;
            pictureContabilidad.MouseLeave += pictureContabilidad_MouseLeave;

            //pictureAyuda
            pictureAyuda.MouseEnter += pictureAyuda_MouseEnter;
            pictureAyuda.MouseLeave += pictureAyuda_MouseLeave;

            //pictureGestionCliente
            pictureGestionCliente.MouseEnter += pictureGestionCliente_MouseEnter;
            pictureGestionCliente.MouseLeave += pictureGestionCliente_MouseLeave;

            groupBoxMenu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxMenu.BackColor = Color.WhiteSmoke;  // Fondo interior claro
            designer.RedondearGroupBox(groupBoxMenu);

            // Cambiar apariencia de botones
            Button[] botones = { btnSalir };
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


                // Botones
                btnSalir.BackColor = Color.FromArgb(0, 122, 204);
                btnSalir.ForeColor = Color.White;
                btnSalir.FlatStyle = FlatStyle.Flat;
                btnSalir.FlatAppearance.BorderSize = 0;
            }
        }

        // Evento cuando el mouse entra al PictureBox
        private void pictureGestionUsuario_MouseEnter(object sender, EventArgs e)
        {
            pictureGestionUsuario.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureGestionUsuario.Size = new Size(
                pictureGestionUsuario.Width + 10,
                pictureGestionUsuario.Height + 10
            );
            pictureGestionUsuario.Location = new Point(
                pictureGestionUsuario.Location.X - 5,
                pictureGestionUsuario.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureGestionUsuario_MouseLeave(object sender, EventArgs e)
        {
            pictureGestionUsuario.BackColor = Color.Transparent; // Restaurar fondo
            pictureGestionUsuario.Size = new Size(
                pictureGestionUsuario.Width - 10,
                pictureGestionUsuario.Height - 10
            );
            pictureGestionUsuario.Location = new Point(
                pictureGestionUsuario.Location.X + 5,
                pictureGestionUsuario.Location.Y + 5
            );
        }

        private void pictureVentas_MouseEnter(object sender, EventArgs e)
        {
            pictureVentas.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureVentas.Size = new Size(
                pictureVentas.Width + 10,
                pictureVentas.Height + 10
            );
            pictureVentas.Location = new Point(
                pictureVentas.Location.X - 5,
                pictureVentas.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureVentas_MouseLeave(object sender, EventArgs e)
        {
            pictureVentas.BackColor = Color.Transparent; // Restaurar fondo
            pictureVentas.Size = new Size(
                pictureVentas.Width - 10,
                pictureVentas.Height - 10
            );
            pictureVentas.Location = new Point(
                pictureVentas.Location.X + 5,
                pictureVentas.Location.Y + 5
            );
        }

        //pictureInventario
        private void pictureInventario_MouseEnter(object sender, EventArgs e)
        {
            pictureInventario.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureInventario.Size = new Size(
                pictureInventario.Width + 10,
                pictureInventario.Height + 10
            );
            pictureInventario.Location = new Point(
                pictureInventario.Location.X - 5,
                pictureInventario.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureInventario_MouseLeave(object sender, EventArgs e)
        {
            pictureInventario.BackColor = Color.Transparent; // Restaurar fondo
            pictureInventario.Size = new Size(
                pictureInventario.Width - 10,
                pictureInventario.Height - 10
            );
            pictureInventario.Location = new Point(
                pictureInventario.Location.X + 5,
                pictureInventario.Location.Y + 5
            );
        }

        //pictureContabilidad

        private void pictureContabilidad_MouseEnter(object sender, EventArgs e)
        {
            pictureContabilidad.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureContabilidad.Size = new Size(
                pictureContabilidad.Width + 10,
                pictureContabilidad.Height + 10
            );
            pictureContabilidad.Location = new Point(
                pictureContabilidad.Location.X - 5,
                pictureContabilidad.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureContabilidad_MouseLeave(object sender, EventArgs e)
        {
            pictureContabilidad.BackColor = Color.Transparent; // Restaurar fondo
            pictureContabilidad.Size = new Size(
                pictureContabilidad.Width - 10,
                pictureContabilidad.Height - 10
            );
            pictureContabilidad.Location = new Point(
                pictureContabilidad.Location.X + 5,
                pictureContabilidad.Location.Y + 5
            );
        }

        //pictureAyuda
        private void pictureAyuda_MouseEnter(object sender, EventArgs e)
        {
            pictureAyuda.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureAyuda.Size = new Size(
                pictureAyuda.Width + 10,
                pictureAyuda.Height + 10
            );
            pictureAyuda.Location = new Point(
                pictureAyuda.Location.X - 5,
                pictureAyuda.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureAyuda_MouseLeave(object sender, EventArgs e)
        {
            pictureAyuda.BackColor = Color.Transparent; // Restaurar fondo
            pictureAyuda.Size = new Size(
                pictureAyuda.Width - 10,
                pictureAyuda.Height - 10
            );
            pictureAyuda.Location = new Point(
                pictureAyuda.Location.X + 5,
                    pictureAyuda.Location.Y + 5
            );
        }

        //pictureGestionCliente
        private void pictureGestionCliente_MouseEnter(object sender, EventArgs e)
        {
            pictureGestionCliente.BackColor = Color.LightBlue; // Fondo azul claro temporal
            pictureGestionCliente.Size = new Size(
                pictureGestionCliente.Width + 10,
                pictureGestionCliente.Height + 10
            );
            pictureGestionCliente.Location = new Point(
                pictureGestionCliente.Location.X - 5,
                pictureGestionCliente.Location.Y - 5
            );
        }

        // Evento cuando el mouse sale del PictureBox
        private void pictureGestionCliente_MouseLeave(object sender, EventArgs e)
        {
            pictureGestionCliente.BackColor = Color.Transparent; // Restaurar fondo
            pictureGestionCliente.Size = new Size(
                pictureGestionCliente.Width - 10,
                pictureGestionCliente.Height - 10
            );
            pictureGestionCliente.Location = new Point(
                pictureGestionCliente.Location.X + 5,
                    pictureGestionCliente.Location.Y + 5
            );
        }

        
    }
}
