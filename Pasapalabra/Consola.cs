namespace Pasapalabra;

// TODO: 7/16 · Consola: la clase estática con lo que el juego pide por teclado y cómo muestra
//    el tiempo.
// Paso 1. Al final del fichero, debajo de estos comentarios, escribid public static class
//    Consola con sus llaves y su ///, como Marcador. Sus cuatro métodos son los de su diagrama:
//    todos public static y cada uno con su ///.
// Paso 2. LeerTexto(string mensaje), que devuelve un string: escribe el mensaje con
//    Console.Write y devuelve lo que lee Console.ReadLine(). Si ya no queda entrada, ReadLine
//    devuelve null; en ese caso, un texto vacío: Console.ReadLine() ?? "".
// Paso 3. LeerEntero(string mensaje, int minimo, int maximo), que devuelve un int: un do-while
//    que escribe el mensaje, convierte lo escrito con int.TryParse y se repite mientras no se
//    pueda convertir o el número no esté entre minimo y maximo. Cada vez que falla,
//    «Error: escribe un número entre 0 y 3.», con los límites que recibe. Al final, devuelve el
//    número.
// Paso 4. Pausa(), que no devuelve nada: escribe «Pulsa una tecla para seguir.», espera con
//    Console.ReadKey(true) y salta de línea. Así ningún mensaje desaparece solo.
// Paso 5. MinutosYSegundos(TimeSpan tiempo), que devuelve un string: los minutos enteros,
//    (int)tiempo.TotalMinutes, dos puntos y los segundos en dos cifras, tiempo.Seconds con el
//    formato D2. Por ejemplo, 4:05.
