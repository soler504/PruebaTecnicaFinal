using ReservacionesApp.Domain.Entities;
using ReservacionesApp.Infrastructure.Repositories;
using ReservacionesApp.Messages;
using System.ComponentModel;

namespace ReservacionesApp.Forms.ReservacionForm
{
    public partial class CrearReservacionForm : Form
    {
        private BindingList<string> asistentes = [];
        private SalaRepository salaRepository;
        private ReservacionRepository reservacionRepository;
        public CrearReservacionForm()
        {
            InitializeComponent();
            salaRepository = new SalaRepository();
            reservacionRepository = new ReservacionRepository();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            await CrearReservacion();
        }

        private async Task CrearReservacion()
        {
            try
            {
                int salaId = Convert.ToInt32(cmbSala.SelectedValue);
                string organizador = txtOrganizador.Text;
                string titulo = txtTitulo.Text;

                if (string.IsNullOrWhiteSpace(organizador) || salaId <= 0 ||
                    string.IsNullOrWhiteSpace(titulo))
                {
                    MessageBox.Show(ReservacionMessages.MS002);
                    return;
                }

                DateTime fecha = dtpFecha.Value.Date;
                if (fecha <= DateTime.Now.Date)
                {
                    MessageBox.Show(ReservacionMessages.MS003);
                    return;
                }

                var horaInicio = dtpHoraInicio.Value.TimeOfDay;
                var horaFin = dtpHoraFin.Value.TimeOfDay;

                if (horaFin <= horaInicio)
                {
                    MessageBox.Show(ReservacionMessages.MS004);
                    return;
                }

                if (asistentes.Count == 0)
                {
                    MessageBox.Show(ReservacionMessages.MS005);
                    return;
                }

                var diferencia = horaFin - horaInicio;

                TimeSpan tiempoMinimo = new TimeSpan(4, 15, 0);

                if (diferencia < tiempoMinimo)
                {
                    MessageBox.Show(ReservacionMessages.MS007);
                    return;
                }

                Reservacion reservacion = new()
                {
                    SalaId = salaId,
                    CorreoOrganizador = organizador,
                    Titulo = titulo,
                    Fecha = fecha,
                    HoraInicio = horaInicio,
                    HoraFin = horaFin,
                    EstadoId = 1
                };

                var sala = await salaRepository.ObtenerSala(salaId);
                if (sala is null)
                {
                    MessageBox.Show(ReservacionMessages.MS001);
                    return;
                }

                var totalAsistentes = asistentes.ToList().Count;

                if (totalAsistentes > sala.Capacidad)
                {
                    MessageBox.Show(ReservacionMessages.MS009);
                    return;
                }

                bool estaEnRango = horaInicio >= sala.HoraInicio
                && horaInicio <= sala.HoraFin;

                if (!estaEnRango)
                {
                    MessageBox.Show(ReservacionMessages.MS0010);
                    return;
                }

                bool estaEnRango2 = horaFin >= sala.HoraInicio && horaFin <= sala.HoraFin;

                if (!estaEnRango2)
                {
                    MessageBox.Show(ReservacionMessages.MS0011);
                    return;
                }

                bool existeTraslape = await reservacionRepository.ExisteTraslape(salaId,
                    fecha, horaInicio, horaFin);

                if (existeTraslape)
                {
                    MessageBox.Show(ReservacionMessages.MS0012);
                    return;
                }

                bool seCreo = await reservacionRepository.CrearReservacion(reservacion,
                    asistentes.ToList());

                if (!seCreo)
                {
                    MessageBox.Show(ReservacionMessages.MS001);
                    return;
                }

                MessageBox.Show(ReservacionMessages.MS008);
            }
            catch (Exception ex)
            {
                _ = ex;
                MessageBox.Show(ReservacionMessages.MS001);
            }
        }

        private async Task LlenarComboBoxSala()
        {
            var salas = await salaRepository.ObtenerSalasActivas();
            cmbSala.DataSource = salas;
            cmbSala.DisplayMember = "Nombre";
            cmbSala.ValueMember = "Id";
        }

        private async void CrearReservacionForm_Load(object sender, EventArgs e)
        {
            await LlenarComboBoxSala();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAsistente.Text))
            {
                return;
            }
            asistentes.Add(txtAsistente.Text);
            lstBoxAsistente.DataSource = asistentes;
        }

        private void EliminarAsistente()
        {
            if (lstBoxAsistente.SelectedIndex != -1)
            {
                asistentes.RemoveAt(lstBoxAsistente.SelectedIndex);
            }
            else
            {
                MessageBox.Show(ReservacionMessages.MS0015);
            }
        }

        private void lstBoxAsistente_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
