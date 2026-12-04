namespace Pasapalabra;

/// <summary>
/// Un rosco: las preguntas de una partida y la letra a la que le toca.
/// </summary>
public class Rosco
{
    private readonly List<Pregunta> _preguntas;
    private int _turno;

    /// <summary>
    /// Crea un rosco con sus preguntas. Empieza por la primera.
    /// </summary>
    /// <param name="preguntas">Las preguntas, en el orden en que se juegan.</param>
    /// <exception cref="ArgumentException">Si no hay preguntas o alguna letra está repetida.</exception>
    public Rosco(List<Pregunta> preguntas)
    {
        if (preguntas.Count == 0)
        {
            throw new ArgumentException("El rosco necesita al menos una pregunta.");
        }
        for (int i = 0; i < preguntas.Count; i++)
        {
            for (int j = i + 1; j < preguntas.Count; j++)
            {
                if (preguntas[i].Letra == preguntas[j].Letra)
                {
                    throw new ArgumentException($"La letra {preguntas[i].Letra} está repetida.");
                }
            }
        }
        _preguntas = new List<Pregunta>(preguntas);
        _turno = 0;
    }

    /// <summary>La pregunta a la que le toca responder.</summary>
    public Pregunta Actual => _preguntas[_turno];

    /// <summary>Cuántas preguntas tiene el rosco.</summary>
    public int Total => _preguntas.Count;

    /// <summary>Cuántas letras se han acertado.</summary>
    public int Aciertos => Contar(EstadoLetra.Acertada);

    /// <summary>Cuántas letras se han fallado.</summary>
    public int Fallos => Contar(EstadoLetra.Fallada);

    /// <summary>Cuántas letras quedan por responder.</summary>
    public int Pendientes => Contar(EstadoLetra.Pendiente);

    /// <summary>Si ya no queda ninguna letra por responder.</summary>
    public bool Terminado => Pendientes == 0;

    /// <summary>
    /// Las preguntas del rosco, en su orden. Es una copia: cambiar la lista no cambia el rosco.
    /// </summary>
    /// <returns>Una lista nueva con las preguntas.</returns>
    public List<Pregunta> Preguntas()
    {
        return new List<Pregunta>(_preguntas);
    }

    /// <summary>Marca la letra actual como acertada y pasa a la siguiente pendiente.</summary>
    /// <exception cref="InvalidOperationException">Si el rosco ya está terminado.</exception>
    public void Acertar()
    {
        ComprobarQueSigue();
        Actual.Acertar();
        Avanzar();
    }

    /// <summary>Marca la letra actual como fallada y pasa a la siguiente pendiente.</summary>
    /// <exception cref="InvalidOperationException">Si el rosco ya está terminado.</exception>
    public void Fallar()
    {
        ComprobarQueSigue();
        Actual.Fallar();
        Avanzar();
    }

    /// <summary>Pasapalabra: deja la letra actual pendiente y pasa a la siguiente pendiente.</summary>
    /// <exception cref="InvalidOperationException">Si el rosco ya está terminado.</exception>
    public void Pasar()
    {
        ComprobarQueSigue();
        Avanzar();
    }

    /// <summary>Cuenta las preguntas que están en un estado.</summary>
    private int Contar(EstadoLetra estado)
    {
        // TODO: 1/16 · Rosco.Contar: cuántas preguntas del rosco están en un estado.
        // Paso 1. Borrad la línea throw new NotImplementedException();, que está debajo de
        //    estos pasos: solo sirve para que el proyecto compile.
        // Paso 2. Cread un contador a 0 y recorred la lista _preguntas con un foreach: si el
        //    Estado de la pregunta es el estado que recibe el método, sumad 1 al contador.
        // Paso 3. Devolved el contador. De este método dependen Aciertos, Fallos, Pendientes y
        //    Terminado.
        throw new NotImplementedException();
    }

    /// <summary>Lanza una excepción si ya no quedan letras.</summary>
    private void ComprobarQueSigue()
    {
        if (Terminado)
        {
            throw new InvalidOperationException("El rosco ya está terminado.");
        }
    }

    /// <summary>Pasa a la siguiente letra pendiente; al llegar a la última, vuelve a la primera.</summary>
    private void Avanzar()
    {
        // TODO: 2/16 · Rosco.Avanzar: pasar a la siguiente letra pendiente; después de la
        //    última, se vuelve a la primera.
        // Paso 1. Borrad la línea throw new NotImplementedException();, que está debajo de
        //    estos pasos: solo sirve para que el proyecto compile.
        // Paso 2. Si el rosco está terminado (Terminado), no queda ninguna letra a la que
        //    pasar: terminad con return.
        // Paso 3. Un do-while que pasa al turno siguiente con _turno = (_turno + 1) %
        //    _preguntas.Count;. El resto de la división, %, hace que después de la última
        //    pregunta se vuelva a la 0.
        // Paso 4. El bucle se repite mientras la pregunta de ese turno, _preguntas[_turno], no
        //    esté EstadoLetra.Pendiente: así se saltan las acertadas y las falladas.
        throw new NotImplementedException();
    }
}
