using Microsoft.EntityFrameworkCore;
using ReservacionesApp.Domain.Entities;

namespace ReservacionesApp.Infrastructure.Repositories
{
    public class SalaRepository
    {
        public async Task<bool> BuscarSalaReservada(int id)
        {
            try
            {
                using var context = new ReservacionesDBContext();
                return await context.Reservacions.AsNoTracking()
                    .AnyAsync(x => x.SalaId == id);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<Sala?> ObtenerSala(int id)
        {
            try
            {
                using var context = new ReservacionesDBContext();
                return await context.Salas.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<bool> BuscarSala(string nombre)
        {
            try
            {
                using var context = new ReservacionesDBContext();
                return await context.Salas.AsNoTracking().AnyAsync(x => x.Nombre == nombre);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> ActualizarSala(Sala sala)
        {
            using var context = new ReservacionesDBContext();
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                
               var ass = await context.Salas.Where(x => x.Id == sala.Id).
                     ExecuteUpdateAsync(setters =>
                     {
                         setters.SetProperty(x => x.Nombre, sala.Nombre);
                         setters.SetProperty(x => x.Capacidad, sala.Capacidad);
                         setters.SetProperty(x => x.Ubicacion, sala.Ubicacion);
                         setters.SetProperty(x => x.HoraInicio, sala.HoraInicio);
                         setters.SetProperty(x => x.HoraFin, sala.HoraFin);
                     });

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;                
            }
        }

        public async Task<bool> EliminarSala(int id)
        {
            try
            {
                using var context = new ReservacionesDBContext();

                await context.Salas.Where(x => x.Id == id).ExecuteDeleteAsync();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> CrearSala(Sala sala)
        {
            using var context = new ReservacionesDBContext();
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                await context.Salas.AddAsync(sala);
                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<List<Sala>> ObtenerSalasActivas()
        {
            try
            {
                using var context = new ReservacionesDBContext();
                var salas = await context.Salas.AsNoTracking()
                    .Where(x => x.Activa)
                    .ToListAsync();
                return salas;
            }
            catch (Exception)
            {
                return [];
            }
        }

        public async Task<List<Sala>> ObtenerSalas()
        {
            try
            {
                using var context = new ReservacionesDBContext();
                var salas = await context.Salas.AsNoTracking().ToListAsync();
                return salas;
            }
            catch (Exception)
            {
                return [];
            }
        }
    }
}
