# 🎯 EJERCICIOS PROGRESIVOS - SEMANA 1
## Listas, Diccionarios y Expresiones Lambda

---

## 📖 ANTES DE EMPEZAR

**Reglas del juego:**
1. ⏰ Cada ejercicio tiene un tiempo estimado
2. 🚫 NO busques la solución completa en Google
3. ✅ SI te atascas, busca solo la parte específica (ej: "sintaxis OrderBy C#")
4. 📝 Escribe el código TÚ MISMO, no copies/pegues
5. 🔄 Si un ejercicio te toma más de 2x el tiempo estimado, pasa al siguiente y vuelve después

---

## NIVEL 1: FUNDAMENTOS 🌱

### Ejercicio 1: Filtrado Básico (⏱️ 5 min)
**Objetivo:** Obtener todos los estudiantes mayores de edad (>= 18 años)

```csharp
// TU CÓDIGO AQUÍ:
var mayoresDeEdad = // ... tu solución con Where()

Console.WriteLine($"\n📌 EJERCICIO 1: {mayoresDeEdad.Count} estudiantes mayores de edad");
foreach (var est in mayoresDeEdad)
{
    Console.WriteLine(est);
}
```

**💡 Pista:** `estudiantes.Where(e => condición)`

---

### Ejercicio 2: Proyección Simple (⏱️ 5 min)
**Objetivo:** Obtener solo los NOMBRES de todos los estudiantes

```csharp
// TU CÓDIGO AQUÍ:
List<string> soloNombres = // ... tu solución con Select()

Console.WriteLine($"\n📌 EJERCICIO 2: Lista de nombres");
foreach (var nombre in soloNombres)
{
    Console.WriteLine($"  - {nombre}");
}
```

**💡 Pista:** `estudiantes.Select(e => e.Propiedad)`

---

### Ejercicio 3: Búsqueda Específica (⏱️ 5 min)
**Objetivo:** Encontrar al estudiante con Id = 5

```csharp
// TU CÓDIGO AQUÍ:
Estudiante estudiante5 = // ... tu solución con First() o FirstOrDefault()

if (estudiante5 != null)
{
    Console.WriteLine($"\n📌 EJERCICIO 3: {estudiante5}");
}
```

**💡 Pista:** `FirstOrDefault(e => condición)` es más seguro que `First()`

---

## NIVEL 2: COMBINACIONES ⚙️

### Ejercicio 4: Filtrar y Ordenar (⏱️ 8 min)
**Objetivo:** Obtener estudiantes de "Backend .NET" ordenados por calificación (de mayor a menor)

```csharp
// TU CÓDIGO AQUÍ:
var backendOrdenados = // ... combina Where() y OrderByDescending()

Console.WriteLine($"\n📌 EJERCICIO 4: Estudiantes Backend ordenados por nota");
foreach (var est in backendOrdenados)
{
    Console.WriteLine(est);
}
```

**💡 Pista:** Puedes encadenar métodos: `.Where().OrderByDescending()`

---

### Ejercicio 5: Proyección Compleja (⏱️ 10 min)
**Objetivo:** Crear una lista de objetos anónimos con {Nombre, Curso, Aprobado}
- Aprobado = true si Calificacion >= 7.0

```csharp
// TU CÓDIGO AQUÍ:
var reporte = estudiantes.Select(e => new
{
    // ... completa las propiedades
}).ToList();

Console.WriteLine($"\n📌 EJERCICIO 5: Reporte de aprobados");
foreach (var item in reporte)
{
    Console.WriteLine($"{item.Nombre} ({item.Curso}) - {(item.Aprobado ? "✅ Aprobado" : "❌ Reprobado")}");
}
```

**💡 Pista:** Usa el operador ternario `condición ? valorSiTrue : valorSiFalse`

---

### Ejercicio 6: Agregaciones (⏱️ 8 min)
**Objetivo:** Calcular el promedio de calificaciones de TODOS los estudiantes

```csharp
// TU CÓDIGO AQUÍ:
decimal promedioGeneral = // ... usa Average()

Console.WriteLine($"\n📌 EJERCICIO 6: Promedio general = {promedioGeneral:F2}");
```

**Bonus:** Calcula también el promedio SOLO de estudiantes de Backend .NET

---

## NIVEL 3: DICCIONARIOS 📚

### Ejercicio 7: Crear Diccionario (⏱️ 12 min)
**Objetivo:** Convertir la lista de estudiantes en un Dictionary<int, Estudiante>
- Key = Id del estudiante
- Value = objeto Estudiante completo

```csharp
// TU CÓDIGO AQUÍ:
Dictionary<int, Estudiante> diccionarioEstudiantes = // ... usa ToDictionary()

Console.WriteLine($"\n📌 EJERCICIO 7: Diccionario creado con {diccionarioEstudiantes.Count} elementos");

// Prueba de acceso rápido:
if (diccionarioEstudiantes.ContainsKey(3))
{
    Console.WriteLine($"Acceso directo al estudiante 3: {diccionarioEstudiantes[3].Nombre}");
}
```

**💡 Pista:** `ToDictionary(e => key, e => value)`

---

### Ejercicio 8: Agrupar con GroupBy (⏱️ 15 min)
**Objetivo:** Agrupar estudiantes por Curso y mostrar cuántos hay en cada uno

```csharp
// TU CÓDIGO AQUÍ:
var estudiantesPorCurso = // ... usa GroupBy()

Console.WriteLine($"\n📌 EJERCICIO 8: Estudiantes agrupados por curso");
foreach (var grupo in estudiantesPorCurso)
{
    Console.WriteLine($"\n{grupo.Key}: {grupo.Count()} estudiantes");
    foreach (var est in grupo)
    {
        Console.WriteLine($"  - {est.Nombre}");
    }
}
```

**💡 Pista:** `GroupBy(e => e.Propiedad)` devuelve `IGrouping<TKey, TElement>`

---

## NIVEL 4: DESAFÍOS 🔥

### Ejercicio 9: Consulta Compleja (⏱️ 20 min)
**Objetivo:** Obtener el TOP 3 de mejores calificaciones de estudiantes mayores de edad, 
mostrando solo {Nombre, Edad, Calificacion}

```csharp
// TU CÓDIGO AQUÍ:
var top3 = // ... combina Where(), OrderByDescending(), Take(), Select()

Console.WriteLine($"\n📌 EJERCICIO 9: TOP 3 mejores estudiantes mayores de edad");
foreach (var est in top3)
{
    Console.WriteLine($"{est.Nombre} - {est.Edad} años - Nota: {est.Calificacion}");
}
```

**💡 Pista:** Encadena los métodos en el orden lógico

---

### Ejercicio 10: Diccionario Avanzado (⏱️ 25 min)
**Objetivo:** Crear un Dictionary donde:
- Key = Curso
- Value = Promedio de calificaciones de ese curso

Luego encuentra el curso con mejor promedio.

```csharp
// TU CÓDIGO AQUÍ:
Dictionary<string, decimal> promediosPorCurso = // ... combina GroupBy() con ToDictionary()

Console.WriteLine($"\n📌 EJERCICIO 10: Promedios por curso");
foreach (var kvp in promediosPorCurso)
{
    Console.WriteLine($"{kvp.Key}: {kvp.Value:F2}");
}

// Bonus: encuentra el mejor curso
var mejorCurso = // ... usa OrderByDescending() sobre el diccionario
Console.WriteLine($"\n🏆 Mejor curso: {mejorCurso.Key} con promedio {mejorCurso.Value:F2}");
```

---

## ✅ CHECKLIST DE PROGRESO

Marca cuando completes cada ejercicio:

- [ ] Ejercicio 1: Filtrado básico
- [ ] Ejercicio 2: Proyección simple
- [ ] Ejercicio 3: Búsqueda específica
- [ ] Ejercicio 4: Filtrar y ordenar
- [ ] Ejercicio 5: Proyección compleja
- [ ] Ejercicio 6: Agregaciones
- [ ] Ejercicio 7: Crear diccionario
- [ ] Ejercicio 8: Agrupar con GroupBy
- [ ] Ejercicio 9: Consulta compleja
- [ ] Ejercicio 10: Diccionario avanzado

---

## 📊 MÉTRICAS DE ÉXITO

**Día 1-2:** Completa ejercicios 1-6
**Día 3-4:** Completa ejercicios 7-8
**Día 5-7:** Completa ejercicios 9-10 + repite del 1-6 SIN mirar soluciones

**Meta de la semana:** Poder resolver cualquier ejercicio del 1-6 en menos de 5 minutos cada uno.

---

## 🎯 PRÓXIMO PASO

Cuando termines los 10 ejercicios, **borra el código de tus soluciones** y resuélvelos de nuevo 
al día siguiente. La segunda vez deberías tardar 50% menos.

**Recuerda:** No se trata de resolverlos UNA vez, sino de poder resolverlos SIN pensar.
