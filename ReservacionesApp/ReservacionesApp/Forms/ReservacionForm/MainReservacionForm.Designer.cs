namespace ReservacionesApp.Forms.ReservacionForm
{
    partial class MainReservacionForm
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
            btnBuscar = new Button();
            label4 = new Label();
            dateTimePicker2 = new DateTimePicker();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            cmbSala = new ComboBox();
            dgvReservacion = new DataGridView();
            btnCrear = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReservacion).BeginInit();
            SuspendLayout();
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(478, 33);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 43;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(364, 13);
            label4.Name = "label4";
            label4.Size = new Size(71, 15);
            label4.TabIndex = 42;
            label4.Text = "Fecha Hasta";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(364, 31);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(108, 23);
            dateTimePicker2.TabIndex = 41;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(245, 13);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 40;
            label1.Text = "Fecha Desde";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(245, 31);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(108, 23);
            dateTimePicker1.TabIndex = 39;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(139, 31);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 38;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(139, 13);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 37;
            label3.Text = "Organizador";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 13);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 36;
            label2.Text = "Sala";
            // 
            // cmbSala
            // 
            cmbSala.FormattingEnabled = true;
            cmbSala.Location = new Point(12, 31);
            cmbSala.Name = "cmbSala";
            cmbSala.Size = new Size(121, 23);
            cmbSala.TabIndex = 35;
            // 
            // dgvReservacion
            // 
            dgvReservacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservacion.Location = new Point(10, 140);
            dgvReservacion.Name = "dgvReservacion";
            dgvReservacion.Size = new Size(543, 237);
            dgvReservacion.TabIndex = 34;
            dgvReservacion.CellContentClick += dgvReservacion_CellContentClick;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(478, 102);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(75, 23);
            btnCrear.TabIndex = 44;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // button1
            // 
            button1.Location = new Point(397, 102);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 45;
            button1.Text = "Cancelar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // MainReservacionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(btnCrear);
            Controls.Add(btnBuscar);
            Controls.Add(label4);
            Controls.Add(dateTimePicker2);
            Controls.Add(label1);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbSala);
            Controls.Add(dgvReservacion);
            Name = "MainReservacionForm";
            Text = "MainReservacionForm";
            Load += MainReservacionForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReservacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBuscar;
        private Label label4;
        private DateTimePicker dateTimePicker2;
        private Label label1;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private ComboBox cmbSala;
        private DataGridView dgvReservacion;
        private Button btnCrear;
        private Button button1;
    }
}