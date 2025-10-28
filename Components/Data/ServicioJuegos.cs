namespace nuevo.Components.Data
{
    public class ServicioJuegos
    {
        private List<Juego> juegos = new List<Juego>
        {
            new Juego { Identificador = 1, Nombre = "Rave1", Jugado = false },
            new Juego { Identificador = 2, Nombre = "Carcasome", Jugado = false }
        };

        public Task<List<Juego>> ObtenerJuegos() => Task.FromResult(juegos);

        public Task AgregarJuego(Juego juego)
        {
      
            juego.Identificador = juegos.Count + 1;
            juegos.Add(juego);
            return Task.CompletedTask;
        }

        public Task ActualizarJuego(Juego juego)
        {
       
            var existente = juegos.FirstOrDefault(j => j.Identificador == juego.Identificador);
            if (existente != null)
            {
                existente.Jugado = juego.Jugado;
            }

            return Task.CompletedTask;
        }
    }
}
