# Laboratorio 9: Listas enlazadas

Implementación en C# de una lista simplemente enlazada para administrar libros pendientes de clasificación.

## Características

- Nodos representados mediante objetos `NodoLibro`.
- Inserción al inicio, al final y después de un nodo específico.
- Eliminación del primer nodo, de un nodo por código y del último nodo.
- Recorrido y conteo dinámico de nodos.
- Programación orientada a objetos.
- Sin utilizar `List<T>` ni `LinkedList<T>`.

## Ejecución

Desde la carpeta `project`, ejecutar:

```bash
dotnet run --project ListaLibros.csproj
```

El programa muestra todas las operaciones del laboratorio y finaliza con cuatro nodos:

```text
L101 → L102 → L106 → L104 → null
Cantidad de nodos: 4
```
