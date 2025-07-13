namespace Macdonals
{
    partial class SistemaDeSeguridad
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SistemaDeSeguridad));
            lblMacdonals = new Label();
            groupBoxLogin = new GroupBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            txtValidarCodigo = new TextBox();
            lblAcessoDenegado = new Label();
            btnRegistrate = new Button();
            btnLimpiar = new Button();
            btnOlvideContrasena = new Button();
            btnIngresar = new Button();
            txtContrasena = new TextBox();
            txtUsuario = new TextBox();
            label2 = new Label();
            lblUsuario = new Label();
            errorProvider1 = new ErrorProvider(components);
            groupBoxLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblMacdonals
            // 
            lblMacdonals.AutoSize = true;
            lblMacdonals.BackColor = Color.White;
            lblMacdonals.Font = new Font("Vivaldi", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblMacdonals.Location = new Point(422, 9);
            lblMacdonals.Name = "lblMacdonals";
            lblMacdonals.Size = new Size(278, 71);
            lblMacdonals.TabIndex = 0;
            lblMacdonals.Text = "Bienvenido";
            // 
            // groupBoxLogin
            // 
            groupBoxLogin.BackColor = Color.White;
            groupBoxLogin.Controls.Add(pictureBox1);
            groupBoxLogin.Controls.Add(label1);
            groupBoxLogin.Controls.Add(txtValidarCodigo);
            groupBoxLogin.Controls.Add(lblAcessoDenegado);
            groupBoxLogin.Controls.Add(btnRegistrate);
            groupBoxLogin.Controls.Add(btnLimpiar);
            groupBoxLogin.Controls.Add(btnOlvideContrasena);
            groupBoxLogin.Controls.Add(btnIngresar);
            groupBoxLogin.Controls.Add(txtContrasena);
            groupBoxLogin.Controls.Add(txtUsuario);
            groupBoxLogin.Controls.Add(label2);
            groupBoxLogin.Controls.Add(lblUsuario);
            groupBoxLogin.Cursor = Cursors.Hand;
            groupBoxLogin.Font = new Font("Sans Serif Collection", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBoxLogin.Location = new Point(58, 74);
            groupBoxLogin.Name = "groupBoxLogin";
            groupBoxLogin.Size = new Size(1014, 441);
            groupBoxLogin.TabIndex = 1;
            groupBoxLogin.TabStop = false;
            groupBoxLogin.Text = "Login";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(785, 67);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(148, 129);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sans Serif Collection", 10.1999989F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(769, 240);
            label1.Name = "label1";
            label1.Size = new Size(203, 58);
            label1.TabIndex = 11;
            label1.Text = "Codigo de seguridad";
            label1.Click += label1_Click;
            // 
            // txtValidarCodigo
            // 
            txtValidarCodigo.Font = new Font("Agency FB", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtValidarCodigo.Location = new Point(769, 202);
            txtValidarCodigo.Name = "txtValidarCodigo";
            txtValidarCodigo.PasswordChar = '*';
            txtValidarCodigo.Size = new Size(187, 35);
            txtValidarCodigo.TabIndex = 10;
            // 
            // lblAcessoDenegado
            // 
            lblAcessoDenegado.AutoSize = true;
            lblAcessoDenegado.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblAcessoDenegado.ForeColor = Color.Red;
            lblAcessoDenegado.Location = new Point(453, 240);
            lblAcessoDenegado.Name = "lblAcessoDenegado";
            lblAcessoDenegado.Size = new Size(15, 23);
            lblAcessoDenegado.TabIndex = 8;
            lblAcessoDenegado.Text = ".";
            // 
            // btnRegistrate
            // 
            btnRegistrate.BackColor = Color.LemonChiffon;
            btnRegistrate.Location = new Point(808, 361);
            btnRegistrate.Name = "btnRegistrate";
            btnRegistrate.Size = new Size(177, 60);
            btnRegistrate.TabIndex = 7;
            btnRegistrate.Text = "Registrate";
            btnRegistrate.UseVisualStyleBackColor = false;
            btnRegistrate.Click += btnRegistrate_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.LemonChiffon;
            btnLimpiar.Location = new Point(349, 286);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(146, 60);
            btnLimpiar.TabIndex = 6;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnOlvideContrasena
            // 
            btnOlvideContrasena.BackColor = Color.LemonChiffon;
            btnOlvideContrasena.Location = new Point(27, 361);
            btnOlvideContrasena.Name = "btnOlvideContrasena";
            btnOlvideContrasena.Size = new Size(270, 60);
            btnOlvideContrasena.TabIndex = 5;
            btnOlvideContrasena.Text = " Olvide Contraseña";
            btnOlvideContrasena.UseVisualStyleBackColor = false;
            btnOlvideContrasena.Click += btnOlvideContrasena_Click;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.LemonChiffon;
            btnIngresar.Location = new Point(513, 286);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(140, 60);
            btnIngresar.TabIndex = 4;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // txtContrasena
            // 
            txtContrasena.Font = new Font("Segoe UI Light", 13.8F);
            txtContrasena.Location = new Point(207, 176);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PasswordChar = '*';
            txtContrasena.Size = new Size(416, 38);
            txtContrasena.TabIndex = 3;
            // 
            // txtUsuario
            // 
            txtUsuario.Font = new Font("Segoe UI Light", 13.8F);
            txtUsuario.Location = new Point(207, 112);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(416, 38);
            txtUsuario.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 166);
            label2.Name = "label2";
            label2.Size = new Size(174, 78);
            label2.TabIndex = 1;
            label2.Text = "Contraseña:";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(70, 102);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(131, 78);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario:";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // SistemaDeSeguridad
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1110, 569);
            Controls.Add(groupBoxLogin);
            Controls.Add(lblMacdonals);
            ForeColor = Color.Black;
            Name = "SistemaDeSeguridad";
            Text = "Sistema De Seguridad";
            Load += SistemaDeSeguridad_Load;
            groupBoxLogin.ResumeLayout(false);
            groupBoxLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMacdonals;
        private GroupBox groupBoxLogin;
        private TextBox txtUsuario;
        private Label label2;
        private Label lblUsuario;
        private TextBox txtContrasena;
        private Button btnLimpiar;
        private Button btnOlvideContrasena;
        private Button btnIngresar;
        private Button btnRegistrate;
        private Label lblAcessoDenegado;
        private TextBox txtValidarCodigo;
        private Label label1;
        private ErrorProvider errorProvider1;
        private PictureBox pictureBox1;
    }
}
