namespace Macdonals
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            label1 = new Label();
            groupBoxMenu = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            pictureGestionCliente = new PictureBox();
            pictureAyuda = new PictureBox();
            pictureContabilidad = new PictureBox();
            pictureInventario = new PictureBox();
            pictureVentas = new PictureBox();
            pictureGestionUsuario = new PictureBox();
            btnSalir = new Button();
            groupBoxMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureGestionCliente).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureAyuda).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureContabilidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureInventario).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureVentas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureGestionUsuario).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Vivaldi", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(119, 25);
            label1.Name = "label1";
            label1.Size = new Size(750, 71);
            label1.TabIndex = 0;
            label1.Text = "\"¡Bienvenido al Menú Principal!\"";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // groupBoxMenu
            // 
            groupBoxMenu.Controls.Add(label7);
            groupBoxMenu.Controls.Add(label6);
            groupBoxMenu.Controls.Add(label5);
            groupBoxMenu.Controls.Add(label4);
            groupBoxMenu.Controls.Add(label3);
            groupBoxMenu.Controls.Add(label2);
            groupBoxMenu.Controls.Add(pictureGestionCliente);
            groupBoxMenu.Controls.Add(pictureAyuda);
            groupBoxMenu.Controls.Add(pictureContabilidad);
            groupBoxMenu.Controls.Add(pictureInventario);
            groupBoxMenu.Controls.Add(pictureVentas);
            groupBoxMenu.Controls.Add(pictureGestionUsuario);
            groupBoxMenu.Font = new Font("Sans Serif Collection", 19.7999973F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBoxMenu.Location = new Point(119, 91);
            groupBoxMenu.Name = "groupBoxMenu";
            groupBoxMenu.Size = new Size(1625, 892);
            groupBoxMenu.TabIndex = 1;
            groupBoxMenu.TabStop = false;
            groupBoxMenu.Text = "Menu";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(1203, 774);
            label7.Name = "label7";
            label7.Size = new Size(336, 112);
            label7.TabIndex = 11;
            label7.Text = "Gestion de cliente";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(771, 774);
            label6.Name = "label6";
            label6.Size = new Size(149, 112);
            label6.TabIndex = 10;
            label6.Text = "Ayuda";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(178, 774);
            label5.Name = "label5";
            label5.Size = new Size(257, 112);
            label5.TabIndex = 9;
            label5.Text = "Contabilidad";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(1270, 367);
            label4.Name = "label4";
            label4.Size = new Size(218, 112);
            label4.TabIndex = 8;
            label4.Text = "Inventario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(771, 367);
            label3.Name = "label3";
            label3.Size = new Size(158, 112);
            label3.TabIndex = 7;
            label3.Text = "Ventas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(134, 367);
            label2.Name = "label2";
            label2.Size = new Size(367, 112);
            label2.TabIndex = 6;
            label2.Text = "Gestion de usuarios";
            // 
            // pictureGestionCliente
            // 
            pictureGestionCliente.Image = (Image)resources.GetObject("pictureGestionCliente.Image");
            pictureGestionCliente.Location = new Point(1149, 482);
            pictureGestionCliente.Name = "pictureGestionCliente";
            pictureGestionCliente.Size = new Size(448, 289);
            pictureGestionCliente.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureGestionCliente.TabIndex = 5;
            pictureGestionCliente.TabStop = false;
            pictureGestionCliente.Click += pictureGestionCliente_Click;
            // 
            // pictureAyuda
            // 
            pictureAyuda.Image = (Image)resources.GetObject("pictureAyuda.Image");
            pictureAyuda.Location = new Point(638, 482);
            pictureAyuda.Name = "pictureAyuda";
            pictureAyuda.Size = new Size(448, 289);
            pictureAyuda.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureAyuda.TabIndex = 4;
            pictureAyuda.TabStop = false;
            pictureAyuda.Click += pictureAyuda_Click;
            // 
            // pictureContabilidad
            // 
            pictureContabilidad.Image = (Image)resources.GetObject("pictureContabilidad.Image");
            pictureContabilidad.Location = new Point(98, 482);
            pictureContabilidad.Name = "pictureContabilidad";
            pictureContabilidad.Size = new Size(448, 289);
            pictureContabilidad.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureContabilidad.TabIndex = 3;
            pictureContabilidad.TabStop = false;
            pictureContabilidad.Click += pictureContabilidad_Click;
            // 
            // pictureInventario
            // 
            pictureInventario.Image = (Image)resources.GetObject("pictureInventario.Image");
            pictureInventario.Location = new Point(1149, 75);
            pictureInventario.Name = "pictureInventario";
            pictureInventario.Size = new Size(448, 289);
            pictureInventario.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureInventario.TabIndex = 2;
            pictureInventario.TabStop = false;
            pictureInventario.Click += pictureInventario_Click;
            // 
            // pictureVentas
            // 
            pictureVentas.Image = (Image)resources.GetObject("pictureVentas.Image");
            pictureVentas.Location = new Point(638, 75);
            pictureVentas.Name = "pictureVentas";
            pictureVentas.Size = new Size(448, 289);
            pictureVentas.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureVentas.TabIndex = 1;
            pictureVentas.TabStop = false;
            pictureVentas.Click += pictureVentas_Click;
            // 
            // pictureGestionUsuario
            // 
            pictureGestionUsuario.Image = (Image)resources.GetObject("pictureGestionUsuario.Image");
            pictureGestionUsuario.Location = new Point(98, 75);
            pictureGestionUsuario.Name = "pictureGestionUsuario";
            pictureGestionUsuario.Size = new Size(448, 289);
            pictureGestionUsuario.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureGestionUsuario.TabIndex = 0;
            pictureGestionUsuario.TabStop = false;
            pictureGestionUsuario.Click += pictureGestionUsuario_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.LemonChiffon;
            btnSalir.Font = new Font("Sans Serif Collection", 19.7999973F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(1534, 989);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(195, 91);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1902, 1153);
            Controls.Add(btnSalir);
            Controls.Add(groupBoxMenu);
            Controls.Add(label1);
            Name = "Menu";
            Text = "Menu";
            Load += Menu_Load;
            groupBoxMenu.ResumeLayout(false);
            groupBoxMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureGestionCliente).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureAyuda).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureContabilidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureInventario).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureVentas).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureGestionUsuario).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBoxMenu;
        private Button btnSalir;
        private PictureBox pictureGestionUsuario;
        private PictureBox pictureVentas;
        private PictureBox pictureInventario;
        private PictureBox pictureContabilidad;
        private PictureBox pictureAyuda;
        private PictureBox pictureGestionCliente;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}