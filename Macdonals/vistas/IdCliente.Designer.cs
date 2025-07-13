namespace Macdonals.vistas
{
    partial class IdCliente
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
            txtConsultarCliente = new TextBox();
            btnAceptar = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(55, 20);
            label1.Name = "label1";
            label1.Size = new Size(246, 20);
            label1.TabIndex = 0;
            label1.Text = "\"Por favor, ingrese el ID del cliente.\"";
            // 
            // txtConsultarCliente
            // 
            txtConsultarCliente.Location = new Point(55, 52);
            txtConsultarCliente.Name = "txtConsultarCliente";
            txtConsultarCliente.Size = new Size(246, 27);
            txtConsultarCliente.TabIndex = 1;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.LemonChiffon;
            btnAceptar.Location = new Point(129, 85);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(94, 29);
            btnAceptar.TabIndex = 2;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // IdCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(373, 123);
            Controls.Add(btnAceptar);
            Controls.Add(txtConsultarCliente);
            Controls.Add(label1);
            Name = "IdCliente";
            Text = "IdCliente";
            Load += IdCliente_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtConsultarCliente;
        private Button btnAceptar;
        private ErrorProvider errorProvider1;
    }
}