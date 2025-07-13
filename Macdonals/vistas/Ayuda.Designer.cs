namespace Macdonals.vistas
{
    partial class Ayuda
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
            label1 = new Label();
            btnEnviar = new Button();
            txtDescripcion = new TextBox();
            groupBoxAyuda = new GroupBox();
            txtAsunto = new TextBox();
            label5 = new Label();
            label4 = new Label();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            label3 = new Label();
            label2 = new Label();
            btnSalir = new Button();
            lblFecha = new Label();
            errorProvider1 = new ErrorProvider(components);
            groupBoxAyuda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Vivaldi", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(120, 29);
            label1.Name = "label1";
            label1.Size = new Size(455, 71);
            label1.TabIndex = 0;
            label1.Text = "Gestor de incidencias";
            // 
            // btnEnviar
            // 
            btnEnviar.BackColor = Color.LemonChiffon;
            btnEnviar.Location = new Point(1486, 784);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(161, 69);
            btnEnviar.TabIndex = 1;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(253, 388);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(1356, 355);
            txtDescripcion.TabIndex = 2;
            // 
            // groupBoxAyuda
            // 
            groupBoxAyuda.Controls.Add(txtAsunto);
            groupBoxAyuda.Controls.Add(label5);
            groupBoxAyuda.Controls.Add(label4);
            groupBoxAyuda.Controls.Add(txtTelefono);
            groupBoxAyuda.Controls.Add(txtNombre);
            groupBoxAyuda.Controls.Add(label3);
            groupBoxAyuda.Controls.Add(label2);
            groupBoxAyuda.Controls.Add(txtDescripcion);
            groupBoxAyuda.Controls.Add(btnEnviar);
            groupBoxAyuda.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBoxAyuda.Location = new Point(120, 118);
            groupBoxAyuda.Name = "groupBoxAyuda";
            groupBoxAyuda.Size = new Size(1704, 901);
            groupBoxAyuda.TabIndex = 3;
            groupBoxAyuda.TabStop = false;
            groupBoxAyuda.Text = "Informacion de  ticket";
            // 
            // txtAsunto
            // 
            txtAsunto.Location = new Point(168, 93);
            txtAsunto.Name = "txtAsunto";
            txtAsunto.Size = new Size(626, 57);
            txtAsunto.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 100);
            label5.Name = "label5";
            label5.Size = new Size(142, 50);
            label5.TabIndex = 8;
            label5.Text = "Asunto:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(882, 163);
            label4.Name = "label4";
            label4.Size = new Size(167, 50);
            label4.TabIndex = 7;
            label4.Text = "Telefono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(1079, 163);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(530, 57);
            txtTelefono.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(1079, 66);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(530, 57);
            txtNombre.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(882, 66);
            label3.Name = "label3";
            label3.Size = new Size(161, 50);
            label3.TabIndex = 4;
            label3.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 388);
            label2.Name = "label2";
            label2.Size = new Size(215, 50);
            label2.TabIndex = 3;
            label2.Text = "Descripcion:";
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.LemonChiffon;
            btnSalir.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(1613, 1034);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(154, 59);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Vivaldi", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFecha.ForeColor = Color.White;
            lblFecha.Location = new Point(1482, 44);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(228, 71);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "lblFecha";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Ayuda
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1902, 1153);
            Controls.Add(btnSalir);
            Controls.Add(lblFecha);
            Controls.Add(groupBoxAyuda);
            Controls.Add(label1);
            Name = "Ayuda";
            Text = "Ayuda";
            Load += Ayuda_Load;
            groupBoxAyuda.ResumeLayout(false);
            groupBoxAyuda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnEnviar;
        private TextBox txtDescripcion;
        private GroupBox groupBoxAyuda;
        private Label label2;
        private TextBox txtAsunto;
        private Label label5;
        private Label label4;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private Label label3;
        private Button btnSalir;
        private Label lblFecha;
        private ErrorProvider errorProvider1;
    }
}