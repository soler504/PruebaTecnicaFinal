namespace ReservacionesApp.Domain.Dtos
{
    public class Sala
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = null!;

        public int Capacidad { get; set; }

        public string Ubicacion { get; set; } = null!;

        public bool Activa { get; set; }

        public string HoraInicio { get; set; } = null!;

        public string HoraFin { get; set; } = null!;
    }
}
