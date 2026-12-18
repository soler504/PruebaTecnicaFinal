using ReservacionesApp.Forms;
using ReservacionesApp.Forms.ReservacionForm;

namespace ReservacionesApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void AbrirFormulario(Form form)
        {
            panelContainer.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            panelContainer.Controls.Add(form);

            form.Show();
        }

        private void btnReservacion_Click(object sender, EventArgs e)
        {
            MainReservacionForm reservacionForm = new MainReservacionForm();
            AbrirFormulario(reservacionForm);
        }

        private void btnSala_Click(object sender, EventArgs e)
        {
            SalaForm salaForm = new SalaForm();
            AbrirFormulario(salaForm);
        }
    }
}
