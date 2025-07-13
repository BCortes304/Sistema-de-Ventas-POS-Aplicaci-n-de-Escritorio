namespace Macdonals.vistas
{
    partial class GestionCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionCliente));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            groupBoxClientes = new GroupBox();
            lvClientes = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            btnSalir = new Button();
            txtDocumento = new TextBox();
            label2 = new Label();
            btnEliminar = new Button();
            pictureReporteCliente = new PictureBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBoxClientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureReporteCliente).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Vivaldi", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(90, 18);
            label1.Name = "label1";
            label1.Size = new Size(850, 71);
            label1.TabIndex = 0;
            label1.Text = "\"Bienvenido a la Gestión de Usuarios\"";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1547, 41);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(155, 110);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // groupBoxClientes
            // 
            groupBoxClientes.Controls.Add(lvClientes);
            groupBoxClientes.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBoxClientes.Location = new Point(70, 229);
            groupBoxClientes.Name = "groupBoxClientes";
            groupBoxClientes.Size = new Size(1692, 749);
            groupBoxClientes.TabIndex = 11;
            groupBoxClientes.TabStop = false;
            groupBoxClientes.Text = "Clientes";
            // 
            // lvClientes
            // 
            lvClientes.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lvClientes.Location = new Point(39, 60);
            lvClientes.Name = "lvClientes";
            lvClientes.Size = new Size(1601, 663);
            lvClientes.TabIndex = 0;
            lvClientes.UseCompatibleStateImageBehavior = false;
            lvClientes.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Id";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Nombre Cliente";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Celular";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Correo";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Fecha";
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.LemonChiffon;
            btnSalir.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(1534, 1002);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(176, 61);
            btnSalir.TabIndex = 12;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // txtDocumento
            // 
            txtDocumento.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtDocumento.Location = new Point(631, 143);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(441, 57);
            txtDocumento.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(281, 150);
            label2.Name = "label2";
            label2.Size = new Size(335, 50);
            label2.TabIndex = 2;
            label2.Text = "Ingrese documento:";
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.LemonChiffon;
            btnEliminar.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnEliminar.Location = new Point(1088, 138);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(178, 62);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // pictureReporteCliente
            // 
            pictureReporteCliente.Image = (Image)resources.GetObject("pictureReporteCliente.Image");
            pictureReporteCliente.Location = new Point(1375, 1002);
            pictureReporteCliente.Name = "pictureReporteCliente";
            pictureReporteCliente.Size = new Size(99, 71);
            pictureReporteCliente.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureReporteCliente.TabIndex = 24;
            pictureReporteCliente.TabStop = false;
            pictureReporteCliente.Click += pictureReporteCliente_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // GestionCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1902, 1153);
            Controls.Add(pictureReporteCliente);
            Controls.Add(btnEliminar);
            Controls.Add(label2);
            Controls.Add(txtDocumento);
            Controls.Add(btnSalir);
            Controls.Add(groupBoxClientes);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "GestionCliente";
            Text = "GestionCliente";
            Load += GestionCliente_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBoxClientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureReporteCliente).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private PictureBox pictureBox1;
        private GroupBox groupBoxClientes;
        private Button btnSalir;
        private ListView lvClientes;
        private Label label2;
        private TextBox txtDocumento;
        private Button btnEliminar;
        private PictureBox pictureReporteCliente;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ErrorProvider errorProvider1;
    }
}