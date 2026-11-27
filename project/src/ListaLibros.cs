namespace Laboratorio9;

/// <summary>
/// Administra una lista simplemente enlazada de libros.
/// </summary>
public class ListaLibros
{
    /// <summary>
    /// Referencia al primer nodo de la lista.
    /// </summary>
    private NodoLibro? inicio;

    /// <summary>
    /// Inserta un libro al inicio de la lista.
    /// </summary>
    public void InsertarAlInicio(string codigo, string titulo)
    {
        NodoLibro nuevoNodo = new(codigo, titulo)
        {
            Siguiente = inicio
        };

        inicio = nuevoNodo;
    }

    /// <summary>
    /// Inserta un libro al final de la lista.
    /// </summary>
    public void InsertarAlFinal(string codigo, string titulo)
    {
        NodoLibro nuevoNodo = new(codigo, titulo);

        if (inicio is null)
        {
            inicio = nuevoNodo;
            return;
        }

        NodoLibro nodoActual = inicio;

        while (nodoActual.Siguiente is not null)
        {
            nodoActual = nodoActual.Siguiente;
        }

        nodoActual.Siguiente = nuevoNodo;
    }

    /// <summary>
    /// Inserta un libro después del nodo identificado por su código.
    /// </summary>
    /// <returns><see langword="true"/> si se realizó la inserción.</returns>
    public bool InsertarDespuesDe(string codigoAnterior, string codigo, string titulo)
    {
        NodoLibro? nodoAnterior = Buscar(codigoAnterior);

        if (nodoAnterior is null)
        {
            return false;
        }

        NodoLibro nuevoNodo = new(codigo, titulo)
        {
            Siguiente = nodoAnterior.Siguiente
        };

        nodoAnterior.Siguiente = nuevoNodo;
        return true;
    }

    /// <summary>
    /// Elimina el primer nodo de la lista.
    /// </summary>
    /// <returns><see langword="true"/> si existía un nodo para eliminar.</returns>
    public bool EliminarPrimero()
    {
        if (inicio is null)
        {
            return false;
        }

        NodoLibro nodoEliminado = inicio;
        inicio = nodoEliminado.Siguiente;
        nodoEliminado.Siguiente = null;
        return true;
    }

    /// <summary>
    /// Elimina un nodo mediante su código.
    /// </summary>
    /// <returns><see langword="true"/> si se encontró y eliminó el nodo.</returns>
    public bool EliminarPorCodigo(string codigo)
    {
        if (inicio is null)
        {
            return false;
        }

        if (inicio.Codigo == codigo)
        {
            return EliminarPrimero();
        }

        NodoLibro nodoAnterior = inicio;

        while (nodoAnterior.Siguiente is not null &&
               nodoAnterior.Siguiente.Codigo != codigo)
        {
            nodoAnterior = nodoAnterior.Siguiente;
        }

        if (nodoAnterior.Siguiente is null)
        {
            return false;
        }

        NodoLibro nodoEliminado = nodoAnterior.Siguiente;
        nodoAnterior.Siguiente = nodoEliminado.Siguiente;
        nodoEliminado.Siguiente = null;
        return true;
    }

    /// <summary>
    /// Elimina el último nodo de la lista.
    /// </summary>
    /// <returns><see langword="true"/> si existía un nodo para eliminar.</returns>
    public bool EliminarUltimo()
    {
        if (inicio is null)
        {
            return false;
        }

        if (inicio.Siguiente is null)
        {
            inicio = null;
            return true;
        }

        NodoLibro nodoAnterior = inicio;

        while (nodoAnterior.Siguiente?.Siguiente is not null)
        {
            nodoAnterior = nodoAnterior.Siguiente;
        }

        NodoLibro nodoEliminado = nodoAnterior.Siguiente!;
        nodoAnterior.Siguiente = null;
        nodoEliminado.Siguiente = null;
        return true;
    }

    /// <summary>
    /// Muestra todos los libros en el orden actual de la lista.
    /// </summary>
    public void Mostrar()
    {
        if (inicio is null)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        NodoLibro? nodoActual = inicio;

        while (nodoActual is not null)
        {
            Console.Write($"{nodoActual.Codigo} ({nodoActual.Titulo})");
            nodoActual = nodoActual.Siguiente;
            Console.Write(nodoActual is null ? " -> null" : " -> ");
        }

        Console.WriteLine();
    }

    /// <summary>
    /// Cuenta los nodos existentes en el estado actual de la lista.
    /// </summary>
    public int ContarNodos()
    {
        int cantidad = 0;
        NodoLibro? nodoActual = inicio;

        while (nodoActual is not null)
        {
            cantidad++;
            nodoActual = nodoActual.Siguiente;
        }

        return cantidad;
    }

    /// <summary>
    /// Busca un nodo mediante su código.
    /// </summary>
    private NodoLibro? Buscar(string codigo)
    {
        NodoLibro? nodoActual = inicio;

        while (nodoActual is not null)
        {
            if (nodoActual.Codigo == codigo)
            {
                return nodoActual;
            }

            nodoActual = nodoActual.Siguiente;
        }

        return null;
    }
}
