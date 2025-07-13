namespace Macdonals.vistas
{
    partial class GestionUsuario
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestionUsuario));
            groupBoxPermisosDeUsuario = new GroupBox();
            lvUsuarios = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            groupBox3 = new GroupBox();
            label2 = new Label();
            txtDocumento1 = new TextBox();
            cboListaDePermisos = new ComboBox();
            btnAgregarPermisos = new Button();
            groupBox2 = new GroupBox();
            btnEliminarUsuario = new Button();
            label1 = new Label();
            txtDocumento = new TextBox();
            btnSalir = new Button();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            btnReporte = new Button();
            groupBoxPermisosDeUsuario.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBoxPermisosDeUsuario
            // 
            groupBoxPermisosDeUsuario.Controls.Add(lvUsuarios);
            groupBoxPermisosDeUsuario.Controls.Add(groupBox3);
            groupBoxPermisosDeUsuario.Controls.Add(groupBox2);
            groupBoxPermisosDeUsuario.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBoxPermisosDeUsuario.Location = new Point(62, 153);
            groupBoxPermisosDeUsuario.Name = "groupBoxPermisosDeUsuario";
            groupBoxPermisosDeUsuario.Size = new Size(1664, 841);
            groupBoxPermisosDeUsuario.TabIndex = 0;
            groupBoxPermisosDeUsuario.TabStop = false;
            groupBoxPermisosDeUsuario.Text = "Permisos de usuario";
            // 
            // lvUsuarios
            // 
            lvUsuarios.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            lvUsuarios.GridLines = true;
            lvUsuarios.Location = new Point(61, 76);
            lvUsuarios.Name = "lvUsuarios";
            lvUsuarios.Size = new Size(1547, 484);
            lvUsuarios.TabIndex = 9;
            lvUsuarios.UseCompatibleStateImageBehavior = false;
            lvUsuarios.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Nombre";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Apellido";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Documento";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(txtDocumento1);
            groupBox3.Controls.Add(cboListaDePermisos);
            groupBox3.Controls.Add(btnAgregarPermisos);
            groupBox3.Location = new Point(61, 585);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(800, 221);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Asignar permisos";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 53);
            label2.Name = "label2";
            label2.Size = new Size(181, 28);
            label2.TabIndex = 7;
            label2.Text = "Ingrese documento";
            // 
            // txtDocumento1
            // 
            txtDocumento1.Location = new Point(6, 87);
            txtDocumento1.Name = "txtDocumento1";
            txtDocumento1.Size = new Size(448, 57);
            txtDocumento1.TabIndex = 3;
            // 
            // cboListaDePermisos
            // 
            cboListaDePermisos.FormattingEnabled = true;
            cboListaDePermisos.Location = new Point(6, 150);
            cboListaDePermisos.Name = "cboListaDePermisos";
            cboListaDePermisos.Size = new Size(448, 58);
            cboListaDePermisos.TabIndex = 1;
            cboListaDePermisos.SelectedIndexChanged += cboListaDePermisos_SelectedIndexChanged;
            // 
            // btnAgregarPermisos
            // 
            btnAgregarPermisos.BackColor = Color.LemonChiffon;
            btnAgregarPermisos.Location = new Point(579, 134);
            btnAgregarPermisos.Name = "btnAgregarPermisos";
            btnAgregarPermisos.Size = new Size(191, 58);
            btnAgregarPermisos.TabIndex = 2;
            btnAgregarPermisos.Text = "Agregar permiso";
            btnAgregarPermisos.UseVisualStyleBackColor = false;
            btnAgregarPermisos.Click += btnAgregarPermisos_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnEliminarUsuario);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(txtDocumento);
            groupBox2.Location = new Point(901, 585);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(672, 221);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Eliminar usuario";
            // 
            // btnEliminarUsuario
            // 
            btnEliminarUsuario.BackColor = Color.LemonChiffon;
            btnEliminarUsuario.Location = new Point(471, 116);
            btnEliminarUsuario.Name = "btnEliminarUsuario";
            btnEliminarUsuario.Size = new Size(180, 58);
            btnEliminarUsuario.TabIndex = 3;
            btnEliminarUsuario.Text = "Eliminar usuario";
            btnEliminarUsuario.UseVisualStyleBackColor = false;
            btnEliminarUsuario.Click += btnEliminarUsuario_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(23, 65);
            label1.Name = "label1";
            label1.Size = new Size(181, 28);
            label1.TabIndex = 6;
            label1.Text = "Ingrese documento";
            // 
            // txtDocumento
            // 
            txtDocumento.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtDocumento.Location = new Point(23, 95);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(384, 57);
            txtDocumento.TabIndex = 5;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.LemonChiffon;
            btnSalir.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(1542, 1019);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(169, 71);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Vivaldi", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(62, 43);
            label3.Name = "label3";
            label3.Size = new Size(850, 71);
            label3.TabIndex = 8;
            label3.Text = "\"Bienvenido a la Gestión de Usuarios\"";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(948, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(139, 135);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // btnReporte
            // 
            btnReporte.BackColor = Color.LemonChiffon;
            btnReporte.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnReporte.Location = new Point(1326, 1019);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(188, 71);
            btnReporte.TabIndex = 10;
            btnReporte.Text = "Reporte";
            btnReporte.UseVisualStyleBackColor = false;
            btnReporte.Click += btnReporte_Click;
            // 
            // GestionUsuario
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1902, 1153);
            Controls.Add(btnReporte);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(btnSalir);
            Controls.Add(groupBoxPermisosDeUsuario);
            Name = "GestionUsuario";
            Text = "GestionUsuario";
            Load += GestionUsuario_Load;
            groupBoxPermisosDeUsuario.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxPermisosDeUsuario;
        private ComboBox cboListaDePermisos;
        private Label label1;
        private TextBox txtDocumento;
        private Button btnEliminarUsuario;
        private Button btnAgregarPermisos;
        private Button btnSalir;
        private GroupBox groupBox3;
        private GroupBox groupBox2;
        private Label label2;
        private TextBox txtDocumento1;
        private Label label3;
        private PictureBox pictureBox1;
        private ListView lvUsuarios;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private Button btnReporte;
    }
}