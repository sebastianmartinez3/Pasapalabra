namespace Pasapalabra;

// TODO: 3/16 · Marcador: la clase estática, sus constantes y EsCorrecta.
// Paso 1. Al final del fichero, debajo de todos estos comentarios, escribid public static class
//    Marcador con sus llaves, como la clase Precios de la sesión 11, y encima su comentario ///
//    con lo que es. Todo lo de las tareas 3 a 6 va dentro de esas llaves.
// Paso 2. Dentro, las cuatro constantes del diagrama, con public const int y su valor:
//    PUNTOS_ACIERTO, 10; PUNTOS_FALLO, 3; SEGUNDOS_PARTIDA, 300, y SEGUNDOS_POR_PUNTO_EXTRA,
//    10. Cada una con su ///.
// Paso 3. El método public static bool EsCorrecta(string escrita, string respuesta), con su
//    ///: devuelve true si lo escrito, sin los espacios de los extremos (Trim), es la respuesta
//    sin distinguir mayúsculas. Usad string.Equals con StringComparison.OrdinalIgnoreCase, como
//    en la diapositiva Características de los objetos (9/13). Las tildes sí cuentan.

// TODO: 4/16 · Marcador.Puntos: los puntos de una partida por sus aciertos y sus fallos.
// Paso 1. Escribid la cabecera public static int Puntos(int aciertos, int fallos) y su ///.
// Paso 2. La primera línea es una aserción con Debug.Assert: ni los aciertos ni los fallos
//    pueden ser negativos. Necesita using System.Diagnostics; al principio del fichero.
// Paso 3. Calculad los puntos con las constantes: cada acierto suma PUNTOS_ACIERTO y cada fallo
//    resta PUNTOS_FALLO. Dentro de la clase no hace falta escribir Marcador. delante.
// Paso 4. Los puntos nunca son negativos: devolved el mayor entre los puntos y 0 con Math.Max.

// TODO: 5/16 · Marcador.Bonus: los puntos extra por terminar el rosco antes de tiempo.
// Paso 1. Escribid la cabecera public static int Bonus(TimeSpan tiempo, bool terminado) y su
//    ///.
// Paso 2. Si el jugador no ha terminado el rosco, devolved 0.
// Paso 3. Calculad los segundos que sobran: SEGUNDOS_PARTIDA menos los segundos que ha durado
//    la partida, tiempo.TotalSeconds, convertidos a int con (int).
// Paso 4. Si sobran segundos, devolved un punto por cada SEGUNDOS_POR_PUNTO_EXTRA: es una
//    división entera. Si no sobran, 0.

// TODO: 6/16 · Marcador.Nivel: el nivel del jugador según la parte del rosco que ha acertado.
// Paso 1. Escribid la cabecera public static string Nivel(int aciertos, int total) y su ///.
// Paso 2. Primera línea: una aserción de que total es mayor que 0.
// Paso 3. Guardad la parte acertada en una variable double: (double)aciertos / total. Sin la
//    conversión, la división entre dos int daría 0.
// Paso 4. Devolved el nivel, de mayor a menor: con 1, «Rosco completo»; con 0,75 o más,
//    «Experto»; con 0,5 o más, «Aprendiz aventajado», y si no, «Hay que repasar». Podéis usar
//    if-else if o una expresión switch con patrones relacionales.
