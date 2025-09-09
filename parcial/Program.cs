using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

// EJERCICIO 1: CALCULADORA DE PROMEDIO
class CalculadoraPromedio
{
    public static void Ejecutar()
    {
        Console.WriteLine("=== Calculadora de Promedio de Calificaciones ===");

        int cantidadNotas = SolicitarCantidadNotas();
        double[] notas = SolicitarNotas(cantidadNotas);
        CalcularResultados(notas);
    }

    private static int SolicitarCantidadNotas()
    {
        int cantidad;
        while (true)
        {
            Console.Write("Ingrese la cantidad de calificaciones a procesar: ");
            if (int.TryParse(Console.ReadLine(), out cantidad) && cantidad > 0)
                return cantidad;
            Console.WriteLine("Ingrese un número entero válido mayor a 0.");
        }
    }

    private static double[] SolicitarNotas(int cantidad)
    {
        double[] notas = new double[cantidad];
        for (int i = 0; i < cantidad; i++)
        {
            while (true)
            {
                Console.Write($"Ingrese la calificación #{i + 1} (0 - 10): ");
                if (double.TryParse(Console.ReadLine(), out double nota) && nota >= 0 && nota <= 10)
                {
                    notas[i] = nota;
                    break;
                }
                Console.WriteLine("Calificación inválida. Debe estar entre 0 y 10.");
            }
        }
        return notas;
    }

    private static void CalcularResultados(double[] notas)
    {
        double suma = 0;
        double max = notas[0];
        double min = notas[0];

        foreach (double nota in notas)
        {
            suma += nota;
            if (nota > max) max = nota;
            if (nota < min) min = nota;
        }

        double promedio = suma / notas.Length;

        Console.WriteLine("\n=== Resultados ===");
        Console.WriteLine($"Promedio: {promedio:F2}");
        Console.WriteLine($"Nota más alta: {max}");
        Console.WriteLine($"Nota más baja: {min}");

        Console.WriteLine(promedio >= 7 ? " El estudiante APROBÓ." : " El estudiante REPROBÓ.");
    }
}

// EXPLICACIÓN EJERCICIO 1:
/*
DIFERENCIA ENTRE int.Parse(), int.TryParse() Y TryParse():

• int.Parse(): Convierte una cadena a entero pero LANZA UNA EXCEPCIÓN si la conversión falla.
  Ejemplo: int.Parse("abc") → Lanza FormatException

• int.TryParse(): Intenta convertir y retorna un booleano indicando éxito, SIN LANZAR EXCEPCIONES.
  Ejemplo: int.TryParse("abc", out int num) → retorna false, num = 0

• TryParse(): Método genérico disponible para diferentes tipos (double.TryParse, decimal.TryParse, etc.)

¿CUÁL ES MÁS RECOMENDABLE?
int.TryParse() es más recomendable para validar entrada del usuario porque:
1. No detiene la ejecución con excepciones
2. Permite manejar errores de forma elegante
3. Es más seguro y eficiente

EJEMPLOS PRÁCTICOS:

// int.Parse() - PELIGROSO
try {
    int numero = int.Parse("abc"); 
} catch {
    Console.WriteLine("Error");
}

// int.TryParse() - RECOMENDADO
if (int.TryParse("123", out int numero)) {
    Console.WriteLine($"Número válido: {numero}"); 
} else {
    Console.WriteLine("Entrada inválida"); // Manejo seguro
}
*/

// EJERCICIO 2: GESTOR DE INVENTARIO

class Producto
{
    public string Nombre { get; set; }
    private decimal precio;
    private int cantidad;

    public decimal Precio
    {
        get => precio;
        set => precio = value >= 0 ? value : throw new ArgumentException("Precio no puede ser negativo");
    }

    public int Cantidad
    {
        get => cantidad;
        set => cantidad = value >= 0 ? value : throw new ArgumentException("Cantidad no puede ser negativa");
    }

    public decimal ValorTotal => Precio * Cantidad;

    public Producto(string nombre, decimal precio, int cantidad)
    {
        Nombre = nombre;
        Precio = precio;
        Cantidad = cantidad;
    }
}

class GestorInventario
{
    private static List<Producto> inventario = new List<Producto>();

    public static void Ejecutar()
    {
        bool salir = false;
        while (!salir)
        {
            MostrarMenu();
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": AgregarProducto(); break;
                case "2": BuscarProducto(); break;
                case "3": MostrarProductos(); break;
                case "4": CalcularValorTotal(); break;
                case "5": salir = true; break;
                default: Console.WriteLine("Opción no válida."); break;
            }
        }
    }

    private static void MostrarMenu()
    {
        Console.WriteLine("\n=== Menú de Inventario ===");
        Console.WriteLine("1. Agregar producto");
        Console.WriteLine("2. Buscar producto por nombre");
        Console.WriteLine("3. Mostrar todos los productos");
        Console.WriteLine("4. Calcular valor total del inventario");
        Console.WriteLine("5. Salir");
        Console.Write("Seleccione una opción: ");
    }

    private static void AgregarProducto()
    {
        Console.Write("Nombre del producto: ");
        string nombre = Console.ReadLine();

        decimal precio = SolicitarDecimal("Precio: ", "Precio inválido");
        int cantidad = SolicitarEntero("Cantidad: ", "Cantidad inválida");

        inventario.Add(new Producto(nombre, precio, cantidad));
        Console.WriteLine("✅ Producto agregado correctamente.");
    }

    private static decimal SolicitarDecimal(string mensaje, string error)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (decimal.TryParse(Console.ReadLine(), out decimal valor) && valor >= 0)
                return valor;
            Console.WriteLine(error);
        }
    }

    private static int SolicitarEntero(string mensaje, string error)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out int valor) && valor >= 0)
                return valor;
            Console.WriteLine(error);
        }
    }

    private static void BuscarProducto()
    {
        Console.Write("Ingrese el nombre del producto a buscar: ");
        string nombre = Console.ReadLine();

        var productos = inventario.Where(p =>
            p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

        if (productos.Any())
        {
            foreach (var p in productos)
            {
                Console.WriteLine($" {p.Nombre} |  ${p.Precio} |  {p.Cantidad} |  ${p.ValorTotal}");
            }
        }
        else
        {
            Console.WriteLine(" Producto no encontrado.");
        }
    }

    private static void MostrarProductos()
    {
        if (!inventario.Any())
        {
            Console.WriteLine(" No hay productos en el inventario.");
            return;
        }

        Console.WriteLine("\n=== LISTA DE PRODUCTOS ===");
        foreach (var p in inventario)
        {
            Console.WriteLine($" {p.Nombre} |  ${p.Precio} |  {p.Cantidad} |  ${p.ValorTotal}");
        }
    }

    private static void CalcularValorTotal()
    {
        decimal total = inventario.Sum(p => p.ValorTotal);
        Console.WriteLine($" Valor total del inventario: ${total:F2}");
    }
}

// EXPLICACIÓN EJERCICIO 2:
/*
EN ESTE EJERCICIO DEL INVENTARIO USAMOS LA CLASE 'Producto' CON PROPIEDADES Y UNA PROPIEDAD CALCULADA.

1. ¿Qué son las propiedades automáticas en C#?
   - Son una forma simplificada de declarar propiedades sin crear un campo privado explícito.
   - Ejemplo:
       public string Nombre { get; set; }
     Esto crea automáticamente un campo interno y permite leer (get) o escribir (set) el valor.

2. ¿Cuál es la diferencia entre un campo y una propiedad?
   - Campo (Field): variable que almacena datos directamente.
       Ejemplo: private decimal precio;
   - Propiedad (Property): miembro que controla acceso a los campos, puede incluir lógica de validación.
       Ejemplo:
           public decimal Precio {
               get { return precio; }
               set {
                   if (value < 0) throw new ArgumentException("No puede ser negativo");
                   precio = value;
               }
           }

3. ¿Qué ventajas tiene usar get y set en las propiedades?
   - Encapsulamiento: protege los datos internos.
   - Validación: permite controlar los valores asignados.
   - Flexibilidad: se puede cambiar la implementación interna sin afectar el código externo.
   - Seguridad: evita asignaciones inválidas.

4. ¿Cómo funciona la propiedad calculada ValorTotal => Precio * Cantidad?
   - Es de solo lectura, calcula el valor automáticamente al acceder.
   - No almacena datos, hace la multiplicación Precio * Cantidad en el momento.
   - Sintaxis:
       public decimal ValorTotal => Precio * Cantidad;
*/


// EJERCICIO 3: CONVERSOR DE NÚMEROS A PALABRAS

class ConversorNumeros
{
    private static readonly string[] unidades = {
        "cero", "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve"
    };

    private static readonly string[] decenasEspeciales = {
        "diez", "once", "doce", "trece", "catorce", "quince", "dieciséis",
        "diecisiete", "dieciocho", "diecinueve"
    };

    private static readonly string[] decenas = {
        "", "", "veinte", "treinta", "cuarenta", "cincuenta",
        "sesenta", "setenta", "ochenta", "noventa"
    };

    private static readonly string[] centenas = {
        "", "ciento", "doscientos", "trescientos", "cuatrocientos", "quinientos",
        "seiscientos", "setecientos", "ochocientos", "novecientos"
    };

    public static void Ejecutar()
    {
        Console.WriteLine("=== Conversor de Números a Palabras ===");

        while (true)
        {
            Console.Write("Ingrese un número (1-999) o 0 para salir: ");
            if (!int.TryParse(Console.ReadLine(), out int numero))
            {
                Console.WriteLine(" Número inválido");
                continue;
            }

            if (numero == 0) break;

            if (numero < 1 || numero > 999)
            {
                Console.WriteLine(" El número debe estar entre 1 y 999");
                continue;
            }

            string resultado = ConvertirNumero(numero);
            Console.WriteLine($"{numero} = \"{resultado}\"");
        }
    }

    private static string ConvertirNumero(int numero)
    {
        if (numero == 100) return "cien";

        int centena = numero / 100;
        int resto = numero % 100;
        int decena = resto / 10;
        int unidad = resto % 10;

        string resultado = "";

       
        if (centena > 0)
            resultado += centenas[centena] + " ";

        if (resto >= 10 && resto <= 19)
        {
            resultado += decenasEspeciales[resto - 10];
        }
        else if (resto >= 20 && resto <= 29)
        {
            resultado += decena == 2 ? "veinti" + unidades[unidad] : "";
        }
        else
        {
            if (decena > 1)
                resultado += decenas[decena];

            if (decena > 1 && unidad > 0)
                resultado += " y ";

            if (unidad > 0 || resto == 0)
                resultado += unidades[unidad];
        }

        return resultado.Trim();
    }
}

// EXPLICACIÓN EJERCICIO 3:
/*
OPERADOR MÓDULO (%) EN C#:

1. ¿Cómo funciona?
   - Devuelve el residuo de una división entera.
   - Ejemplo: 157 % 100 = 57 (porque 157 ÷ 100 = 1 con residuo 57)

2. ¿Por qué es útil para separar unidades, decenas y centenas?
   - Permite extraer cada dígito de un número de forma sencilla.
   - Ejemplo con 157:
       - Centenas: numero / 100 → 157 / 100 = 1
       - Residuo: numero % 100 → 157 % 100 = 57
       - Decenas: resto / 10 → 57 / 10 = 5
       - Unidades: resto % 10 → 57 % 10 = 7

3. Algoritmo para convertir 157 a "ciento cincuenta y siete":
   1. Separar centenas: 157 / 100 = 1 → "ciento"
   2. Obtener residuo: 157 % 100 = 57
   3. Separar decenas: 57 / 10 = 5 → "cincuenta"
   4. Separar unidades: 57 % 10 = 7 → "siete"
   5. Combinar palabras: "ciento" + " cincuenta" + " y " + "siete"

4. Otros problemas que se pueden resolver usando aritmética modular:
   - Determinar si un número es par o impar: numero % 2 == 0 → par
   - Ciclos o rotaciones de arrays: índice % tamañoArray
   - Validación de números (ej. ISBN, tarjetas de crédito)
   - Hash functions y criptografía
   - Agrupación de elementos en categorías

Ejemplos prácticos:
- 23 % 10 = 3 (último dígito)
- 100 % 33 = 1 (residuo de la división)
- 15 % 4 = 3 (residuo de 15 ÷ 4)
*/


// EJERCICIO 4: ANALIZADOR DE TEXTO

class AnalizadorTexto
{
    public static void Ejecutar()
    {
        Console.WriteLine("=== Analizador de Texto ===");
        Console.WriteLine("Ingrese el texto a analizar:");
        string texto = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(texto))
        {
            Console.WriteLine(" Texto vacío");
            return;
        }

        AnalizarTexto(texto);
    }

    private static void AnalizarTexto(string texto)
    {
       
        int caracteresConEspacios = texto.Length;
        int caracteresSinEspacios = texto.Replace(" ", "").Length;
        int palabras = ContarPalabras(texto);
        int oraciones = ContarOraciones(texto);

        Console.WriteLine("\n=== ESTADÍSTICAS DEL TEXTO ===");
        Console.WriteLine($"Caracteres (con espacios): {caracteresConEspacios}");
        Console.WriteLine($"Caracteres (sin espacios): {caracteresSinEspacios}");
        Console.WriteLine($"Palabras: {palabras}");
        Console.WriteLine($"Oraciones: {oraciones}");

        var palabrasArray = ExtraerPalabras(texto);
        if (palabrasArray.Any())
        {
            string palabraMasLarga = palabrasArray.OrderByDescending(p => p.Length).First();
            string palabraMasCorta = palabrasArray.OrderBy(p => p.Length).First();
            Console.WriteLine($"Palabra más larga: '{palabraMasLarga}' ({palabraMasLarga.Length} letras)");
            Console.WriteLine($"Palabra más corta: '{palabraMasCorta}' ({palabraMasCorta.Length} letras)");
        }

     
        AnalizarVocales(texto);

        AnalizarIniciales(palabrasArray);
    }

    private static int ContarPalabras(string texto)
    {
        return Regex.Matches(texto, @"\b\w+\b").Count;
    }

    private static int ContarOraciones(string texto)
    {
        return Regex.Matches(texto, @"[.!?]+").Count;
    }

    private static string[] ExtraerPalabras(string texto)
    {
        return Regex.Matches(texto.ToLower(), @"\b\w+\b")
                   .Select(m => m.Value)
                   .ToArray();
    }

    private static void AnalizarVocales(string texto)
    {
        texto = texto.ToLower();
        char[] vocales = { 'a', 'e', 'i', 'o', 'u' };

        Console.WriteLine("\n=== FRECUENCIA DE VOCALES ===");
        foreach (char vocal in vocales)
        {
            int count = texto.Count(c => c == vocal);
            Console.WriteLine($"{char.ToUpper(vocal)}: {count}");
        }
    }

    private static void AnalizarIniciales(string[] palabras)
    {
        var iniciales = palabras
            .Where(p => p.Length > 0)
            .GroupBy(p => p[0])
            .OrderBy(g => g.Key);

        Console.WriteLine("\n=== PALABRAS POR LETRA INICIAL ===");
        foreach (var grupo in iniciales)
        {
            Console.WriteLine($"{char.ToUpper(grupo.Key)}: {grupo.Count()} palabras");
        }
    }
}

// EXPLICACIÓN EJERCICIO 4:
/*
TIPOS POR VALOR VS TIPOS POR REFERENCIA:

1. Tipos por valor (Value Types):
   - Se almacenan en la pila (stack)
   - Contienen directamente sus datos
   - Al asignar a otra variable, se copia el valor completo
   - Ejemplos: int, double, decimal, bool, struct, enum

2. Tipos por referencia (Reference Types):
   - Se almacenan en el montón (heap)
   - Contienen una referencia a los datos
   - Al asignar a otra variable, se copia la referencia, no los datos
   - Ejemplos: string, class, array, interface, delegate

Por qué usar decimal para precios:
- Decimal tiene precisión exacta (128 bits), ideal para dinero
- Double tiene precisión aproximada (64 bits), mejor para cálculos científicos
- Ejemplo:
    double a = 0.1 + 0.2; // 0.30000000000000004
    decimal b = 0.1m + 0.2m; // 0.3 exacto

Qué sucede en memoria con un array de 1000 elementos:
- Se reserva memoria contigua en el heap
- Para tipos por valor: se crean 1000 instancias del tipo
- Para tipos por referencia: se crean 1000 referencias (inicialmente null)
- El Garbage Collector gestiona la liberación de memoria automáticamente

Cuándo se libera la memoria de variables locales:
- Variables en stack: se liberan automáticamente al salir del método
- Objetos en heap: se liberan cuando el Garbage Collector detecta que no hay referencias
*/


// EJERCICIO 5: JUEGO DE ADIVINANZA MEJORADO

enum Dificultad { Facil = 1, Normal, Dificil }
enum EstadoAdivinanza { MuyBajo, Bajo, Alto, MuyAlto, Correcto }

class JuegoAdivinanza
{
    private static List<int> mejoresPuntuaciones = new List<int>();
    private static Random random = new Random();

    public static void Ejecutar()
    {
        Console.WriteLine("🎯 JUEGO DE ADIVINANZA MEJORADO 🎯");

        while (true)
        {
            MostrarMenuPrincipal();
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": JugarPartida(); break;
                case "2": MostrarEstadisticas(); break;
                case "3": return;
                default: Console.WriteLine("Opción inválida"); break;
            }
        }
    }

    private static void MostrarMenuPrincipal()
    {
        Console.WriteLine("\n=== MENÚ PRINCIPAL ===");
        Console.WriteLine("1. Jugar partida");
        Console.WriteLine("2. Ver estadísticas");
        Console.WriteLine("3. Salir");
        Console.Write("Seleccione: ");
    }

    private static void JugarPartida()
    {
        Dificultad dificultad = SeleccionarDificultad();
        int numeroSecreto = GenerarNumero(dificultad);
        int intentos = 0;
        bool adivinado = false;

        Console.WriteLine($"\n Adivina el número entre 1-{GetMaximo(dificultad)}");

        while (!adivinado)
        {
            Console.Write("Tu intento: ");
            if (!int.TryParse(Console.ReadLine(), out int intento))
            {
                Console.WriteLine(" Número inválido");
                continue;
            }

            intentos++;
            var estado = EvaluarIntento(intento, numeroSecreto);

            if (estado == EstadoAdivinanza.Correcto)
            {
                adivinado = true;
                Console.WriteLine($" ¡Correcto! en {intentos} intentos");
                mejoresPuntuaciones.Add(intentos);
            }
            else
            {
                MostrarPista(estado);
            }
        }
    }

    private static Dificultad SeleccionarDificultad()
    {
        Console.WriteLine("\n=== DIFICULTAD ===");
        Console.WriteLine("1. Fácil (1-50)");
        Console.WriteLine("2. Normal (1-100)");
        Console.WriteLine("3. Difícil (1-200)");

        while (true)
        {
            Console.Write("Seleccione: ");
            if (Enum.TryParse(Console.ReadLine(), out Dificultad dificultad) &&
                Enum.IsDefined(typeof(Dificultad), dificultad))
                return dificultad;
            Console.WriteLine(" Dificultad inválida");
        }
    }

    private static int GenerarNumero(Dificultad dificultad)
    {
        return random.Next(1, GetMaximo(dificultad) + 1);
    }

    private static int GetMaximo(Dificultad dificultad) => dificultad switch
    {
        Dificultad.Facil => 50,
        Dificultad.Normal => 100,
        Dificultad.Dificil => 200,
        _ => 100
    };

    private static EstadoAdivinanza EvaluarIntento(int intento, int secreto)
    {
        if (intento == secreto) return EstadoAdivinanza.Correcto;

        int diferencia = Math.Abs(intento - secreto);
        bool esBajo = intento < secreto;

        return (diferencia, esBajo) switch
        {
            ( >= 20, true) => EstadoAdivinanza.MuyBajo,
            ( >= 20, false) => EstadoAdivinanza.MuyAlto,
            (_, true) => EstadoAdivinanza.Bajo,
            (_, false) => EstadoAdivinanza.Alto
        };
    }

    private static void MostrarPista(EstadoAdivinanza estado)
    {
        string mensaje = estado switch
        {
            EstadoAdivinanza.MuyBajo => " MUY BAJO",
            EstadoAdivinanza.Bajo => "⬇️ BAJO",
            EstadoAdivinanza.Alto => "⬆️ ALTO",
            EstadoAdivinanza.MuyAlto => " MUY ALTO",
            _ => ""
        };
        Console.WriteLine(mensaje);
    }

    private static void MostrarEstadisticas()
    {
        if (!mejoresPuntuaciones.Any())
        {
            Console.WriteLine(" No hay estadísticas aún");
            return;
        }

        Console.WriteLine("\n=== ESTADÍSTICAS ===");
        Console.WriteLine($"Mejor puntuación: {mejoresPuntuaciones.Min()} intentos");
        Console.WriteLine($"Peor puntuación: {mejoresPuntuaciones.Max()} intentos");
        Console.WriteLine($"Promedio: {mejoresPuntuaciones.Average():F1} intentos");
        Console.WriteLine($"Partidas jugadas: {mejoresPuntuaciones.Count}");

        Console.WriteLine("\n🏆 MEJORES PUNTUACIONES:");
        foreach (var puntuacion in mejoresPuntuaciones.OrderBy(p => p).Take(5))
        {
            Console.WriteLine($"- {puntuacion} intentos");
        }
    }
}

// EXPLICACIÓN EJERCICIO 5:
/*
ENUMERACIONES (enum) EN C#:

1. Qué son:
   - Tipos que definen un conjunto de constantes con nombre.
   - Ejemplo: enum Dificultad { Facil, Normal, Dificil }

2. Cuándo usarlas:
   - Conjunto limitado de valores posibles
   - Ventajas: legibilidad, validación en tiempo de compilación, seguridad de tipos

Diferencia entre switch statement y switch expression:

1. Switch statement (tradicional):
   - Evalúa un valor y ejecuta código correspondiente
   - Requiere 'break' para salir de cada caso
   - Permite múltiples líneas de código en cada case
   - Ejemplo:
       switch (dificultad) {
           case Dificultad.Facil:
               maximo = 50;
               break;
           case Dificultad.Normal:
               maximo = 100;
               break;
           case Dificultad.Dificil:
               maximo = 150;
               break;
           default:
               maximo = 100;
               break;
       }

2. Switch expression (C# 8.0+):
   - Sintaxis concisa y moderna
   - Retorna un valor directamente, sin 'break'
   - Ideal para asignaciones simples
   - Ejemplo:
       int maximo = dificultad switch {
           Dificultad.Facil => 50,
           Dificultad.Normal => 100,
           Dificultad.Dificil => 150,
           _ => 100
       };

Ventajas switch expression:
- Sintaxis más limpia
- Retorna valores directamente
- Evita errores por olvidar 'break'
- Soporta pattern matching avanzado

PREGUNTAS FINALES:

1. ¿Cuál es la diferencia entre tipos por valor y tipos por referencia?
   - Tipos por valor: se almacenan en stack, copia completa, ej. int, struct
   - Tipos por referencia: se almacenan en heap, copia de referencia, ej. class, string

2. ¿Por qué usar decimal para precios en lugar de double?
   - Decimal: precisión exacta, ideal para dinero
   - Double: precisión aproximada, mejor para cálculos científicos

3. ¿Qué sucede en memoria cuando se crea un array de 1000 elementos?
   - Memoria contigua en heap
   - Tipos por valor: 1000 instancias
   - Tipos por referencia: 1000 referencias (null inicialmente)

4. ¿Cuándo se libera la memoria ocupada por las variables locales?
   - Stack: automática al salir del método
   - Heap: Garbage Collector libera cuando no hay referencias

5. ¿Qué significa que un método sea estático?
   - Pertenece a la clase, no a instancias
   - No puede usar "this"
   - Útil para funciones que no dependen del estado del objeto

6. ¿Cuándo es apropiado usar métodos estáticos vs. métodos de instancia?
   - Static: funciones independientes del estado del objeto, ej. Math.Sqrt()
   - Instance: métodos que usan o modifican datos del objeto

7. ¿Por qué Main() debe ser estático?
   - Es el punto de entrada del programa antes de crear instancias

8. ¿Qué limitaciones tienen los métodos estáticos?
   - No pueden acceder a miembros de instancia
   - No pueden ser virtual, abstract ni override
   - No pueden usar "this"
*/


// PROGRAMA PRINCIPAL

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SISTEMA DE EJERCICIOS C# ===");

        while (true)
        {
            Console.WriteLine("\nSeleccione el ejercicio:");
            Console.WriteLine("1. Calculadora de Promedios");
            Console.WriteLine("2. Gestor de Inventario");
            Console.WriteLine("3. Conversor de Números");
            Console.WriteLine("4. Analizador de Texto");
            Console.WriteLine("5. Juego de Adivinanza");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1": CalculadoraPromedio.Ejecutar(); break;
                case "2": GestorInventario.Ejecutar(); break;
                case "3": ConversorNumeros.Ejecutar(); break;
                case "4": AnalizadorTexto.Ejecutar(); break;
                case "5": JuegoAdivinanza.Ejecutar(); break;
                case "0": return;
                default: Console.WriteLine("Opción inválida"); break;
            }
        }
    }
}

