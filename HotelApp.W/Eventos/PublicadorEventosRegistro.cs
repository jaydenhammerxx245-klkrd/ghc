using HotelManagement.BL.Eventos;
using HotelManagement.Entities.Eventos;

namespace HotelApp.W.Eventos
{
    /// <summary>
    /// Adaptador concreto del puerto <see cref="IPublicadorEventosDominio"/>: escribe
    /// cada evento de dominio en el registro de la aplicación. Vive en la raíz de
    /// composición porque es infraestructura, no negocio.
    /// </summary>
    public sealed class PublicadorEventosRegistro : IPublicadorEventosDominio
    {
        private readonly ILogger<PublicadorEventosRegistro> _registro;

        public PublicadorEventosRegistro(ILogger<PublicadorEventosRegistro> registro)
        {
            _registro = registro;
        }

        public Task PublicarAsync(IEventoDominio evento, CancellationToken cancelacion = default)
        {
            _registro.LogInformation(
                "Evento de dominio {Evento} a las {OcurridoEn:u}: {@Datos}",
                evento.GetType().Name,
                evento.OcurridoEn,
                evento);

            return Task.CompletedTask;
        }
    }
}
