using Macdonals.dao;
using Macdonals.entidades;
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

namespace Macdonals.vistas.ingresoDeDatos
{
    public partial class Confirmacion : Form
    {
        public bool BotonPresionado { get; private set; }// Propiedad pública que indica si se presionó el botón
        public Confirmacion()
        {
            InitializeComponent();
            BotonPresionado = false;
        }

        private void btnNo_Click(object sender, EventArgs e) { this.Hide(); }
        private void btnSi_Click(object sender, EventArgs e)
        {
            BotonPresionado = true;
            this.Hide();
            Logger.RegistrarError($"Se preciono el bonton si para registrar usuarios");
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
        private void Confirmacion_Load(object sender, EventArgs e)
        {

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)

            // Cambiar apariencia de botones
               Button[] botones = { btnNo, btnSi };

            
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

        private void lblMensaje_Click(object sender, EventArgs e){}
    }
}
