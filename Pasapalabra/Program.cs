namespace Pasapalabra;

/// <summary>
/// El rosco de la programación: un juego de preguntas con las palabras de las unidades 1 a 5.
/// </summary>
class Program
{
    // TODO: 8/16 · Program: las constantes, el array del menú y las cabeceras de los métodos.
    // Paso 1. Al principio de la clase, la constante FICHERO_RANKING, de tipo string y con el
    //    valor "ranking.txt", y el array OPCIONES con las cuatro líneas del menú:
    //    "1. Jugar, con tiempo", "2. Jugar sin límite de tiempo",
    //    "3. Ver el ranking de la sesión" y "0. Salir". Cada uno con su ///.
    // Paso 2. Debajo del // TODO de cada una de las tareas 10 a 16, la cabecera de su método,
    //    copiada del diagrama de Program: todos son static y ninguno es public. Dentro de cada
    //    uno, de momento, solo throw new NotImplementedException();, para que el proyecto
    //    compile. Main ya está escrito, vacío.
    // Paso 3. Encima de cada cabecera, su ///. Al principio del fichero, using
    //    System.Diagnostics;, para Stopwatch, y using System.Globalization;, para CultureInfo.
    //    Compilad: no tiene que haber ningún error.

    static void Main(string[] args)
    {
        // TODO: 9/16 · Program.Main: el menú.
        // Paso 1. Dentro de Main, una lista vacía para los jugadores de la sesión,
        //    List<Jugador> jugadores = [];, y una variable int opcion;.
        // Paso 2. Un do-while que se repite mientras la opción no sea 0. Dentro: una línea en
        //    blanco, el título «=== El rosco de la programación ===» y las líneas de OPCIONES,
        //    recorridas con un foreach.
        // Paso 3. Leed la opción con Consola.LeerEntero, con el mensaje
        //    «Elige una opción (0 a 3): » y los límites 0 y OPCIONES.Length - 1: el 3 no se
        //    escribe a mano, sale del array.
        // Paso 4. Un switch con la opción: con 1, Jugar(jugadores, true); con 2,
        //    Jugar(jugadores, false), y con 3, MostrarRanking(jugadores).
        // Paso 5. Al salir del bucle, «Hasta la próxima.». Ejecutad: el menú sale, y una letra
        //    o un 7 no lo cierran. Las opciones 1 a 3 todavía paran el programa con
        //    NotImplementedException: es normal, las completáis en las tareas siguientes.
    }

    // TODO: 10/16 · Program.CrearPreguntas: las 27 preguntas del rosco: una por letra, de la A
    //    a la Z con la Ñ.
    // Paso 1. La cabecera la escribisteis en la tarea 8: borrad su línea throw new
    //    NotImplementedException();.
    // Paso 2. Devolved una lista con las 27 preguntas, en el orden de las letras: return [ new
    //    Pregunta(…), new Pregunta(…), … ];, como la carta de la sesión 13.
    // Paso 3. Para «Empieza por», el constructor de tres datos: new Pregunta('H',
    //    "Relación entre clases en la que una hereda los miembros de otra", "herencia"). Para
    //    «Contiene», el de cuatro, con true al final: new Pregunta('K',
    //    "Sentencia de salto que sale de un bucle o de un switch", "break", true). Las letras
    //    con pocas palabras —K, Ñ, Q, X, Y, Z— se resuelven mejor con «Contiene».
    // Paso 4. Mientras escribís las vuestras, podéis usar las diez preguntas de ejemplo de la
    //    parte 1 para probar el juego, pero en el rosco que entreguéis no puede quedar ninguna.
    //    Las 27 definiciones son vuestras, de lo visto en las unidades 1 a 5: al menos dos de
    //    cada unidad y al menos tres de «Contiene». Al final de cada línea, un comentario con
    //    la unidad: // UT3.

    // TODO: 11/16 · Program.PedirJugador y Program.Jugar: pedir el nombre y jugar una partida
    //    completa.
    // Paso 1. En PedirJugador, borrad el throw. Un bucle while (true) con un try dentro que
    //    devuelve el jugador nuevo: return new
    //    Jugador(Consola.LeerTexto("¿Cómo te llamas? "));. Si el nombre está vacío, el
    //    constructor lanza una ArgumentException: capturadla y escribid
    //    «Error: escribe tu nombre para aparecer en el ranking.». El bucle vuelve a preguntar.
    // Paso 2. En Jugar, borrad el throw y pedid el jugador con PedirJugador(). Declarad Rosco
    //    rosco; y cread el rosco dentro de un try: rosco = new Rosco(CrearPreguntas());. Si se
    //    lanza una ArgumentException, escribid «Error en las preguntas del rosco: » con el
    //    mensaje de la excepción, y terminad con return.
    // Paso 3. Después del try, en este orden: JugarPartida(rosco, jugador, conTiempo),
    //    MostrarResultado(jugador, rosco), añadid el jugador a la lista con Add y
    //    GuardarEnRanking(jugador).
    // Paso 4. Probad la opción 1 con un nombre vacío y con una pregunta mal escrita en
    //    CrearPreguntas, y dejadla después bien. Hasta la tarea 13, el programa se parará al
    //    llegar a JugarPartida.

    // TODO: 12/16 · Program.MostrarRosco: las letras del rosco con su estado, en texto y en
    //    color.
    // Paso 1. La cabecera la escribisteis en la tarea 8: borrad su línea throw new
    //    NotImplementedException();.
    // Paso 2. Guardad las preguntas en una variable, List<Pregunta> preguntas =
    //    rosco.Preguntas();, y recorredlas con un for: hace falta el índice.
    // Paso 3. Para cada pregunta, su marca: + si está acertada, - si está fallada, > si es la
    //    que toca —la misma que rosco.Actual: comparadlas con object.ReferenceEquals— y un
    //    espacio si está pendiente.
    // Paso 4. Escribid con Console.Write la marca, la letra y un espacio: en verde si está
    //    acertada y en rojo si está fallada. Después, Console.ResetColor().
    // Paso 5. Después de la N, que tiene el índice 13, saltad de línea: el rosco queda en dos
    //    filas.
    // Paso 6. Debajo, la leyenda, «+ acertada   - fallada   > la que toca», y una línea con los
    //    aciertos, los fallos y las pendientes del rosco.

    // TODO: 13/16 · Program.JugarPartida: jugar el rosco hasta responder todas las letras o,
    //    con tiempo, hasta que se acabe.
    // Paso 1. La cabecera la escribisteis en la tarea 8: borrad su línea throw new
    //    NotImplementedException();.
    // Paso 2. Guardad el límite en una variable, TimeSpan limite =
    //    TimeSpan.FromSeconds(Marcador.SEGUNDOS_PARTIDA);, y arrancad un cronómetro, Stopwatch
    //    reloj = Stopwatch.StartNew();, como en el apartado 9 de la ampliación 5.1.
    // Paso 3. Un while que se repite mientras el rosco no esté terminado y, si la partida es
    //    con tiempo, el tiempo del reloj, reloj.Elapsed, sea menor que el límite: while
    //    (!rosco.Terminado && (!conTiempo || reloj.Elapsed < limite)).
    // Paso 4. Dentro: borrad la pantalla, mostrad el rosco con MostrarRosco, si la partida es
    //    con tiempo lo que queda con Consola.MinutosYSegundos(limite - reloj.Elapsed), y el
    //    enunciado de la pregunta que toca, rosco.Actual.Enunciado.
    // Paso 5. Leed la respuesta con Consola.LeerTexto en una variable, escrita. Si está vacía o
    //    es «pasapalabra» —string.IsNullOrWhiteSpace(escrita) || Marcador.EsCorrecta(escrita,
    //    "pasapalabra")—, llamad a rosco.Pasar() y volved al principio del bucle con continue.
    // Paso 6. Si no, guardad antes la respuesta correcta en una variable, string respuesta =
    //    rosco.Actual.Respuesta;: después de Acertar o Fallar, rosco.Actual ya es otra
    //    pregunta. Si Marcador.EsCorrecta(escrita, respuesta), Acertar y «Correcto.»; si no,
    //    Fallar y un mensaje que empiece por «Error:» con la respuesta. Después,
    //    Consola.Pausa(): ningún mensaje desaparece solo.
    // Paso 7. Al salir del bucle, parad el reloj. Si el rosco no está terminado, avisad de que
    //    se ha acabado el tiempo.
    // Paso 8. Calculad los puntos con Marcador.Puntos y, si la partida es con tiempo, sumadle
    //    Marcador.Bonus. Apuntad el resultado con jugador.Terminar(rosco.Aciertos,
    //    rosco.Fallos, puntos, reloj.Elapsed).

    // TODO: 14/16 · Program.MostrarResultado: el resultado de la partida, en columnas.
    // Paso 1. La cabecera la escribisteis en la tarea 8: borrad su línea throw new
    //    NotImplementedException();.
    // Paso 2. Una línea con el nombre: «Resultado de Ana Ruiz».
    // Paso 3. Debajo, una línea por dato, con las etiquetas en una columna de 15 caracteres y
    //    los números alineados a la derecha en 4 caracteres: jugador.Aciertos de rosco.Total,
    //    jugador.Fallos, las que quedan sin responder (rosco.Pendientes), el acierto en
    //    porcentaje con P0 y en 6 caracteres, porque «100 %» ocupa cinco (jugador.Acierto), el
    //    tiempo con Consola.MinutosYSegundos (jugador.Tiempo), jugador.Puntos y el nivel, con
    //    Marcador.Nivel(jugador.Aciertos, rosco.Total). Por ejemplo, la de los fallos:
    //    Console.WriteLine($"  {"Fallos:",-15}{jugador.Fallos,4}");. El apartado
    //    «Cómo se ve el juego terminado» muestra el resultado completo.

    // TODO: 15/16 · Program.GuardarEnRanking: añadir la partida al fichero del ranking.
    // Paso 1. La cabecera la escribisteis en la tarea 8: borrad su línea throw new
    //    NotImplementedException();.
    // Paso 2. Abrid el fichero FICHERO_RANKING con un StreamWriter declarado con using. Usad el
    //    constructor que recibe el nombre y true: así escribe al final del fichero en lugar de
    //    borrar lo que había.
    // Paso 3. Escribid una línea con la fecha y la hora de jugador.Fecha, el nombre, los
    //    aciertos, los fallos y los puntos, separados por «;», como 22/11/2026 18:30;Ana
    //    Ruiz;25;2;244. La fecha, con la cultura invariante, como en la diapositiva
    //    Programación de la consola (8/18), para que el fichero sea igual en cualquier equipo:
    //    jugador.Fecha.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture).

    // TODO: 16/16 · Program.MostrarRanking: los jugadores de la sesión, en columnas, con el
    //    mejor marcado.
    // Paso 1. La cabecera la escribisteis en la tarea 8: borrad su línea throw new
    //    NotImplementedException();.
    // Paso 2. Si la lista está vacía, decid que todavía no ha jugado nadie y terminad con
    //    return.
    // Paso 3. Buscad con un for el índice del jugador con más puntos.
    // Paso 4. Escribid la cabecera en columnas
    //    —$"{"Jugador",-16}{"Aciertos",9}{"Acierto",9}{"Tiempo",8}{"Puntos",8}"— y debajo una
    //    línea de 50 guiones con new string('-', 50).
    // Paso 5. Una línea por jugador, con las mismas columnas y los mismos anchos, el acierto en
    //    porcentaje con P0, el tiempo con Consola.MinutosYSegundos y, en la del mejor,
    //    «<- el mejor» al final.
}
