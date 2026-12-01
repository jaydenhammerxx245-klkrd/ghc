using HotelManagement.Entities.Eventos;

namespace HotelManagement.BL.Eventos
{
    /// <summary>
    /// Puerto de salida para publicar eventos de dominio. El núcleo solo conoce esta
    /// interfaz; la infraestructura (registro, correo, colas) implementa el adaptador.
    /// </summary>
    public interface IPublicadorEventosDominio
    {
        Task PublicarAsync(IEventoDominio evento, CancellationToken cancelacion = default);
    }

    /// <summary>
    /// Publicador neutro que no hace nada. Permite usar los servicios de aplicación
    /// en pruebas o en consola sin configurar infraestructura.
    /// </summary>
    public sealed class PublicadorEventosNulo : IPublicadorEventosDominio
    {
        public static readonly PublicadorEventosNulo Instancia = new();

        private PublicadorEventosNulo()
        {
        }

        public Task PublicarAsync(IEventoDominio evento, CancellationToken cancelacion = default) =>
            Task.CompletedTask;
    }
}
