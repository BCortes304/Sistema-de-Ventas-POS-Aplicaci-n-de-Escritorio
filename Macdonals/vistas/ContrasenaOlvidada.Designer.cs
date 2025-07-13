namespace Macdonals.vistas
{
    partial class ContrasenaOlvidada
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
            label1 = new Label();
            groupBoxContrasenaOlvidada = new GroupBox();
            txtConfirmacionDeContrasena = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txtContrasenaNueva = new TextBox();
            btnLimpiar = new Button();
            btnSalir = new Button();
            btnEnviar = new Button();
            txtDocumentoABuscar = new TextBox();
            label2 = new Label();
            groupBoxContrasenaOlvidada.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Vivaldi", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(356, 34);
            label1.Name = "label1";
            label1.Size = new Size(491, 71);
            label1.TabIndex = 0;
            label1.Text = "Cambio de Contraseña";
            // 
            // groupBoxContrasenaOlvidada
            // 
            groupBoxContrasenaOlvidada.Controls.Add(txtConfirmacionDeContrasena);
            groupBoxContrasenaOlvidada.Controls.Add(label4);
            groupBoxContrasenaOlvidada.Controls.Add(label3);
            groupBoxContrasenaOlvidada.Controls.Add(txtContrasenaNueva);
            groupBoxContrasenaOlvidada.Controls.Add(btnLimpiar);
            groupBoxContrasenaOlvidada.Controls.Add(btnSalir);
            groupBoxContrasenaOlvidada.Controls.Add(btnEnviar);
            groupBoxContrasenaOlvidada.Controls.Add(txtDocumentoABuscar);
            groupBoxContrasenaOlvidada.Controls.Add(label2);
            groupBoxContrasenaOlvidada.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBoxContrasenaOlvidada.Location = new Point(141, 108);
            groupBoxContrasenaOlvidada.Name = "groupBoxContrasenaOlvidada";
            groupBoxContrasenaOlvidada.Size = new Size(865, 390);
            groupBoxContrasenaOlvidada.TabIndex = 1;
            groupBoxContrasenaOlvidada.TabStop = false;
            groupBoxContrasenaOlvidada.Text = "Restaurar Acceso ";
            // 
            // txtConfirmacionDeContrasena
            // 
            txtConfirmacionDeContrasena.Font = new Font("Segoe UI", 13.8F);
            txtConfirmacionDeContrasena.Location = new Point(450, 240);
            txtConfirmacionDeContrasena.Name = "txtConfirmacionDeContrasena";
            txtConfirmacionDeContrasena.PasswordChar = '*';
            txtConfirmacionDeContrasena.Size = new Size(225, 38);
            txtConfirmacionDeContrasena.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(59, 228);
            label4.Name = "label4";
            label4.Size = new Size(380, 50);
            label4.TabIndex = 7;
            label4.Text = "Confirmar contraseña:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(66, 154);
            label3.Name = "label3";
            label3.Size = new Size(322, 50);
            label3.TabIndex = 6;
            label3.Text = "Contraseña nueva:";
            // 
            // txtContrasenaNueva
            // 
            txtContrasenaNueva.Font = new Font("Segoe UI", 13.8F);
            txtContrasenaNueva.Location = new Point(450, 166);
            txtContrasenaNueva.Name = "txtContrasenaNueva";
            txtContrasenaNueva.PasswordChar = '*';
            txtContrasenaNueva.Size = new Size(226, 38);
            txtContrasenaNueva.TabIndex = 5;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.LemonChiffon;
            btnLimpiar.Location = new Point(498, 316);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(153, 55);
            btnLimpiar.TabIndex = 4;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.LemonChiffon;
            btnSalir.Location = new Point(674, 316);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(157, 55);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnEnviar
            // 
            btnEnviar.BackColor = Color.LemonChiffon;
            btnEnviar.Location = new Point(324, 316);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(153, 55);
            btnEnviar.TabIndex = 2;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // txtDocumentoABuscar
            // 
            txtDocumentoABuscar.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDocumentoABuscar.Location = new Point(451, 95);
            txtDocumentoABuscar.Name = "txtDocumentoABuscar";
            txtDocumentoABuscar.Size = new Size(225, 38);
            txtDocumentoABuscar.TabIndex = 1;
            txtDocumentoABuscar.TextChanged += txtDocumentoABuscar_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 83);
            label2.Name = "label2";
            label2.Size = new Size(373, 50);
            label2.TabIndex = 0;
            label2.Text = "Ingrese el documento:";
            // 
            // ContrasenaOlvidada
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1110, 569);
            Controls.Add(groupBoxContrasenaOlvidada);
            Controls.Add(label1);
            Name = "ContrasenaOlvidada";
            Text = "Contraseña Olvidada";
            Load += ContrasenaOlvidada_Load;
            groupBoxContrasenaOlvidada.ResumeLayout(false);
            groupBoxContrasenaOlvidada.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBoxContrasenaOlvidada;
        private Button btnEnviar;
        private TextBox txtDocumentoABuscar;
        private Label label2;
        private Button btnLimpiar;
        private Button btnSalir;
        private TextBox txtConfirmacionDeContrasena;
        private Label label4;
        private Label label3;
        private TextBox txtContrasenaNueva;
    }
}