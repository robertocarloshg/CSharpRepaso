# 📝 CHEATSHEET - LISTAS, DICCIONARIOS Y LAMBDA

## 🔹 EXPRESIONES LAMBDA

### Sintaxis básica
```csharp
// Formato: (parámetros) => expresión

// Lambda simple (un parámetro, una expresión)
x => x > 5

// Lambda con múltiples parámetros
(a, b) => a + b

// Lambda con bloque de código
x => 
{
    var resultado = x * 2;
    return resultado > 10;
}

// Lambda sin parámetros
() => Console.WriteLine("Hola")
```

---

## 🔹 LIST<T> - OPERACIONES COMUNES

### Crear y agregar
```csharp
var lista = new List<int>();
lista.Add(5);
lista.AddRange(new[] { 1, 2, 3 });
```

### Buscar
```csharp
// Primer elemento que cumple condición (lanza excepción si no existe)
var primero = lista.First(x => x > 3);

// Primer elemento o null/default
var primeroONull = lista.FirstOrDefault(x => x > 3);

// Verificar si existe
bool existe = lista.Any(x => x > 5);

// Verificar si TODOS cumplen
bool todosCumplen = lista.All(x => x > 0);
```

### Filtrar
```csharp
// Obtener elementos que cumplen condición
var pares = lista.Where(x => x % 2 == 0).ToList();

// Saltar y tomar
var primeros5 = lista.Take(5).ToList();
var desde6 = lista.Skip(5).ToList();
```

### Ordenar
```csharp
// Ascendente
var ordenados = lista.OrderBy(x => x).ToList();

// Descendente
var descendente = lista.OrderByDescending(x => x).ToList();

// Ordenar por múltiples criterios
var multiOrden = estudiantes
    .OrderBy(e => e.Curso)
    .ThenByDescending(e => e.Calificacion)
    .ToList();
```

### Transformar (proyectar)
```csharp
// Cambiar cada elemento
var cuadrados = lista.Select(x => x * x).ToList();

// Proyectar a tipo anónimo
var objetos = estudiantes.Select(e => new 
{ 
    e.Nombre, 
    e.Edad 
}).ToList();

// Proyectar a otro tipo
var nombres = estudiantes.Select(e => e.Nombre).ToList();
```

### Agrupar
```csharp
// Agrupar por propiedad
var grupos = estudiantes.GroupBy(e => e.Curso);

// Usar grupos
foreach (var grupo in grupos)
{
    Console.WriteLine($"Curso: {grupo.Key}");
    foreach (var est in grupo)
    {
        Console.WriteLine($"  - {est.Nombre}");
    }
}

// Convertir grupos a diccionario
var dict = estudiantes
    .GroupBy(e => e.Curso)
    .ToDictionary(g => g.Key, g => g.ToList());
```

### Agregaciones
```csharp
int total = lista.Sum();
decimal promedio = lista.Average();
int maximo = lista.Max();
int minimo = lista.Min();
int cantidad = lista.Count();
int cantidadConCondicion = lista.Count(x => x > 5);
```

---

## 🔹 DICTIONARY<TKey, TValue>

### Crear y agregar
```csharp
var dict = new Dictionary<int, string>();

// Agregar
dict.Add(1, "Uno");
dict[2] = "Dos"; // Sobrescribe si ya existe

// Inicialización
var dict2 = new Dictionary<string, int>
{
    { "Ana", 20 },
    { "Luis", 25 }
};
```

### Buscar y acceder
```csharp
// Acceso directo (lanza excepción si no existe)
string valor = dict[1];

// Verificar y obtener
if (dict.ContainsKey(1))
{
    string val = dict[1];
}

// TryGetValue (más seguro)
if (dict.TryGetValue(1, out string resultado))
{
    Console.WriteLine(resultado);
}
```

### Recorrer
```csharp
// Por pares clave-valor (KeyValuePair)
foreach (var kvp in dict)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
}

// Solo claves
foreach (var key in dict.Keys)
{
    Console.WriteLine(key);
}

// Solo valores
foreach (var value in dict.Values)
{
    Console.WriteLine(value);
}
```

### Convertir lista a diccionario
```csharp
// ToDictionary
var dictEstudiantes = estudiantes.ToDictionary(
    e => e.Id,        // Key
    e => e            // Value (objeto completo)
);

// Con proyección del value
var dictNombres = estudiantes.ToDictionary(
    e => e.Id,
    e => e.Nombre
);
```

---

## 🔹 LINQ - CADENA DE MÉTODOS

### Orden importa
```csharp
// ✅ CORRECTO: filtra primero (menos elementos para ordenar)
var resultado = estudiantes
    .Where(e => e.Edad > 18)
    .OrderBy(e => e.Nombre)
    .Select(e => e.Nombre)
    .ToList();

// ❌ INEFICIENTE: ordena todo antes de filtrar
var ineficiente = estudiantes
    .OrderBy(e => e.Nombre)
    .Where(e => e.Edad > 18)
    .Select(e => e.Nombre)
    .ToList();
```

### Cuándo usar ToList()
```csharp
// NO necesario (solo iteras una vez)
foreach (var est in estudiantes.Where(e => e.Edad > 18))
{
    Console.WriteLine(est.Nombre);
}

// SÍ necesario (guardas resultado o iteras múltiples veces)
var mayores = estudiantes.Where(e => e.Edad > 18).ToList();
Console.WriteLine(mayores.Count);
foreach (var est in mayores)
{
    Console.WriteLine(est.Nombre);
}
```

---

## 🔹 PATRONES COMUNES

### Buscar el elemento con mayor/menor valor
```csharp
// Obtener estudiante con mejor calificación
var mejorEstudiante = estudiantes
    .OrderByDescending(e => e.Calificacion)
    .First();

// Alternativa con MaxBy (C# 10+)
var mejorEstudiante2 = estudiantes.MaxBy(e => e.Calificacion);
```

### Contar elementos por categoría
```csharp
var cantidadPorCurso = estudiantes
    .GroupBy(e => e.Curso)
    .ToDictionary(g => g.Key, g => g.Count());
```

### Verificar duplicados
```csharp
bool hayDuplicados = lista.Count != lista.Distinct().Count();

// Encontrar duplicados
var duplicados = lista
    .GroupBy(x => x)
    .Where(g => g.Count() > 1)
    .Select(g => g.Key);
```

### Paginación
```csharp
int paginaActual = 2;
int elementosPorPagina = 10;

var pagina = estudiantes
    .Skip((paginaActual - 1) * elementosPorPagina)
    .Take(elementosPorPagina)
    .ToList();
```

---

## 🔹 ERRORES COMUNES

### ❌ Modificar colección mientras se itera
```csharp
// MAL
foreach (var item in lista)
{
    if (item > 5)
        lista.Remove(item); // ❌ Exception!
}

// BIEN
lista.RemoveAll(x => x > 5); // ✅

// O crear nueva lista
var nuevaLista = lista.Where(x => x <= 5).ToList();
```

### ❌ First() vs FirstOrDefault()
```csharp
// Lanza excepción si no encuentra
var est = estudiantes.First(e => e.Id == 999); // ❌ Exception si no existe

// Devuelve null/default si no encuentra
var est2 = estudiantes.FirstOrDefault(e => e.Id == 999); // ✅ Devuelve null
```

### ❌ Olvidar ToList() cuando se necesita
```csharp
// Si necesitas iterar múltiples veces o contar, usa ToList()
var query = estudiantes.Where(e => e.Edad > 18); // IEnumerable (lazy)
Console.WriteLine(query.Count()); // Ejecuta la query
foreach (var e in query) { } // Ejecuta la query DE NUEVO

// Mejor:
var lista = estudiantes.Where(e => e.Edad > 18).ToList(); // Ejecuta UNA vez
Console.WriteLine(lista.Count);
foreach (var e in lista) { }
```

---

## 💡 TIPS DE RENDIMIENTO

1. **Where() antes de OrderBy()** - Filtra primero para ordenar menos elementos
2. **Any() en vez de Count() > 0** - Any() para en el primer elemento
3. **ToList() solo cuando necesario** - LINQ es lazy por default
4. **Dictionary para búsquedas frecuentes** - O(1) vs O(n) en List

---

## 🎯 REGLA DE ORO

**Si tienes que buscar por ID/clave frecuentemente → Dictionary**
**Si solo iteras o filtras → List**

---

**Última actualización:** Semana 1 - Sistema de Estudiantes
