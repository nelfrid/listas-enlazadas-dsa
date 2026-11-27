# Laboratorio 9: Listas enlazadas

## Introducción

En este proyecto de práctica busco comprender de mejor manera cómo puedo manejar listas enlazadas sin utilizar estructuras nativas del lenguaje.

Para representar cada libro, utilizo objetos que se conectan entre sí mediante referencias. De esta forma, cada nodo puede apuntar al siguiente nodo de la lista.

## Objetivos del proyecto

Mi objetivo es representar una pequeña biblioteca de libros utilizando una lista simplemente enlazada.

Para demostrar su funcionamiento, implemento diferentes operaciones:

- Crear una lista vacía.
- Insertar libros al inicio.
- Insertar libros al final.
- Insertar un libro después de otro nodo.
- Eliminar el primer nodo.
- Eliminar un nodo mediante su código.
- Eliminar el último nodo.
- Mostrar el contenido de la lista.
- Determinar la cantidad de nodos existentes.

## Reglas

Para desarrollar este proyecto, considero las siguientes reglas:

- No utilizo estructuras nativas del lenguaje para representar la lista.
- No utilizo `List<T>`.
- No utilizo `LinkedList<T>`.
- Creo mis propios nodos mediante clases.
- Cada nodo mantiene una referencia hacia el siguiente nodo.
- El último nodo de la lista apunta a `null`.
- Contemplo las operaciones sobre listas vacías y listas con un solo elemento.

## Lenguaje de programación

Desarrollo este proyecto utilizando:

- **Lenguaje:** C#
- **Paradigma:** Programación orientada a objetos
- **Framework:** .NET

## Descripción

Para representar las listas enlazadas de una forma distinta, decidí implementar la programación orientada a objetos.

Creé clases que representan la abstracción de los elementos solicitados y que me permiten crear objetos capaces de apuntar a otros objetos.

Cada libro se representa mediante un objeto de la clase `NodoLibro`. Después, conecto los objetos utilizando una referencia llamada `Siguiente`.

## Atributos de cada nodo

Cada nodo contiene los siguientes atributos:

- **Código:** Identifica de forma única al libro.
- **Título:** Almacena el título del libro.
- **Referencia al siguiente nodo:** Indica a qué otro objeto apunta el nodo actual.

La referencia al siguiente nodo es lo que permite construir la lista enlazada. Cuando un nodo es el último de la lista, su referencia `Siguiente` tiene el valor `null`.

## Estructura del proyecto

Organizo el proyecto de la siguiente manera:

```text
project/
├── ListaLibros.csproj
└── src/
    ├── ListaLibros.cs
    ├── NodoLibro.cs
    └── Program.cs
```

### Clase `NodoLibro`

Utilizo la clase `NodoLibro` para representar cada libro de la biblioteca.

Esta clase contiene:

- El código del libro.
- El título del libro.
- La referencia al siguiente nodo.

### Clase `ListaLibros`

Utilizo la clase `ListaLibros` para administrar todos los nodos y realizar las operaciones de la lista enlazada.

Esta clase mantiene una referencia al primer nodo mediante el atributo `inicio`.

### Clase `Program`

Utilizo la clase `Program` como punto de entrada del programa y como demostración de las operaciones solicitadas.

## Operaciones implementadas

### Inserción al inicio

Creo un nuevo nodo y hago que apunte al nodo que anteriormente era el primero. Después, actualizo el puntero de inicio para que apunte al nuevo nodo.

### Inserción al final

Recorro la lista hasta encontrar el último nodo. Luego, modifico su referencia para que apunte al nuevo nodo.

### Inserción entre dos nodos

Busco el nodo mediante su código y conservo la referencia al nodo siguiente antes de modificar los enlaces. Después, conecto el nuevo nodo entre ambos nodos existentes.

### Eliminación del primer nodo

Actualizo el puntero de inicio para que apunte al segundo nodo de la lista. De esta manera, el primer nodo queda desvinculado.

### Eliminación mediante código

Busco el nodo que deseo eliminar y también identifico el nodo anterior. Luego, modifico la referencia del nodo anterior para que apunte directamente al nodo siguiente.

### Eliminación del último nodo

Recorro la lista hasta encontrar el nodo anterior al último. Después, establezco su referencia `Siguiente` como `null`.

### Conteo de nodos

Recorro la lista desde el primer nodo hasta `null` y aumento un contador por cada nodo encontrado.

## Ejecución del proyecto

Para ejecutar el programa, ingreso a la carpeta `project` y utilizo el siguiente comando:

```bash
dotnet run --project ListaLibros.csproj
```

El programa muestra en la consola el resultado de cada operación realizada sobre la lista enlazada.

## Conclusión

Con este proyecto puedo comprender cómo funcionan las listas simplemente enlazadas y cómo puedo administrarlas utilizando programación orientada a objetos.

También puedo observar que las inserciones y eliminaciones se realizan modificando referencias entre objetos, sin necesidad de desplazar los demás elementos como ocurriría al utilizar un arreglo.

De esta manera, logro representar manualmente una estructura de datos enlazada utilizando clases, objetos y referencias.
