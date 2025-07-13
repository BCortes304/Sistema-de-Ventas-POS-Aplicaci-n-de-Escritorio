namespace Macdonals.vistas.ingresoDeDatos
{
    partial class Confirmacion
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
            lblMensaje = new Label();
            lblMensaje1 = new Label();
            btnSi = new Button();
            btnNo = new Button();
            SuspendLayout();
            // 
            // lblMensaje
            // 
            lblMensaje.AutoSize = true;
            lblMensaje.ForeColor = Color.White;
            lblMensaje.Location = new Point(40, 25);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(292, 20);
            lblMensaje.TabIndex = 0;
            lblMensaje.Text = "\"Por favor, verifique los datos ingresados.\" ";
            lblMensaje.Click += lblMensaje_Click;
            // 
            // lblMensaje1
            // 
            lblMensaje1.AutoSize = true;
            lblMensaje1.ForeColor = Color.White;
            lblMensaje1.Location = new Point(79, 45);
            lblMensaje1.Name = "lblMensaje1";
            lblMensaje1.Size = new Size(198, 20);
            lblMensaje1.TabIndex = 1;
            lblMensaje1.Text = "\"¿Está seguro de continuar?\"";
            // 
            // btnSi
            // 
            btnSi.BackColor = Color.LemonChiffon;
            btnSi.Location = new Point(52, 82);
            btnSi.Name = "btnSi";
            btnSi.Size = new Size(94, 29);
            btnSi.TabIndex = 2;
            btnSi.Text = "SI";
            btnSi.UseVisualStyleBackColor = false;
            btnSi.Click += btnSi_Click;
            // 
            // btnNo
            // 
            btnNo.BackColor = Color.LemonChiffon;
            btnNo.Location = new Point(183, 82);
            btnNo.Name = "btnNo";
            btnNo.Size = new Size(94, 29);
            btnNo.TabIndex = 3;
            btnNo.Text = "NO";
            btnNo.UseVisualStyleBackColor = false;
            btnNo.Click += btnNo_Click;
            // 
            // Confirmacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(373, 123);
            Controls.Add(btnNo);
            Controls.Add(btnSi);
            Controls.Add(lblMensaje1);
            Controls.Add(lblMensaje);
            Name = "Confirmacion";
            Text = "Confirmacion";
            Load += Confirmacion_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMensaje;
        private Label lblMensaje1;
        private Button btnSi;
        private Button btnNo;
    }
}