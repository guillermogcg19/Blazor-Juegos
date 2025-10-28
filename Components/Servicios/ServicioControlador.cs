using nuevo.Components.Data;

namespace nuevo.Components.Servicios
{
    public class ServicioControlador
    {
        private readonly ServicioJuegos _serviciosJuegos;

        public ServicioControlador(ServicioJuegos serviciosJuegos)
        {
            _serviciosJuegos = serviciosJuegos;
        }

        public async Task<List<Juego>> ObtenerJuegos()
        {
            return await _serviciosJuegos.ObtenerJuegos();
        }

        public async Task AgregarJuego(Juego juego)
        {
            juego.Identificador = await GenerarNuevoId();
            await _serviciosJuegos.AgregarJuego(juego);
        }

        public async Task ActualizarJuego(Juego juego)
        {
            await _serviciosJuegos.ActualizarJuego(juego);
        }

        private async Task<int> GenerarNuevoId()
        {
            var juegos = await _serviciosJuegos.ObtenerJuegos();
            return juegos.Any() ? juegos.Max(t => t.Identificador) + 1 : 1;
        }
    }
}
