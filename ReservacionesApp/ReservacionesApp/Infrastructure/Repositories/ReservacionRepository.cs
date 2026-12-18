using Microsoft.EntityFrameworkCore;
using ReservacionesApp.Domain.Entities;

namespace ReservacionesApp.Infrastructure.Repositories
{
    public class ReservacionRepository
    {
        public async Task<bool> ActualizarEstado(int reservacionId)
        {
            try
            {
                using var context = new ReservacionesDBContext();

                int filas = await context.Reservacions
                    .Where(x => x.Id == reservacionId)
                    .ExecuteUpdateAsync(setters =>
                        setters.SetProperty(x => x.EstadoId, 2));

                return filas > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> ExisteTraslape(int salaId, DateTime fecha,
            TimeSpan horaInicio, TimeSpan horaFin)
        {
            using var context = new ReservacionesDBContext();

            return await context.Reservacions
                .AsNoTracking()
                .AnyAsync(x =>
                    x.SalaId == salaId &&
                    x.Fecha == fecha.Date &&
                    horaInicio < x.HoraFin &&
                    horaFin > x.HoraInicio);
        }

        public async Task<bool> CrearReservacion(Reservacion reservacion,
            List<string> asistentes)
        {
            using var context = new ReservacionesDBContext();
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                await context.Reservacions.AddAsync(reservacion);
                await context.SaveChangesAsync();

                List<ReservacionDetalle> detalles = [];
                asistentes.ForEach(x =>
                {
                    detalles.Add(new ReservacionDetalle()
                    {
                        NombreAsistente = x,
                        ReservacionId = reservacion.Id
                    });
                });

                await context.ReservacionDetalles.AddRangeAsync(detalles);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                _ = ex;
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<List<Reservacion>> ObtenerReservaciones()
        {
            try
            {
                using var context = new ReservacionesDBContext();
                var reservaciones = await context.Reservacions.AsNoTracking().ToListAsync();
                return reservaciones;
            }
            catch (Exception)
            {
                return [];
            }
        }
    }
}
