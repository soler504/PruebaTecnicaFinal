namespace ReservacionesApp.Forms.ReservacionForm
{
    partial class CrearReservacionForm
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
            dtpHoraFin = new DateTimePicker();
            dtpHoraInicio = new DateTimePicker();
            label6 = new Label();
            label5 = new Label();
            txtTitulo = new TextBox();
            label4 = new Label();
            txtOrganizador = new TextBox();
            label3 = new Label();
            label2 = new Label();
            cmbSala = new ComboBox();
            label1 = new Label();
            label7 = new Label();
            dtpFecha = new DateTimePicker();
            btnGuardar = new Button();
            label8 = new Label();
            lstBoxAsistente = new ListBox();
            txtAsistente = new TextBox();
            btnAgregar = new Button();
            SuspendLayout();
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.Format = DateTimePickerFormat.Time;
            dtpHoraFin.Location = new Point(157, 158);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.Size = new Size(119, 23);
            dtpHoraFin.TabIndex = 32;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.Format = DateTimePickerFormat.Time;
            dtpHoraInicio.Location = new Point(12, 158);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.Size = new Size(119, 23);
            dtpHoraInicio.TabIndex = 31;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(157, 128);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 30;
            label6.Text = "Hora Fin";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 128);
            label5.Name = "label5";
            label5.Size = new Size(65, 15);
            label5.TabIndex = 29;
            label5.Text = "Hora Inicio";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(304, 70);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(100, 23);
            txtTitulo.TabIndex = 28;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(304, 53);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 27;
            label4.Text = "Título";
            // 
            // txtOrganizador
            // 
            txtOrganizador.Location = new Point(162, 68);
            txtOrganizador.Name = "txtOrganizador";
            txtOrganizador.Size = new Size(100, 23);
            txtOrganizador.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(158, 53);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 25;
            label3.Text = "Organizador";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 52);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 24;
            label2.Text = "Sala";
            // 
            // cmbSala
            // 
            cmbSala.FormattingEnabled = true;
            cmbSala.Location = new Point(12, 70);
            cmbSala.Name = "cmbSala";
            cmbSala.Size = new Size(121, 23);
            cmbSala.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(172, 25);
            label1.TabIndex = 22;
            label1.Text = "Crear Reservación";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(304, 128);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 33;
            label7.Text = "Fecha";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(304, 158);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(120, 23);
            dtpFecha.TabIndex = 34;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(201, 397);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 35;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 216);
            label8.Name = "label8";
            label8.Size = new Size(60, 15);
            label8.TabIndex = 36;
            label8.Text = "Asistentes";
            // 
            // lstBoxAsistente
            // 
            lstBoxAsistente.FormattingEnabled = true;
            lstBoxAsistente.Location = new Point(11, 274);
            lstBoxAsistente.Name = "lstBoxAsistente";
            lstBoxAsistente.Size = new Size(120, 94);
            lstBoxAsistente.TabIndex = 37;
            lstBoxAsistente.SelectedIndexChanged += lstBoxAsistente_SelectedIndexChanged;
            // 
            // txtAsistente
            // 
            txtAsistente.Location = new Point(12, 234);
            txtAsistente.Name = "txtAsistente";
            txtAsistente.Size = new Size(100, 23);
            txtAsistente.TabIndex = 38;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(134, 233);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(75, 23);
            btnAgregar.TabIndex = 39;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // CrearReservacionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(496, 421);
            Controls.Add(btnAgregar);
            Controls.Add(txtAsistente);
            Controls.Add(lstBoxAsistente);
            Controls.Add(label8);
            Controls.Add(btnGuardar);
            Controls.Add(dtpFecha);
            Controls.Add(label7);
            Controls.Add(dtpHoraFin);
            Controls.Add(dtpHoraInicio);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtTitulo);
            Controls.Add(label4);
            Controls.Add(txtOrganizador);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbSala);
            Controls.Add(label1);
            Name = "CrearReservacionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CrearReservacionForm";
            Load += CrearReservacionForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpHoraFin;
        private DateTimePicker dtpHoraInicio;
        private Label label6;
        private Label label5;
        private TextBox txtTitulo;
        private Label label4;
        private TextBox txtOrganizador;
        private Label label3;
        private Label label2;
        private ComboBox cmbSala;
        private Label label1;
        private Label label7;
        private DateTimePicker dtpFecha;
        private Button btnGuardar;
        private Label label8;
        private ListBox lstBoxAsistente;
        private TextBox txtAsistente;
        private Button btnAgregar;
    }
}