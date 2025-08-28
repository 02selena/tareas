
using System;
using System.Collections.Generic;

class Traductor
{
    static void Main()
    {
        // Diccionario inicial inglés -> español
        Dictionary<string, string> diccionario = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {"time", "tiempo"},
            {"person", "persona"},
            {"year", "año"},
            {"way", "camino"},
            {"day", "día"},
            {"thing", "cosa"},
            {"man", "hombre"},
            {"world", "mundo"},
            {"life", "vida"},
            {"hand", "mano"},
            {"part", "parte"},
            {"child", "niño"},
            {"eye", "ojo"},
            {"woman", "mujer"},
            {"place", "lugar"},
            {"work", "trabajo"},
            {"week", "semana"},
            {"case", "caso"},
            {"point", "punto"},
            {"government", "gobierno"},
            {"company", "empresa"}
        };

       int opcion = -1;
       
        // Valor inicial que no es 0
        do
        {
            Console.WriteLine("\n==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            // Uso de ! para evitar warning CS8600
            string? entrada = Console.ReadLine();
            if (entrada == null)
            {
                Console.WriteLine("Entrada inválida. Intente de nuevo.");
                continue;
            }

            // Convertir a entero
            if (!int.TryParse(entrada, out opcion))
            {
                Console.WriteLine("Debe ingresar un número válido.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    TraducirFrase(diccionario);
                    break;
                case 2:
                    AgregarPalabra(diccionario);
                    break;
                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción inválida. Intente de nuevo.");
                    break;
            }

        } while (opcion != 0);
        
    }

    static void TraducirFrase(Dictionary<string, string> diccionario)
    {
        Console.Write("\nIngrese la frase a traducir: ");
        string? frase = Console.ReadLine();
        if (frase == null) 
        {
            Console.WriteLine("No se ingresó ninguna frase.");
            return;
        }

        string[] palabras = frase.Split(' ', StringSplitOptions.None);
        for (int i = 0; i < palabras.Length; i++)
        {
            // Limpiamos signos de puntuación básicos
            string palabraLimpia = palabras[i].Trim(',', '.', ';', ':', '!', '?');
            if (diccionario.ContainsKey(palabraLimpia.ToLower()))
            {
                // Conservamos la puntuación al final
                string signo = palabras[i].Substring(palabraLimpia.Length);
                palabras[i] = diccionario[palabraLimpia.ToLower()] + signo;
            }
        }
        string traduccion = string.Join(" ", palabras);
        Console.WriteLine("Traducción parcial: " + traduccion);
    }

    static void AgregarPalabra(Dictionary<string, string> diccionario)
    {
        Console.Write("\nIngrese la palabra en inglés: ");
        string? ingles = Console.ReadLine();
        Console.Write("Ingrese la traducción al español: ");
        string? espanol = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(ingles) || string.IsNullOrWhiteSpace(espanol))
        {
            Console.WriteLine("Palabra o traducción inválida.");
            return;
        }

        if (!diccionario.ContainsKey(ingles.ToLower()))
        {
            diccionario.Add(ingles.ToLower(), espanol);
            Console.WriteLine("Palabra agregada correctamente.");
        }
        else
        {
            Console.WriteLine("La palabra ya existe en el diccionario.");
        }
    }
}
