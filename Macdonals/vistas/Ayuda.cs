using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Net;
using System.Net.Mail;
using Macdonals.diseño;

namespace Macdonals.vistas
{
    public partial class Ayuda : Form
    {
        public Ayuda()
        {
            InitializeComponent();
        }

        private void Ayuda_Load(object sender, EventArgs e)
        {
            lblFecha.Text = DateTime.Today.ToString("d");

            Designer designer = new Designer();

            groupBoxAyuda.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxAyuda.BackColor = Color.White;  // Fondo interior claro

            designer.RedondearGroupBox(groupBoxAyuda);
            // Cambiar apariencia de botones
            System.Windows.Forms.Button[] botones = { btnEnviar, btnSalir };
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

        private void btnSalir_Click(object sender, EventArgs e)
        {
            SistemaDeSeguridad sistemaDeSeguridad = new SistemaDeSeguridad();
            sistemaDeSeguridad.Show();
            this.Hide();
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            bool hayErrores = false;
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtTelefono, "El teléfono debe contener solo números.");
                hayErrores = true;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "El campo no puede estar vacío.");
                hayErrores = true;
            }

            if (string.IsNullOrWhiteSpace(txtAsunto.Text))
            {
                errorProvider1.SetError(txtAsunto, "El campo no puede estar vacío.");
                hayErrores = true;
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                errorProvider1.SetError(txtDescripcion, "El campo no puede estar vacío.");
                hayErrores = true;
            }

            if (hayErrores)
            {
                MessageBox.Show("Existen campos incompletos o con errores. Por favor, verifique e intente nuevamente.", "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    string nombre = txtNombre.Text;
                    string telefono = txtTelefono.Text;
                    string asunto = txtAsunto.Text;
                    string descripcion = txtDescripcion.Text;
                    string fecha = lblFecha.Text;

                    MailMessage mensaje = new MailMessage();
                    mensaje.From = new MailAddress("tucorreo@gmail.com"); // ← Cambia esto
                    mensaje.To.Add("duvany8@gmail.com");
                    mensaje.Subject = $"Incidencia: {asunto}";
                    mensaje.Body = $"Fecha: {fecha}\nNombre: {nombre}\nTeléfono: {telefono}\n\nDescripción:\n{descripcion}";
                    mensaje.IsBodyHtml = false;

                    SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                    smtp.Credentials = new NetworkCredential("duvany8@gmail.com", "gbov jxxk tyln lqph"); // ← Cambia esto
                    smtp.EnableSsl = true;
                    smtp.Send(mensaje);

                    MessageBox.Show("Incidencia enviada exitosamente al correo.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al enviar el correo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
