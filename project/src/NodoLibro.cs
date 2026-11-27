namespace Laboratorio9;

/// <summary>
/// Representa un nodo de la lista simplemente enlazada de libros.
/// </summary>
public class NodoLibro
{
    /// <summary>
    /// Inicializa un nodo con los datos de un libro.
    /// </summary>
    /// <param name="codigo">Código del libro.</param>
    /// <param name="titulo">Título del libro.</param>
    public NodoLibro(string codigo, string titulo)
    {
        Codigo = codigo;
        Titulo = titulo;
        Siguiente = null;
    }

    /// <summary>
    /// Obtiene el código del libro.
    /// </summary>
    public string Codigo { get; }

    /// <summary>
    /// Obtiene el título del libro.
    /// </summary>
    public string Titulo { get; }

    /// <summary>
    /// Obtiene o establece la referencia al siguiente nodo.
    /// </summary>
    public NodoLibro? Siguiente { get; set; }
}
