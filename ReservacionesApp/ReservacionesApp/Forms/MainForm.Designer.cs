namespace ReservacionesApp
{
    partial class MainForm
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
            panel1 = new Panel();
            btnReservacion = new Button();
            btnSala = new Button();
            panel4 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            panelContainer = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.Controls.Add(btnReservacion);
            panel1.Controls.Add(btnSala);
            panel1.Controls.Add(panel4);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 542);
            panel1.TabIndex = 0;
            // 
            // btnReservacion
            // 
            btnReservacion.BackColor = Color.Transparent;
            btnReservacion.Dock = DockStyle.Top;
            btnReservacion.FlatStyle = FlatStyle.Flat;
            btnReservacion.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReservacion.ForeColor = SystemColors.ControlLightLight;
            btnReservacion.Location = new Point(0, 148);
            btnReservacion.Name = "btnReservacion";
            btnReservacion.Size = new Size(200, 48);
            btnReservacion.TabIndex = 2;
            btnReservacion.Text = "RESERVACION";
            btnReservacion.UseVisualStyleBackColor = false;
            btnReservacion.Click += btnReservacion_Click;
            // 
            // btnSala
            // 
            btnSala.BackColor = Color.Transparent;
            btnSala.Dock = DockStyle.Top;
            btnSala.FlatStyle = FlatStyle.Flat;
            btnSala.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSala.ForeColor = SystemColors.ControlLightLight;
            btnSala.Location = new Point(0, 100);
            btnSala.Name = "btnSala";
            btnSala.Size = new Size(200, 48);
            btnSala.TabIndex = 1;
            btnSala.Text = "SALA";
            btnSala.UseVisualStyleBackColor = false;
            btnSala.Click += btnSala_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.Maroon;
            panel4.Dock = DockStyle.Top;
            panel4.Location = new Point(0, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(200, 100);
            panel4.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkRed;
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(200, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(600, 100);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(73, 26);
            label1.Name = "label1";
            label1.Size = new Size(460, 50);
            label1.TabIndex = 0;
            label1.Text = "Control de Reservaciones";
            // 
            // panelContainer
            // 
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(200, 100);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(600, 442);
            panelContainer.TabIndex = 2;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 542);
            Controls.Add(panelContainer);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panelContainer;
        private Panel panel4;
        private Button btnSala;
        private Button btnReservacion;
        private Label label1;
    }
}
