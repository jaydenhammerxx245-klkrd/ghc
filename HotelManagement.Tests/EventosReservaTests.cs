using HotelManagement.BL.Eventos;
using HotelManagement.BL.Services;
using HotelManagement.Entities;
using HotelManagement.Entities.Eventos;
using HotelManagement.Tests.Fakes;

namespace HotelManagement.Tests
{
    /// <summary>
    /// Pruebas de los eventos de dominio del flujo de reservas.
    /// Igual que las reglas, se verifican sin base de datos: solo con un publicador falso.
    /// </summary>
    public class EventosReservaTests
    {
        private readonly ClienteRepositorioFalso _clientes = new();
        private readonly HabitacionRepositorioFalso _habitaciones = new();
        private readonly ReservaRepositorioFalso _reservas = new();
        private readonly PublicadorEventosFalso _eventos = new();
        private readonly ReservaBL _servicio;

        public EventosReservaTests()
        {
            _clientes.AgregarAsync(new Cliente { Nombre = "Luis", Apellido = "Paz" }).Wait();                            // Id 1
            _habitaciones.AgregarAsync(new Habitacion { Numero = "101", PrecioNoche = 80m, Disponible = true }).Wait(); // Id 1
            _servicio = new ReservaBL(_reservas, _habitaciones, _clientes, _eventos);
        }

        private static Reserva NuevaReserva(string entrada = "2026-12-01", string salida = "2026-12-04") => new()
        {
            IdCliente = 1,
            IdHabitacion = 1,
            FechaEntrada = DateTime.Parse(entrada),
            FechaSalida = DateTime.Parse(salida),
        };

        [Fact]
        public async Task CrearReservaValida_PublicaReservaCreada()
        {
            var reserva = NuevaReserva();

            await _servicio.CrearAsync(reserva);

            var evento = Assert.IsType<ReservaCreada>(Assert.Single(_eventos.Publicados));
            Assert.Equal(reserva.IdReserva, evento.IdReserva);
            Assert.Equal(1, evento.IdCliente);
            Assert.Equal(1, evento.IdHabitacion);
            Assert.Equal(3, evento.Noches);
            Assert.Equal(240m, evento.Total);
            Assert.NotEqual(default, evento.OcurridoEn);
        }

        [Fact]
        public async Task ReservaRechazada_NoPublicaNingunEvento()
        {
            var reserva = NuevaReserva(entrada: "2026-12-05", salida: "2026-12-01");

            await Assert.ThrowsAsync<ReglaNegocioException>(() => _servicio.CrearAsync(reserva));

            Assert.Empty(_eventos.Publicados);
        }

        [Fact]
        public async Task ActualizarReserva_PublicaReservaModificada()
        {
            var reserva = NuevaReserva();
            await _servicio.CrearAsync(reserva);
            _eventos.Publicados.Clear();

            reserva.FechaSalida = DateTime.Parse("2026-12-05");
            var actualizada = await _servicio.ActualizarAsync(reserva);

            Assert.True(actualizada);
            var evento = Assert.IsType<ReservaModificada>(Assert.Single(_eventos.Publicados));
            Assert.Equal(4, evento.Noches);
            Assert.Equal(320m, evento.Total); // 4 noches × 80
        }

        [Fact]
        public async Task EliminarReserva_PublicaReservaCancelada()
        {
            var reserva = NuevaReserva();
            await _servicio.CrearAsync(reserva);
            _eventos.Publicados.Clear();

            var eliminada = await _servicio.EliminarAsync(reserva.IdReserva);

            Assert.True(eliminada);
            var evento = Assert.IsType<ReservaCancelada>(Assert.Single(_eventos.Publicados));
            Assert.Equal(reserva.IdReserva, evento.IdReserva);
            Assert.Equal(1, evento.IdCliente);
            Assert.Equal(1, evento.IdHabitacion);
        }

        [Fact]
        public async Task EliminarReservaInexistente_NoPublicaNingunEvento()
        {
            var eliminada = await _servicio.EliminarAsync(999);

            Assert.False(eliminada);
            Assert.Empty(_eventos.Publicados);
        }

        private sealed class PublicadorEventosFalso : IPublicadorEventosDominio
        {
            public List<IEventoDominio> Publicados { get; } = [];

            public Task PublicarAsync(IEventoDominio evento, CancellationToken cancelacion = default)
            {
                Publicados.Add(evento);
                return Task.CompletedTask;
            }
        }
    }
}
