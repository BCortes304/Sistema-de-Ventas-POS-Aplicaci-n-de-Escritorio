namespace Macdonals.vistas
{
    partial class RegistroCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistroCliente));
            groupBoxClienteNuevo = new GroupBox();
            label7 = new Label();
            txtCelularCliente = new TextBox();
            pictureBoxLimpiar = new PictureBox();
            pictureBoxDatosCliente = new PictureBox();
            label11 = new Label();
            txtCorreoCliente = new TextBox();
            txtCedulaCliente = new TextBox();
            label10 = new Label();
            label9 = new Label();
            txtNombreCliente = new TextBox();
            groupBoxClienteNuevo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLimpiar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDatosCliente).BeginInit();
            SuspendLayout();
            // 
            // groupBoxClienteNuevo
            // 
            groupBoxClienteNuevo.Controls.Add(label7);
            groupBoxClienteNuevo.Controls.Add(txtCelularCliente);
            groupBoxClienteNuevo.Controls.Add(pictureBoxLimpiar);
            groupBoxClienteNuevo.Controls.Add(pictureBoxDatosCliente);
            groupBoxClienteNuevo.Controls.Add(label11);
            groupBoxClienteNuevo.Controls.Add(txtCorreoCliente);
            groupBoxClienteNuevo.Controls.Add(txtCedulaCliente);
            groupBoxClienteNuevo.Controls.Add(label10);
            groupBoxClienteNuevo.Controls.Add(label9);
            groupBoxClienteNuevo.Controls.Add(txtNombreCliente);
            groupBoxClienteNuevo.Location = new Point(12, 14);
            groupBoxClienteNuevo.Name = "groupBoxClienteNuevo";
            groupBoxClienteNuevo.Size = new Size(474, 91);
            groupBoxClienteNuevo.TabIndex = 6;
            groupBoxClienteNuevo.TabStop = false;
            groupBoxClienteNuevo.Text = "Cliente Nuevo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(207, 61);
            label7.Name = "label7";
            label7.Size = new Size(33, 20);
            label7.TabIndex = 14;
            label7.Text = "Cel:";
            // 
            // txtCelularCliente
            // 
            txtCelularCliente.Location = new Point(244, 58);
            txtCelularCliente.Name = "txtCelularCliente";
            txtCelularCliente.Size = new Size(125, 27);
            txtCelularCliente.TabIndex = 13;
            // 
            // pictureBoxLimpiar
            // 
            pictureBoxLimpiar.Image = (Image)resources.GetObject("pictureBoxLimpiar.Image");
            pictureBoxLimpiar.Location = new Point(375, 50);
            pictureBoxLimpiar.Name = "pictureBoxLimpiar";
            pictureBoxLimpiar.Size = new Size(36, 35);
            pictureBoxLimpiar.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxLimpiar.TabIndex = 11;
            pictureBoxLimpiar.TabStop = false;
            pictureBoxLimpiar.Click += pictureBoxLimpiar_Click;
            // 
            // pictureBoxDatosCliente
            // 
            pictureBoxDatosCliente.Image = (Image)resources.GetObject("pictureBoxDatosCliente.Image");
            pictureBoxDatosCliente.Location = new Point(417, 50);
            pictureBoxDatosCliente.Name = "pictureBoxDatosCliente";
            pictureBoxDatosCliente.Size = new Size(36, 35);
            pictureBoxDatosCliente.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxDatosCliente.TabIndex = 12;
            pictureBoxDatosCliente.TabStop = false;
            pictureBoxDatosCliente.Click += pictureBoxDatosCliente_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(0, 61);
            label11.Name = "label11";
            label11.Size = new Size(54, 20);
            label11.TabIndex = 12;
            label11.Text = "Correo";
            // 
            // txtCorreoCliente
            // 
            txtCorreoCliente.Location = new Point(54, 58);
            txtCorreoCliente.Name = "txtCorreoCliente";
            txtCorreoCliente.Size = new Size(153, 27);
            txtCorreoCliente.TabIndex = 11;
            // 
            // txtCedulaCliente
            // 
            txtCedulaCliente.Location = new Point(252, 17);
            txtCedulaCliente.Name = "txtCedulaCliente";
            txtCedulaCliente.Size = new Size(195, 27);
            txtCedulaCliente.TabIndex = 10;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(216, 21);
            label10.Name = "label10";
            label10.Size = new Size(30, 20);
            label10.TabIndex = 9;
            label10.Text = "CC:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(0, 21);
            label9.Name = "label9";
            label9.Size = new Size(64, 20);
            label9.TabIndex = 8;
            label9.Text = "Nombre";
            // 
            // txtNombreCliente
            // 
            txtNombreCliente.Location = new Point(70, 18);
            txtNombreCliente.Name = "txtNombreCliente";
            txtNombreCliente.Size = new Size(137, 27);
            txtNombreCliente.TabIndex = 7;
            // 
            // RegistroCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(488, 117);
            Controls.Add(groupBoxClienteNuevo);
            Name = "RegistroCliente";
            Text = "RegistroCliente";
            Load += RegistroCliente_Load;
            groupBoxClienteNuevo.ResumeLayout(false);
            groupBoxClienteNuevo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLimpiar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxDatosCliente).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxClienteNuevo;
        private Label label7;
        private TextBox txtCelularCliente;
        private PictureBox pictureBoxLimpiar;
        private PictureBox pictureBoxDatosCliente;
        private Label label11;
        private TextBox txtCorreoCliente;
        private TextBox txtCedulaCliente;
        private Label label10;
        private Label label9;
        private TextBox txtNombreCliente;
    }
}