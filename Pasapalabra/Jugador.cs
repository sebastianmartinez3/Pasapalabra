namespace Pasapalabra;

/// <summary>
/// Quien juega una partida, con su resultado cuando termina.
/// </summary>
public class Jugador
{
    /// <summary>
    /// Crea un jugador que todavía no ha jugado.
    /// </summary>
    /// <param name="nombre">Su nombre; no puede estar vacío.</param>
    /// <exception cref="ArgumentException">Si el nombre está vacío.</exception>
    public Jugador(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre no puede estar vacío.");
        }
        Nombre = nombre.Trim();
    }

    /// <summary>El nombre del jugador.</summary>
    public string Nombre { get; }

    /// <summary>Letras acertadas en su partida.</summary>
    public int Aciertos { get; private set; }

    /// <summary>Letras falladas en su partida.</summary>
    public int Fallos { get; private set; }

    /// <summary>Los puntos de su partida.</summary>
    public int Puntos { get; private set; }

    /// <summary>Lo que ha durado su partida.</summary>
    public TimeSpan Tiempo { get; private set; }

    /// <summary>Cuándo terminó su partida.</summary>
    public DateTime Fecha { get; private set; }

    /// <summary>Si ya ha terminado su partida.</summary>
    public bool HaJugado { get; private set; }

    /// <summary>La parte de las letras respondidas que acertó, de 0 a 1; 0 si no respondió ninguna.</summary>
    public double Acierto => Aciertos + Fallos == 0 ? 0 : (double)Aciertos / (Aciertos + Fallos);

    /// <summary>
    /// Apunta el resultado de la partida. Solo se puede hacer una vez.
    /// </summary>
    /// <param name="aciertos">Letras acertadas.</param>
    /// <param name="fallos">Letras falladas.</param>
    /// <param name="puntos">Puntos conseguidos.</param>
    /// <param name="tiempo">Lo que ha durado la partida.</param>
    /// <exception cref="InvalidOperationException">Si ya había terminado una partida.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Si algún número es negativo.</exception>
    public void Terminar(int aciertos, int fallos, int puntos, TimeSpan tiempo)
    {
        if (HaJugado)
        {
            throw new InvalidOperationException($"{Nombre} ya ha jugado su partida.");
        }
        if (aciertos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(aciertos), "Los aciertos no pueden ser negativos.");
        }
        if (fallos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(fallos), "Los fallos no pueden ser negativos.");
        }
        if (puntos < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(puntos), "Los puntos no pueden ser negativos.");
        }
        Aciertos = aciertos;
        Fallos = fallos;
        Puntos = puntos;
        Tiempo = tiempo;
        Fecha = DateTime.Now;
        HaJugado = true;
    }
}
