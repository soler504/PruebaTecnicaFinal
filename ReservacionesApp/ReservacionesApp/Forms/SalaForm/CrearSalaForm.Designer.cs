namespace ReservacionesApp.Forms
{
    partial class CrearSalaForm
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
            label3 = new Label();
            txtUbicacion = new TextBox();
            nmrCapacidad = new NumericUpDown();
            label4 = new Label();
            button1 = new Button();
            txtNombre = new TextBox();
            label5 = new Label();
            label6 = new Label();
            dtpHoraInicio = new DateTimePicker();
            dtpHoraFin = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)nmrCapacidad).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 16);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 3;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(226, 16);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 5;
            label2.Text = "Capacidad";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(364, 16);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 7;
            label3.Text = "Ubicación";
            // 
            // txtUbicacion
            // 
            txtUbicacion.Location = new Point(364, 36);
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(175, 23);
            txtUbicacion.TabIndex = 6;
            // 
            // nmrCapacidad
            // 
            nmrCapacidad.Location = new Point(226, 37);
            nmrCapacidad.Name = "nmrCapacidad";
            nmrCapacidad.Size = new Size(120, 23);
            nmrCapacidad.TabIndex = 8;
            nmrCapacidad.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 97);
            label4.Name = "label4";
            label4.Size = new Size(152, 15);
            label4.TabIndex = 9;
            label4.Text = "Rango de horas disponibles";
            // 
            // button1
            // 
            button1.Location = new Point(229, 202);
            button1.Name = "button1";
            button1.Size = new Size(117, 48);
            button1.TabIndex = 10;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(28, 37);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(175, 23);
            txtNombre.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(28, 127);
            label5.Name = "label5";
            label5.Size = new Size(65, 15);
            label5.TabIndex = 14;
            label5.Text = "Hora Inicio";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(173, 127);
            label6.Name = "label6";
            label6.Size = new Size(52, 15);
            label6.TabIndex = 15;
            label6.Text = "Hora Fin";
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.Format = DateTimePickerFormat.Time;
            dtpHoraInicio.Location = new Point(28, 157);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.Size = new Size(119, 23);
            dtpHoraInicio.TabIndex = 16;
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.Format = DateTimePickerFormat.Time;
            dtpHoraFin.Location = new Point(173, 157);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.Size = new Size(119, 23);
            dtpHoraFin.TabIndex = 17;
            // 
            // CrearSalaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(564, 278);
            Controls.Add(dtpHoraFin);
            Controls.Add(dtpHoraInicio);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtNombre);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(nmrCapacidad);
            Controls.Add(label3);
            Controls.Add(txtUbicacion);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CrearSalaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CrearSalaForm";
            Load += CrearSalaForm_Load;
            ((System.ComponentModel.ISupportInitialize)nmrCapacidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNombre;
        private Label label2;
        private Label label3;
        private TextBox txtUbicacion;
        private NumericUpDown nmrCapacidad;
        private Label label4;
        private Button button1;
        private Label label5;
        private Label label6;
        private DateTimePicker dtpHoraInicio;
        private DateTimePicker dtpHoraFin;
    }
}