using ReservacionesApp.Infrastructure.Repositories;
using ReservacionesApp.Messages;

namespace ReservacionesApp.Forms
{
    public partial class CrearSalaForm : Form
    {
        private bool _esEditar = false;
        private int? _salaId;
        private SalaRepository salaRepository;
        public CrearSalaForm(bool esEditar, int? salaId)
        {
            InitializeComponent();

            _esEditar = esEditar;
            _salaId = salaId;

            
            salaRepository = new SalaRepository();
            dtpHoraInicio.Format = DateTimePickerFormat.Time;
            dtpHoraInicio.CustomFormat = "HH:mm";
            dtpHoraInicio.ShowUpDown = true;
        }

        private async Task LlenarObjetos()
        {
            if (_salaId == null)
            {
                return;
            }

            var sala = await salaRepository.ObtenerSala(_salaId ?? 0);
            if (sala == null)
            {
                return;
            }

            txtNombre.Text = sala.Nombre;
            nmrCapacidad.Value = sala.Capacidad;
            txtUbicacion.Text = sala.Ubicacion;
            dtpHoraInicio.Value = DateTime.Today.Add(sala.HoraInicio);
            dtpHoraFin.Value = DateTime.Today.Add(sala.HoraFin);
        }

        private async void CrearSalaForm_Load(object sender, EventArgs e)
        {
            await LlenarObjetos();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (!_esEditar)
            {
                await CrearSala();
                return;
            }

            await EditarSala();
        }

        private async Task EditarSala()
        {
            try
            {
                if (_salaId == null)
                {
                    return;
                }

                bool existeReservacion = await salaRepository.BuscarSalaReservada
                    (Convert.ToInt32(_salaId));

                if (existeReservacion)
                {
                    MessageBox.Show(SalaMessages.MS010);
                    return;
                }

                string nombre = txtNombre.Text;
                //bool existe = await salaRepository.BuscarSala(nombre);
                //if (existe)
                //{
                //    MessageBox.Show(SalaMessages.MS003);
                //    return;
                //}

                var capacidad = Convert.ToInt32(nmrCapacidad.Value);
                if (capacidad <= 0)
                {
                    MessageBox.Show(SalaMessages.MS002);
                    return;
                }

                var horaInicio = dtpHoraInicio.Value.TimeOfDay;
                var horaFin = dtpHoraFin.Value.TimeOfDay;

                Domain.Entities.Sala sala = new()
                {
                    Id = _salaId ?? 0,
                    Nombre = nombre,
                    Capacidad = capacidad,
                    Ubicacion = txtUbicacion.Text,
                    Activa = true,
                    HoraInicio = horaInicio,
                    HoraFin = horaFin,
                };

                await salaRepository.ActualizarSala(sala);
                MessageBox.Show(SalaMessages.MS011);
                this.Close();
            }
            catch (Exception)
            {
                MessageBox.Show(SalaMessages.MS009);
            }
        }


        private async Task CrearSala()
        {
            try
            {
                string nombre = txtNombre.Text;
                bool existe = await salaRepository.BuscarSala(nombre);
                if (existe)
                {
                    MessageBox.Show(SalaMessages.MS003);
                    return;
                }

                var capacidad = Convert.ToInt32(nmrCapacidad.Value);
                if (capacidad <= 0)
                {
                    MessageBox.Show(SalaMessages.MS002);
                    return;
                }

                var horaInicio = dtpHoraInicio.Value.TimeOfDay;
                var horaFin = dtpHoraFin.Value.TimeOfDay;


                if (horaFin <= horaInicio)
                {
                    MessageBox.Show(SalaMessages.MS012);
                    return;
                }

                Domain.Entities.Sala sala = new()
                {
                    Nombre = nombre,
                    Capacidad = capacidad,
                    Ubicacion = txtUbicacion.Text,
                    Activa = true,
                    HoraInicio = horaInicio,
                    HoraFin = horaFin,
                };

                await salaRepository.CrearSala(sala);
                MessageBox.Show(SalaMessages.MS004);
                this.Close();
            }
            catch (Exception)
            {
                MessageBox.Show(SalaMessages.MS001);
            }
        }
    }
}
