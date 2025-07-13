namespace Macdonals.vistas
{
    partial class Ventas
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ventas));
            label1 = new Label();
            lblFecha = new Label();
            label3 = new Label();
            groupBox1 = new GroupBox();
            pictureLimpiar = new PictureBox();
            pictureBoxAgregar = new PictureBox();
            pictureBoxDepositoElectronico = new PictureBox();
            label8 = new Label();
            pictureBoxTarjeta = new PictureBox();
            pictureBoxEfectivo = new PictureBox();
            lblPrecio = new Label();
            label6 = new Label();
            txtCantidad = new TextBox();
            label5 = new Label();
            label4 = new Label();
            txtIdProducto = new TextBox();
            btnSalir = new Button();
            btnTotal = new Button();
            groupBoxVentas = new GroupBox();
            pictureBoxBorrar = new PictureBox();
            listCargarProducto = new ListView();
            columnHeaderProducto = new ColumnHeader();
            columnHeaderCantidad = new ColumnHeader();
            columnHeaderPrecioU = new ColumnHeader();
            columnHeaderPrecioFinal = new ColumnHeader();
            btnFactura = new Button();
            errorProvider1 = new ErrorProvider(components);
            btnSalir1 = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureLimpiar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAgregar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDepositoElectronico).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTarjeta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEfectivo).BeginInit();
            groupBoxVentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxBorrar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Vivaldi", 28.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(1214, 33);
            label1.Name = "label1";
            label1.Size = new Size(265, 55);
            label1.TabIndex = 0;
            label1.Text = "Fecha Actual:";
            label1.Click += label1_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Vivaldi", 28.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFecha.ForeColor = Color.White;
            lblFecha.Location = new Point(1476, 33);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(173, 55);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "lblFecha";
            lblFecha.Click += lblFecha_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Vivaldi", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(235, 17);
            label3.Name = "label3";
            label3.Size = new Size(639, 71);
            label3.TabIndex = 2;
            label3.Text = "Gestión Integral de Ventas";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureLimpiar);
            groupBox1.Controls.Add(pictureBoxAgregar);
            groupBox1.Controls.Add(pictureBoxDepositoElectronico);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(pictureBoxTarjeta);
            groupBox1.Controls.Add(pictureBoxEfectivo);
            groupBox1.Controls.Add(lblPrecio);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtCantidad);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtIdProducto);
            groupBox1.Location = new Point(30, 56);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(627, 869);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Area de Venta";
            // 
            // pictureLimpiar
            // 
            pictureLimpiar.Image = (Image)resources.GetObject("pictureLimpiar.Image");
            pictureLimpiar.Location = new Point(232, 388);
            pictureLimpiar.Name = "pictureLimpiar";
            pictureLimpiar.Size = new Size(158, 151);
            pictureLimpiar.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureLimpiar.TabIndex = 14;
            pictureLimpiar.TabStop = false;
            pictureLimpiar.Click += pictureLimpiar_Click_1;
            // 
            // pictureBoxAgregar
            // 
            pictureBoxAgregar.Image = (Image)resources.GetObject("pictureBoxAgregar.Image");
            pictureBoxAgregar.Location = new Point(428, 388);
            pictureBoxAgregar.Name = "pictureBoxAgregar";
            pictureBoxAgregar.Size = new Size(162, 151);
            pictureBoxAgregar.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxAgregar.TabIndex = 6;
            pictureBoxAgregar.TabStop = false;
            pictureBoxAgregar.Click += pictureBoxAgregar_Click;
            // 
            // pictureBoxDepositoElectronico
            // 
            pictureBoxDepositoElectronico.Image = (Image)resources.GetObject("pictureBoxDepositoElectronico.Image");
            pictureBoxDepositoElectronico.Location = new Point(347, 702);
            pictureBoxDepositoElectronico.Name = "pictureBoxDepositoElectronico";
            pictureBoxDepositoElectronico.Size = new Size(129, 135);
            pictureBoxDepositoElectronico.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxDepositoElectronico.TabIndex = 9;
            pictureBoxDepositoElectronico.TabStop = false;
            pictureBoxDepositoElectronico.Click += pictureBoxDepositoElectronico_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(32, 621);
            label8.Name = "label8";
            label8.Size = new Size(266, 50);
            label8.TabIndex = 7;
            label8.Text = "Medio de pago:";
            // 
            // pictureBoxTarjeta
            // 
            pictureBoxTarjeta.Image = (Image)resources.GetObject("pictureBoxTarjeta.Image");
            pictureBoxTarjeta.Location = new Point(183, 702);
            pictureBoxTarjeta.Name = "pictureBoxTarjeta";
            pictureBoxTarjeta.Size = new Size(136, 135);
            pictureBoxTarjeta.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxTarjeta.TabIndex = 8;
            pictureBoxTarjeta.TabStop = false;
            pictureBoxTarjeta.Click += pictureBoxTarjeta_Click;
            // 
            // pictureBoxEfectivo
            // 
            pictureBoxEfectivo.Image = (Image)resources.GetObject("pictureBoxEfectivo.Image");
            pictureBoxEfectivo.Location = new Point(32, 702);
            pictureBoxEfectivo.Name = "pictureBoxEfectivo";
            pictureBoxEfectivo.Size = new Size(131, 135);
            pictureBoxEfectivo.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxEfectivo.TabIndex = 6;
            pictureBoxEfectivo.TabStop = false;
            pictureBoxEfectivo.Click += pictureBoxEfectivo_Click;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(329, 279);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(160, 50);
            lblPrecio.TabIndex = 5;
            lblPrecio.Text = "lblPrecio";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(265, 229);
            label6.Name = "label6";
            label6.Size = new Size(338, 50);
            label6.TabIndex = 4;
            label6.Text = "Precio del producto:";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(32, 254);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(186, 57);
            txtCantidad.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 201);
            label5.Name = "label5";
            label5.Size = new Size(177, 50);
            label5.TabIndex = 2;
            label5.Text = "Cantidad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 76);
            label4.Name = "label4";
            label4.Size = new Size(359, 50);
            label4.TabIndex = 1;
            label4.Text = "Ingrese (Id) producto:";
            // 
            // txtIdProducto
            // 
            txtIdProducto.Location = new Point(18, 129);
            txtIdProducto.Name = "txtIdProducto";
            txtIdProducto.Size = new Size(345, 57);
            txtIdProducto.TabIndex = 0;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.LemonChiffon;
            btnSalir.Location = new Point(671, 409);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnTotal
            // 
            btnTotal.BackColor = Color.LemonChiffon;
            btnTotal.Location = new Point(1221, 824);
            btnTotal.Name = "btnTotal";
            btnTotal.Size = new Size(197, 78);
            btnTotal.TabIndex = 9;
            btnTotal.Text = "Total";
            btnTotal.UseVisualStyleBackColor = false;
            btnTotal.Click += btnTotal_Click;
            // 
            // groupBoxVentas
            // 
            groupBoxVentas.Controls.Add(pictureBoxBorrar);
            groupBoxVentas.Controls.Add(listCargarProducto);
            groupBoxVentas.Controls.Add(btnFactura);
            groupBoxVentas.Controls.Add(btnTotal);
            groupBoxVentas.Controls.Add(groupBox1);
            groupBoxVentas.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBoxVentas.Location = new Point(231, 87);
            groupBoxVentas.Name = "groupBoxVentas";
            groupBoxVentas.Size = new Size(1452, 925);
            groupBoxVentas.TabIndex = 13;
            groupBoxVentas.TabStop = false;
            groupBoxVentas.Text = "Ventas";
            // 
            // pictureBoxBorrar
            // 
            pictureBoxBorrar.Image = Properties.Resources.x1_removebg_preview;
            pictureBoxBorrar.Location = new Point(677, 813);
            pictureBoxBorrar.Name = "pictureBoxBorrar";
            pictureBoxBorrar.Size = new Size(142, 89);
            pictureBoxBorrar.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxBorrar.TabIndex = 14;
            pictureBoxBorrar.TabStop = false;
            pictureBoxBorrar.Click += pictureBoxBorrar_Click;
            // 
            // listCargarProducto
            // 
            listCargarProducto.Columns.AddRange(new ColumnHeader[] { columnHeaderProducto, columnHeaderCantidad, columnHeaderPrecioU, columnHeaderPrecioFinal });
            listCargarProducto.Location = new Point(663, 26);
            listCargarProducto.Name = "listCargarProducto";
            listCargarProducto.Size = new Size(769, 781);
            listCargarProducto.TabIndex = 11;
            listCargarProducto.UseCompatibleStateImageBehavior = false;
            listCargarProducto.View = View.Details;
            // 
            // columnHeaderProducto
            // 
            columnHeaderProducto.Text = "Producto";
            // 
            // columnHeaderCantidad
            // 
            columnHeaderCantidad.Text = "Cantidad";
            columnHeaderCantidad.TextAlign = HorizontalAlignment.Center;
            // 
            // columnHeaderPrecioU
            // 
            columnHeaderPrecioU.Text = "PrecioU";
            columnHeaderPrecioU.TextAlign = HorizontalAlignment.Center;
            // 
            // columnHeaderPrecioFinal
            // 
            columnHeaderPrecioFinal.Text = "PrecioFinal";
            columnHeaderPrecioFinal.TextAlign = HorizontalAlignment.Center;
            // 
            // btnFactura
            // 
            btnFactura.BackColor = Color.LemonChiffon;
            btnFactura.Location = new Point(999, 824);
            btnFactura.Name = "btnFactura";
            btnFactura.Size = new Size(201, 78);
            btnFactura.TabIndex = 10;
            btnFactura.Text = "Factura";
            btnFactura.UseVisualStyleBackColor = false;
            btnFactura.Click += btnFactura_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // btnSalir1
            // 
            btnSalir1.BackColor = Color.LemonChiffon;
            btnSalir1.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSalir1.Location = new Point(1486, 1018);
            btnSalir1.Name = "btnSalir1";
            btnSalir1.Size = new Size(197, 78);
            btnSalir1.TabIndex = 14;
            btnSalir1.Text = "Salir";
            btnSalir1.UseVisualStyleBackColor = false;
            btnSalir1.Click += btnSalir1_Click;
            // 
            // Ventas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1902, 1153);
            Controls.Add(btnSalir1);
            Controls.Add(groupBoxVentas);
            Controls.Add(btnSalir);
            Controls.Add(label3);
            Controls.Add(lblFecha);
            Controls.Add(label1);
            Name = "Ventas";
            Text = "Ventas";
            Load += Ventas_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureLimpiar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAgregar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDepositoElectronico).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxTarjeta).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxEfectivo).EndInit();
            groupBoxVentas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxBorrar).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblFecha;
        private Label label3;
        private GroupBox groupBox1;
        private Label label5;
        private Label label4;
        private TextBox txtIdProducto;
        private Button btnTotal;
        private Label label8;
        private Label lblPrecio;
        private Label label6;
        private TextBox txtCantidad;
        private Button button4;
        private Button btnSalir;
        private GroupBox groupBoxVentas;
        private PictureBox pictureBoxTarjeta;
        private PictureBox pictureBoxEfectivo;
        private PictureBox pictureBoxDepositoElectronico;
        private PictureBox pictureBoxAgregar;
        private PictureBox pictureLimpiar;
        private Button btnFactura;
        private ListView listCargarProducto;
        private ColumnHeader columnHeaderProducto;
        private ColumnHeader columnHeaderCantidad;
        private ColumnHeader columnHeaderPrecioU;
        private ColumnHeader columnHeaderPrecioFinal;
        private ErrorProvider errorProvider1;
        private PictureBox pictureBoxBorrar;
        private Button btnSalir1;
       
    }
}