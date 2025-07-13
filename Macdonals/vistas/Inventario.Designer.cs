namespace Macdonals.vistas
{
    partial class Inventario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Inventario));
            btnStock = new Button();
            groupBoxProductos = new GroupBox();
            dtgvProducto = new DataGridView();
            label1 = new Label();
            btnSalir = new Button();
            txtBuscar = new TextBox();
            pictureBoxBuscar = new PictureBox();
            groupBoxProductos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvProducto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBuscar).BeginInit();
            SuspendLayout();
            // 
            // btnStock
            // 
            btnStock.BackColor = Color.LemonChiffon;
            btnStock.Location = new Point(1566, 970);
            btnStock.Name = "btnStock";
            btnStock.Size = new Size(175, 50);
            btnStock.TabIndex = 0;
            btnStock.Text = "Stock";
            btnStock.UseVisualStyleBackColor = false;
            btnStock.Click += btnStock_Click;
            // 
            // groupBoxProductos
            // 
            groupBoxProductos.Controls.Add(dtgvProducto);
            groupBoxProductos.Location = new Point(132, 260);
            groupBoxProductos.Name = "groupBoxProductos";
            groupBoxProductos.Size = new Size(1636, 628);
            groupBoxProductos.TabIndex = 1;
            groupBoxProductos.TabStop = false;
            groupBoxProductos.Text = "Productos";
            // 
            // dtgvProducto
            // 
            dtgvProducto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgvProducto.Location = new Point(69, 26);
            dtgvProducto.Name = "dtgvProducto";
            dtgvProducto.RowHeadersWidth = 51;
            dtgvProducto.Size = new Size(1506, 596);
            dtgvProducto.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Vivaldi", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(535, 40);
            label1.Name = "label1";
            label1.Size = new Size(862, 71);
            label1.TabIndex = 2;
            label1.Text = "¡Bienvenido al Sistema de Inventario!";
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.LemonChiffon;
            btnSalir.Location = new Point(1368, 968);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(175, 52);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.Location = new Point(619, 166);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(548, 57);
            txtBuscar.TabIndex = 5;
            // 
            // pictureBoxBuscar
            // 
            pictureBoxBuscar.Image = (Image)resources.GetObject("pictureBoxBuscar.Image");
            pictureBoxBuscar.Location = new Point(1185, 153);
            pictureBoxBuscar.Name = "pictureBoxBuscar";
            pictureBoxBuscar.Size = new Size(97, 70);
            pictureBoxBuscar.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxBuscar.TabIndex = 6;
            pictureBoxBuscar.TabStop = false;
            pictureBoxBuscar.Click += pictureBoxBuscar_Click;
            // 
            // Inventario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1902, 1153);
            Controls.Add(groupBoxProductos);
            Controls.Add(pictureBoxBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(btnSalir);
            Controls.Add(btnStock);
            Controls.Add(label1);
            Name = "Inventario";
            Text = "Inventario";
            Load += Inventario_Load;
            groupBoxProductos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgvProducto).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBuscar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStock;
        private GroupBox groupBoxProductos;
        private Label label1;
        private Button btnSalir;
        private DataGridView dtgvProducto;
        private TextBox txtBuscar;
        private PictureBox pictureBoxBuscar;
    }
}