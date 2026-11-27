namespace Laboratorio9;

/// <summary>
/// Punto de entrada y demostración de las operaciones del laboratorio.
/// </summary>
public static class Program
{
    public static void Main()
    {
        ListaLibros lista = new();

        Console.WriteLine("Parte 1: creación de nodos");
        lista.InsertarAlFinal("L101", "Estructuras de Datos");
        lista.InsertarAlFinal("L102", "Algoritmos");
        lista.InsertarAlFinal("L103", "Programación en C#");
        lista.InsertarAlFinal("L104", "Bases de Datos");
        lista.Mostrar();

        Console.WriteLine("\nParte 2: inserción al inicio");
        lista.InsertarAlInicio("L100", "Introducción a la Programación");
        lista.Mostrar();

        Console.WriteLine("\nParte 3: inserción al final");
        lista.InsertarAlFinal("L105", "Inteligencia Artificial");
        lista.Mostrar();

        Console.WriteLine("\nParte 4: inserción después de L102");
        lista.InsertarDespuesDe("L102", "L106", "Desarrollo de Software");
        lista.Mostrar();

        Console.WriteLine("\nParte 5: eliminación del primer nodo");
        lista.EliminarPrimero();
        lista.Mostrar();

        Console.WriteLine("\nParte 6: eliminación de L103");
        lista.EliminarPorCodigo("L103");
        lista.Mostrar();

        Console.WriteLine("\nParte 7: eliminación del último nodo");
        lista.EliminarUltimo();
        lista.Mostrar();

        Console.WriteLine($"\nParte 8: cantidad de nodos: {lista.ContarNodos()}");
    }
}
