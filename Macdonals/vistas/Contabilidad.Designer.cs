namespace Macdonals.vistas
{
    partial class Contabilidad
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Contabilidad));
            label1 = new Label();
            label5 = new Label();
            label4 = new Label();
            lblCantidad = new Label();
            pictureReporteTicket = new PictureBox();
            txtIdTicket = new TextBox();
            label7 = new Label();
            lblTotal = new Label();
            btnSalir = new Button();
            pictureReporteVentas = new PictureBox();
            label3 = new Label();
            dtpInicio = new DateTimePicker();
            dtpFin = new DateTimePicker();
            label2 = new Label();
            btnConsultar = new Button();
            lvVentas = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            lblFecha = new Label();
            groupBoxVentas = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureReporteTicket).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureReporteVentas).BeginInit();
            groupBoxVentas.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Vivaldi", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(167, 37);
            label1.Name = "label1";
            label1.Size = new Size(289, 71);
            label1.TabIndex = 0;
            label1.Text = "Contabilidad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1216, 574);
            label5.Name = "label5";
            label5.Size = new Size(111, 50);
            label5.TabIndex = 26;
            label5.Text = "Total:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 574);
            label4.Name = "label4";
            label4.Size = new Size(177, 50);
            label4.TabIndex = 25;
            label4.Text = "Cantidad:";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(203, 574);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(219, 50);
            lblCantidad.TabIndex = 24;
            lblCantidad.Text = "lblCantidad ";
            // 
            // pictureReporteTicket
            // 
            pictureReporteTicket.Image = (Image)resources.GetObject("pictureReporteTicket.Image");
            pictureReporteTicket.Location = new Point(386, 663);
            pictureReporteTicket.Name = "pictureReporteTicket";
            pictureReporteTicket.Size = new Size(82, 82);
            pictureReporteTicket.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureReporteTicket.TabIndex = 23;
            pictureReporteTicket.TabStop = false;
            pictureReporteTicket.Click += pictureReporteTicket_Click;
            // 
            // txtIdTicket
            // 
            txtIdTicket.Location = new Point(165, 679);
            txtIdTicket.Name = "txtIdTicket";
            txtIdTicket.Size = new Size(197, 57);
            txtIdTicket.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 686);
            label7.Name = "label7";
            label7.Size = new Size(153, 50);
            label7.TabIndex = 21;
            label7.Text = "TicketId:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(1319, 574);
            lblTotal.Name = "lblTotal";
            lblTotal.RightToLeft = RightToLeft.No;
            lblTotal.Size = new Size(143, 50);
            lblTotal.TabIndex = 18;
            lblTotal.Text = "lblTotal";
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.LemonChiffon;
            btnSalir.Location = new Point(20, 825);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(212, 67);
            btnSalir.TabIndex = 17;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // pictureReporteVentas
            // 
            pictureReporteVentas.Image = (Image)resources.GetObject("pictureReporteVentas.Image");
            pictureReporteVentas.Location = new Point(1227, 790);
            pictureReporteVentas.Name = "pictureReporteVentas";
            pictureReporteVentas.Size = new Size(79, 72);
            pictureReporteVentas.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureReporteVentas.TabIndex = 16;
            pictureReporteVentas.TabStop = false;
            pictureReporteVentas.Click += pictureReporteVentas_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(675, 727);
            label3.Name = "label3";
            label3.Size = new Size(223, 50);
            label3.TabIndex = 7;
            label3.Text = "Fecha de fin:";
            // 
            // dtpInicio
            // 
            dtpInicio.Location = new Point(925, 642);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(639, 57);
            dtpInicio.TabIndex = 6;
            // 
            // dtpFin
            // 
            dtpFin.Location = new Point(925, 722);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(639, 57);
            dtpFin.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(630, 647);
            label2.Name = "label2";
            label2.Size = new Size(268, 50);
            label2.TabIndex = 4;
            label2.Text = "Fecha de inicio:";
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.LemonChiffon;
            btnConsultar.Location = new Point(1340, 790);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(224, 67);
            btnConsultar.TabIndex = 2;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // lvVentas
            // 
            lvVentas.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            lvVentas.GridLines = true;
            lvVentas.Location = new Point(20, 69);
            lvVentas.Name = "lvVentas";
            lvVentas.Size = new Size(1604, 502);
            lvVentas.TabIndex = 1;
            lvVentas.UseCompatibleStateImageBehavior = false;
            lvVentas.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "IdTicket";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Fecha";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Descuento";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Recargo";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Total";
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "Medio de pago";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Vivaldi", 36F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFecha.ForeColor = Color.White;
            lblFecha.Location = new Point(1437, 49);
            lblFecha.Name = "lblFecha";
            lblFecha.RightToLeft = RightToLeft.No;
            lblFecha.Size = new Size(220, 71);
            lblFecha.TabIndex = 2;
            lblFecha.Text = "lblFecha";
            // 
            // groupBoxVentas
            // 
            groupBoxVentas.Controls.Add(btnConsultar);
            groupBoxVentas.Controls.Add(pictureReporteVentas);
            groupBoxVentas.Controls.Add(btnSalir);
            groupBoxVentas.Controls.Add(label3);
            groupBoxVentas.Controls.Add(lvVentas);
            groupBoxVentas.Controls.Add(pictureReporteTicket);
            groupBoxVentas.Controls.Add(dtpFin);
            groupBoxVentas.Controls.Add(dtpInicio);
            groupBoxVentas.Controls.Add(label2);
            groupBoxVentas.Controls.Add(label4);
            groupBoxVentas.Controls.Add(txtIdTicket);
            groupBoxVentas.Controls.Add(label5);
            groupBoxVentas.Controls.Add(label7);
            groupBoxVentas.Controls.Add(lblTotal);
            groupBoxVentas.Controls.Add(lblCantidad);
            groupBoxVentas.Font = new Font("Segoe UI", 22.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBoxVentas.Location = new Point(161, 132);
            groupBoxVentas.Name = "groupBoxVentas";
            groupBoxVentas.Size = new Size(1630, 898);
            groupBoxVentas.TabIndex = 3;
            groupBoxVentas.TabStop = false;
            groupBoxVentas.Text = "Ventas";
            // 
            // Contabilidad
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1902, 1153);
            Controls.Add(groupBoxVentas);
            Controls.Add(lblFecha);
            Controls.Add(label1);
            Name = "Contabilidad";
            Text = "Contabilidad";
            Load += Contabilidad_Load;
            ((System.ComponentModel.ISupportInitialize)pictureReporteTicket).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureReporteVentas).EndInit();
            groupBoxVentas.ResumeLayout(false);
            groupBoxVentas.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnConsultar;
        private ListView lvVentas;
        private Label label2;
        private Label label3;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFin;
        private PictureBox pictureReporteVentas;
        private Label lblTotal;
        private Button btnSalir;
        private PictureBox pictureReporteTicket;
        private TextBox txtIdTicket;
        private Label label7;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private Label lblCantidad;
        private Label label5;
        private Label label4;
        private Label lblFecha;
        private GroupBox groupBoxVentas;
    }
}