namespace HotelManagement.Entities.Eventos
{
    /// <summary>
    /// Hecho relevante ocurrido en el dominio. Es inmutable y no depende de la
    /// persistencia, de la API ni de Entity Framework: se puede probar en memoria.
    /// </summary>
    public interface IEventoDominio
    {
        DateTime OcurridoEn { get; }
    }

    /// <summary>Base de los eventos de dominio: registra el momento en que ocurrieron (UTC).</summary>
    public abstract record EventoDominio : IEventoDominio
    {
        public DateTime OcurridoEn { get; init; } = DateTime.UtcNow;
    }

    /// <summary>Se registró una reserva y el sistema calculó su total.</summary>
    public sealed record ReservaCreada(
        int IdReserva,
        int IdCliente,
        int IdHabitacion,
        DateTime FechaEntrada,
        DateTime FechaSalida,
        int Noches,
        decimal Total) : EventoDominio;

    /// <summary>Se modificó una reserva existente y se recalculó su total.</summary>
    public sealed record ReservaModificada(
        int IdReserva,
        int IdCliente,
        int IdHabitacion,
        DateTime FechaEntrada,
        DateTime FechaSalida,
        int Noches,
        decimal Total) : EventoDominio;

    /// <summary>Se eliminó una reserva.</summary>
    public sealed record ReservaCancelada(
        int IdReserva,
        int IdCliente,
        int IdHabitacion) : EventoDominio;

    /// <summary>
    /// Traduce una reserva ya validada y guardada al evento de dominio correspondiente.
    /// Así el servicio de aplicación no repite la lista de datos del evento.
    /// </summary>
    public static class EventosDeReserva
    {
        public static ReservaCreada Creada(Reserva reserva) => new(
            reserva.IdReserva,
            reserva.IdCliente,
            reserva.IdHabitacion,
            reserva.FechaEntrada,
            reserva.FechaSalida,
            reserva.Noches,
            reserva.Total);

        public static ReservaModificada Modificada(Reserva reserva) => new(
            reserva.IdReserva,
            reserva.IdCliente,
            reserva.IdHabitacion,
            reserva.FechaEntrada,
            reserva.FechaSalida,
            reserva.Noches,
            reserva.Total);

        public static ReservaCancelada Cancelada(Reserva reserva) => new(
            reserva.IdReserva,
            reserva.IdCliente,
            reserva.IdHabitacion);
    }
}
