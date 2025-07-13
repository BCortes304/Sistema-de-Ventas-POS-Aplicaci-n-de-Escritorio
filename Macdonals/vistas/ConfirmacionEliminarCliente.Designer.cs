namespace Macdonals.vistas
{
    partial class ConfirmacionEliminarCliente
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
            label2 = new Label();
            btnSi = new Button();
            btnNo = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(35, 20);
            label1.Name = "label1";
            label1.Size = new Size(311, 20);
            label1.TabIndex = 1;
            label1.Text = "\"Por favor, verifique el documento ingresado\"";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(12, 40);
            label2.Name = "label2";
            label2.Size = new Size(345, 20);
            label2.TabIndex = 2;
            label2.Text = "\"¿Está seguro de que desea eliminar este usuario?\"";
            // 
            // btnSi
            // 
            btnSi.BackColor = Color.LemonChiffon;
            btnSi.Location = new Point(66, 72);
            btnSi.Name = "btnSi";
            btnSi.Size = new Size(94, 29);
            btnSi.TabIndex = 3;
            btnSi.Text = "Si";
            btnSi.UseVisualStyleBackColor = false;
            btnSi.Click += btnSi_Click;
            // 
            // btnNo
            // 
            btnNo.BackColor = Color.LemonChiffon;
            btnNo.Location = new Point(183, 72);
            btnNo.Name = "btnNo";
            btnNo.Size = new Size(94, 29);
            btnNo.TabIndex = 4;
            btnNo.Text = "No";
            btnNo.UseVisualStyleBackColor = false;
            btnNo.Click += btnNo_Click;
            // 
            // ConfirmacionEliminarCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(373, 123);
            Controls.Add(btnNo);
            Controls.Add(btnSi);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ConfirmacionEliminarCliente";
            Text = "ConfirmacionEliminarCliente";
            Load += ConfirmacionEliminarCliente_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnSi;
        private Button btnNo;
    }
}