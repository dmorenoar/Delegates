# Delegates en C#

## Què és un delegate?

Un **delegate** és una variable que guarda un mètode. En lloc de guardar un número o un text, guardes una funció.

Pensa-hi així: igual que una variable `int` pot guardar el número `5`, un delegate pot guardar el mètode `ConvertToInt`.
```csharp
// Primer definim el "tipus" de delegate (a Utils.cs)
public delegate int StrToInt(string s);
// Això vol dir: "qualsevol mètode que rebi un string i retorni un int"

// Després l'utilitzem (a Program.cs)
StrToInt firstAction = Utils.ConvertToInt;
StrToInt secondAction = Utils.GetStringLength;

Console.WriteLine(firstAction("10") + 2);   // → 12
Console.WriteLine(secondAction("Hola"));     // → 4
```

> Nota: quan assignem el mètode a la variable, **no posem parèntesis**. Escrivim `Utils.ConvertToInt`, no `Utils.ConvertToInt()`. Els parèntesis executen el mètode; sense ells, simplement el guardem.

---

## Per què és útil?

- Pots canviar el comportament d'una funció en temps d'execució.
- Pots passar mètodes com a paràmetres.
- Fa el codi més flexible i reutilitzable.
```csharp
// Process no sap exactament què farà, depèn del delegate que li passem
public static int Process(string s, StrToInt action)
{
    return action(s);
}

Console.WriteLine(Utils.Process("20", firstAction));   // → 20
Console.WriteLine(Utils.Process("Hola", secondAction)); // → 4
```

---

## Tres maneres d'escriure el mateix

Totes tres fan exactament el mateix: guardar la funcionalitat "retorna la longitud del string".
```csharp
// 1. Mètode normal (definit a la classe)
StrToInt normalAction = GetStringLength;

// 2. Mètode anònim (funció sense nom, escrita en el moment)
StrToInt anonymousAction = delegate (string s) { return s.Length; };

// 3. Expressió lambda (la forma més curta i moderna)
StrToInt lambdaAction = s => s.Length;
```

---

## Single cast vs Multicast

### Single cast
Un delegate que apunta a **un sol mètode**.
```csharp
StrToInt firstAction = Utils.ConvertToInt; // apunta a un mètode
```

### Multicast
Un delegate que apunta a **múltiples mètodes**. Quan s'executa, els crida tots en ordre.
```csharp
DisplaySomething showParEImpar  = x => Console.WriteLine(x % 2 == 0 ? "parell" : "imparell");
DisplaySomething showBinari     = x => Console.WriteLine(Convert.ToString(x, 2));
DisplaySomething showEstrelles  = x => Console.WriteLine(new string('*', x));

// Combinem els tres amb +
DisplaySomething multicast = showParEImpar + showBinari + showEstrelles;
multicast(10);
// → "parell"
// → "1010"
// → "**********"
```

**Exemple pràctic en un videojoc:**
```csharp
// Quan el jugador rep dany, fan falta moltes coses alhora
onPlayerDamaged += MostrarTextDany;
onPlayerDamaged += ReproduirSoGolpe;
onPlayerDamaged += ReduirVida;
// Una sola crida → tres accions
```

---

## Delegates genèrics de .NET

.NET ja inclou delegates predefinits per als casos més habituals. Així no cal definir-ne de nous cada vegada.

### `Action<T>` — quan el mètode no retorna res (void)
```csharp
Action<int> mostrarParOImpar = x => Console.WriteLine(x % 2 == 0 ? "parell" : "imparell");
mostrarParOImpar(10); // → "parell"

Action<int, string> mostrarDades = (x, s) => Console.WriteLine($"Número: {x}, Text: {s}");
mostrarDades(10, "Hola"); // → "Número: 10, Text: Hola"
```

### `Func<T, TResult>` — quan el mètode retorna un valor

L'últim tipus genèric és sempre el tipus de retorn.
```csharp
Func<string, int> longitudText = x => x.Length;
Console.WriteLine(longitudText("Hola")); // → 4
```

### `Predicate<T>` — quan el mètode retorna `true` o `false`
```csharp
Predicate<int> esParell = x => x % 2 == 0;
Console.WriteLine(esParell(10)); // → True
Console.WriteLine(esParell(7));  // → False
```

---

## Resum ràpid

| Tipus | Retorna valor? | Paràmetres? | Exemple d'ús |
|---|---|---|---|
| `Action<T>` | No (void) | Sí | Mostrar dades per pantalla |
| `Func<T, TResult>` | Sí | Sí | Transformar o calcular dades |
| `Predicate<T>` | Sí (bool) | 1 | Comprovar si alguna cosa és certa |
| Delegate propi | Qualsevol | Qualsevol | Casos especials o multicast |

---

## Consell final

Quan vegis `=>` en C#, és una **expressió lambda**: una funció petita escrita de manera molt compacta. És equivalent a escriure un mètode sencer, però en una sola línia.
```csharp
// Aquestes dues coses fan el mateix:
public static int GetLength(string s) { return s.Length; }

Func<string, int> getLength = s => s.Length;
```
