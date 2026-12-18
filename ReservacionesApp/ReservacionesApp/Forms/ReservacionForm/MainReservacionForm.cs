using ReservacionesApp.Infrastructure.Repositories;
using ReservacionesApp.Messages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ReservacionesApp.Forms.ReservacionForm
{
    public partial class MainReservacionForm : Form
    {
        private SalaRepository salaRepository;
        private ReservacionRepository reservacionRepository;
        public MainReservacionForm()
        {
            InitializeComponent();
            salaRepository = new SalaRepository();
            reservacionRepository = new ReservacionRepository();
        }

        private void dgvReservacion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async void MainReservacionForm_Load(object sender, EventArgs e)
        {
            await LlenarComboBoxSala();
            await LlenarDataGrid();
        }

        private async Task LlenarDataGrid()
        {
            dgvReservacion.DataSource = await reservacionRepository.ObtenerReservaciones();
        }

        private async Task LlenarComboBoxSala()
        {
            var salas = await salaRepository.ObtenerSalasActivas();
            cmbSala.DataSource = salas;
            cmbSala.DisplayMember = "Nombre";
            cmbSala.ValueMember = "Id";
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            CrearReservacionForm form = new CrearReservacionForm();
            form.ShowDialog();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReservacion.SelectedRows.Count > 0)
                {
                    int id = Convert.ToInt32(
                        dgvReservacion.SelectedRows[0].Cells["Id"].Value);

                    bool actualizado = await reservacionRepository.ActualizarEstado(id);

                    if (actualizado)
                    {
                        MessageBox.Show(ReservacionMessages.MS0013);

                        await LlenarDataGrid();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show(ReservacionMessages.MS0014);                
            }            
        }
    }
}
