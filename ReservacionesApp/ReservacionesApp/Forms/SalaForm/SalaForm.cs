using ReservacionesApp.Infrastructure.Repositories;
using ReservacionesApp.Messages;

namespace ReservacionesApp.Forms
{
    public partial class SalaForm : Form
    {
        private SalaRepository salaRepository;
        public SalaForm()
        {
            InitializeComponent();
            salaRepository = new SalaRepository();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CrearSalaForm form = new(false, null);
            form.ShowDialog();
        }

        private async void SalaForm_Load(object sender, EventArgs e)
        {
            await ObtenerSalas();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            await ObtenerSalas();
        }

        private async Task ObtenerSalas()
        {
            dgvSala.DataSource = await salaRepository.ObtenerSalas();
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            await EliminarSala();
        }

        public async Task EliminarSala()
        {
            try
            {
                if (dgvSala.SelectedRows.Count == 0)
                {
                    MessageBox.Show(SalaMessages.MS006);
                    return;
                }

                var id = dgvSala.SelectedRows[0].Cells["id"].Value?.ToString();

                bool existeReservacion = await salaRepository.BuscarSalaReservada(Convert.ToInt32(id));
                if (existeReservacion)
                {
                    MessageBox.Show(SalaMessages.MS005);
                    return;
                }

                bool seElimino = await salaRepository.EliminarSala(Convert.ToInt32(id));
                if (!seElimino)
                {
                    MessageBox.Show(SalaMessages.MS007);
                    return;
                }

                MessageBox.Show(SalaMessages.MS008);
                await ObtenerSalas();
            }
            catch (Exception)
            {
                MessageBox.Show(SalaMessages.MS007);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            EditarSala();
        }

        private void EditarSala()
        {
            if (dgvSala.SelectedRows.Count == 0)
            {
                MessageBox.Show(SalaMessages.MS006);
                return;
            }

            CrearSalaForm form = new(true, Convert.ToInt32(dgvSala.SelectedRows[0].Cells["id"].Value));
            form.ShowDialog();
        }
    }
}
