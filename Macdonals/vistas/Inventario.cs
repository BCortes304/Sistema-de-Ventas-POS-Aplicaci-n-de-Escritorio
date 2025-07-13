using Macdonals.dao;
using Macdonals.diseño;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Macdonals.vistas
{
    public partial class Inventario : Form
    {
        public Inventario()
        {
            InitializeComponent();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            Stock stock = new Stock();
            stock.Show();
            this.Hide();
        }

        private void Inventario_Load(object sender, EventArgs e)
        {
            Designer designer = new Designer();

            groupBoxProductos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            this.BackColor = Color.FromArgb(45, 50, 70); // Fondo general oscuro (azul noche elegante)
            groupBoxProductos.BackColor = Color.WhiteSmoke;  // Fondo interior claro

            designer.RedondearGroupBox(groupBoxProductos);

            // Cambiar apariencia de botones
            Button[] botones = { btnSalir, btnStock };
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

                // 1) Que dentro del GroupBox, el DataGridView llene todo su espacio
                dtgvProducto.Dock = DockStyle.Fill;

                // 2) Ajusta las columnas para que ocupen todo el ancho disponible
                dtgvProducto.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Opcional: si quieres que las filas también se ajusten en altura
                // dtgvProducto.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                // --- tu código de estilo y carga de datos sigue igual ---
                dtgvProducto.EnableHeadersVisualStyles = false;
                dtgvProducto.ColumnHeadersDefaultCellStyle.BackColor = Color.LightBlue;
                dtgvProducto.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                dtgvProducto.ColumnHeadersDefaultCellStyle.Font =
                    new Font(dtgvProducto.Font, FontStyle.Bold);

                UsuarioDao usuarioDao = new UsuarioDao();
                DataTable dt = usuarioDao.obtenerListadoProducto();

                if (dt != null && dt.Rows.Count > 0)
                    dtgvProducto.DataSource = dt;
                else
                    MessageBox.Show("No hay productos para mostrar.", "Información",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void pictureBoxBuscar_Click(object sender, EventArgs e)
        {
            // Verificar que el DataGridView tiene filas
            if (dtgvProducto.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos en la tabla para buscar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el texto de búsqueda
            string textoBusqueda = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(textoBusqueda))
            {
                MessageBox.Show("Por favor, ingrese un texto para buscar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Restaurar el color original de todas las celdas antes de buscar
            foreach (DataGridViewRow fila in dtgvProducto.Rows)
            {
                foreach (DataGridViewCell celda in fila.Cells)
                {
                    celda.Style.BackColor = Color.White;
                }
            }

            bool encontrado = false; // Variable para saber si se encontró algo

            // Buscar coincidencias en todas las celdas
            foreach (DataGridViewRow fila in dtgvProducto.Rows)
            {
                foreach (DataGridViewCell celda in fila.Cells)
                {
                    if (celda.Value != null && celda.Value.ToString().IndexOf(textoBusqueda, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        celda.Style.BackColor = Color.LightGreen; // Resaltar en verde
                        encontrado = true;
                    }
                }
            }

            // Si no se encontró nada, mostrar mensaje
            if (!encontrado)
            {
                MessageBox.Show("No se encontró ninguna coincidencia.", "Resultado de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            SistemaDeSeguridad sistemaDeSeguridad = new SistemaDeSeguridad();
            sistemaDeSeguridad.Show();
            this.Hide();
        }

        
    }
}
