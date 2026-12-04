using System.Globalization;

namespace Pasapalabra;

/// <summary>
/// Cómo está una letra del rosco.
/// </summary>
public enum EstadoLetra
{
    /// <summary>Todavía no se ha respondido, o se ha pasado.</summary>
    Pendiente,
    /// <summary>Respondida bien.</summary>
    Acertada,
    /// <summary>Respondida mal.</summary>
    Fallada
}

/// <summary>
/// Una pregunta del rosco: una letra, su definición y la respuesta.
/// </summary>
public class Pregunta
{
    /// <summary>Las letras que puede tener el rosco, en su orden.</summary>
    public const string LETRAS = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";

    /// <summary>
    /// Crea una pregunta de «Empieza por»: la respuesta empieza por la letra.
    /// </summary>
    /// <param name="letra">La letra, en mayúscula.</param>
    /// <param name="definicion">La definición que se lee al jugador.</param>
    /// <param name="respuesta">La respuesta correcta.</param>
    /// <exception cref="ArgumentException">Si la letra no es del rosco, falta algún texto o la respuesta no empieza por la letra.</exception>
    public Pregunta(char letra, string definicion, string respuesta)
    {
        Comprobar(letra, definicion, respuesta, false);
        Letra = letra;
        Definicion = definicion;
        Respuesta = respuesta;
        Contiene = false;
    }

    /// <summary>
    /// Crea una pregunta de «Empieza por» o de «Contiene».
    /// </summary>
    /// <param name="letra">La letra, en mayúscula.</param>
    /// <param name="definicion">La definición que se lee al jugador.</param>
    /// <param name="respuesta">La respuesta correcta.</param>
    /// <param name="contiene">true si la respuesta contiene la letra; false si empieza por ella.</param>
    /// <exception cref="ArgumentException">Si la letra no es del rosco, falta algún texto o la respuesta no tiene la letra.</exception>
    public Pregunta(char letra, string definicion, string respuesta, bool contiene)
    {
        Comprobar(letra, definicion, respuesta, contiene);
        Letra = letra;
        Definicion = definicion;
        Respuesta = respuesta;
        Contiene = contiene;
    }

    /// <summary>La letra de la pregunta.</summary>
    public char Letra { get; }

    /// <summary>La definición que se lee al jugador.</summary>
    public string Definicion { get; }

    /// <summary>La respuesta correcta.</summary>
    public string Respuesta { get; }

    /// <summary>true si la respuesta contiene la letra; false si empieza por ella.</summary>
    public bool Contiene { get; }

    /// <summary>Cómo está la letra. Solo la cambian Acertar y Fallar.</summary>
    public EstadoLetra Estado { get; private set; } = EstadoLetra.Pendiente;

    /// <summary>Lo que se lee al jugador: «Empieza por…» o «Contiene la…» y la definición.</summary>
    public string Enunciado => Contiene
        ? $"Contiene la {Letra}: {Definicion}"
        : $"Empieza por {Letra}: {Definicion}";

    /// <summary>Marca la letra como acertada.</summary>
    /// <exception cref="InvalidOperationException">Si ya estaba respondida.</exception>
    public void Acertar()
    {
        if (Estado != EstadoLetra.Pendiente)
        {
            throw new InvalidOperationException($"La letra {Letra} ya está respondida.");
        }
        Estado = EstadoLetra.Acertada;
    }

    /// <summary>Marca la letra como fallada.</summary>
    /// <exception cref="InvalidOperationException">Si ya estaba respondida.</exception>
    public void Fallar()
    {
        if (Estado != EstadoLetra.Pendiente)
        {
            throw new InvalidOperationException($"La letra {Letra} ya está respondida.");
        }
        Estado = EstadoLetra.Fallada;
    }

    /// <summary>
    /// Comprueba los datos de una pregunta antes de crearla.
    /// </summary>
    private static void Comprobar(char letra, string definicion, string respuesta, bool contiene)
    {
        if (!LETRAS.Contains(letra))
        {
            throw new ArgumentException($"«{letra}» no es una letra del rosco: tiene que ser una mayúscula de la A a la Z, o la Ñ.");
        }
        if (string.IsNullOrWhiteSpace(definicion))
        {
            throw new ArgumentException($"La pregunta de la {letra} no tiene definición.");
        }
        if (string.IsNullOrWhiteSpace(respuesta))
        {
            throw new ArgumentException($"La pregunta de la {letra} no tiene respuesta.");
        }
        bool tieneLetra;
        if (letra == 'Ñ')
        {
            // La Ñ se compara tal cual: sin la tilde sería una N.
            string mayusculas = respuesta.ToUpper();
            tieneLetra = contiene ? mayusculas.Contains('Ñ') : mayusculas.StartsWith('Ñ');
        }
        else
        {
            // Las demás, sin mayúsculas ni tildes: «Árbol» empieza por la A.
            CompareInfo comparar = CultureInfo.InvariantCulture.CompareInfo;
            CompareOptions opciones = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
            tieneLetra = contiene
                ? comparar.IndexOf(respuesta, letra.ToString(), opciones) >= 0
                : comparar.IsPrefix(respuesta, letra.ToString(), opciones);
        }
        if (!tieneLetra)
        {
            string falta = contiene ? "no contiene" : "no empieza por";
            throw new ArgumentException($"La respuesta «{respuesta}» {falta} la {letra}.");
        }
    }
}
