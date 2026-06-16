using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

class Program
{
    private static readonly string archivoTareas = "tareas.json";
    private static List<Tarea> tareas = new();

    static void Main()
    {
        CargarTareas();
        
        bool salir = false;
        while (!salir)
        {
            MostrarMenu();
            string opcion = Console.ReadLine()?.ToUpper() ?? "";

            switch (opcion)
            {
                case "1":
                    AgregarTarea();
                    break;
                case "2":
                    MarcarCompletada();
                    break;
                case "3":
                    VerPendientes();
                    break;
                case "4":
                    GuardarTareas();
                    salir = true;
                    Console.WriteLine("¡Hasta luego! Tareas guardadas.");
                    break;
                default:
                    Console.WriteLine("Opción inválida.\n");
                    break;
            }
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine("\n=== GESTOR DE TAREAS ===");
        Console.WriteLine("1. Agregar tarea");
        Console.WriteLine("2. Marcar como completada");
        Console.WriteLine("3. Ver tareas pendientes");
        Console.WriteLine("4. Salir");
        Console.Write("Selecciona una opción: ");
    }

    static void AgregarTarea()
    {
        Console.Write("\nIngresa el título de la tarea: ");
        string titulo = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(titulo))
        {
            Console.WriteLine("El título no puede estar vacío.");
            return;
        }

        Console.Write("Ingresa la fecha límite (formato: yyyy-MM-dd): ");
        string fechaInput = Console.ReadLine() ?? "";

        if (!DateTime.TryParse(fechaInput, out DateTime fechaLimite))
        {
            Console.WriteLine("Formato de fecha inválido.");
            return;
        }

        if (fechaLimite < DateTime.Now.Date)
        {
            Console.WriteLine("La fecha no puede ser en el pasado.");
            return;
        }

        tareas.Add(new Tarea
        {
            Titulo = titulo,
            FechaLimite = fechaLimite,
            EsCompletada = false
        });

        Console.WriteLine($" Tarea '{titulo}' agregada exitosamente.");
    }

    static void MarcarCompletada()
    {
        var pendientes = tareas.Where(t => !t.EsCompletada).ToList();

        if (pendientes.Count == 0)
        {
            Console.WriteLine("\nNo hay tareas pendientes.");
            return;
        }

        Console.WriteLine("\n=== TAREAS PENDIENTES ===");
        for (int i = 0; i < pendientes.Count; i++)
        {
            Console.WriteLine($"{i}. {pendientes[i].Titulo} (Límite: {pendientes[i].FechaLimite:yyyy-MM-dd})");
        }

        Console.Write("\nSelecciona el índice de la tarea a completar: ");
        if (int.TryParse(Console.ReadLine(), out int indice) && indice >= 0 && indice < pendientes.Count)
        {
            pendientes[indice].EsCompletada = true;
            Console.WriteLine($" Tarea '{pendientes[indice].Titulo}' marcada como completada.");
        }
        else
        {
            Console.WriteLine("Índice inválido.");
        }
    }

    static void VerPendientes()
    {
        var pendientes = tareas.Where(t => !t.EsCompletada).ToList();

        if (pendientes.Count == 0)
        {
            Console.WriteLine("\n✓ ¡No hay tareas pendientes!");
            return;
        }

        Console.WriteLine("\n=== TAREAS PENDIENTES ===");
        foreach (var tarea in pendientes)
        {
            bool fechaVencida = tarea.FechaLimite < DateTime.Now.Date;

            if (fechaVencida)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($" {tarea.Titulo} (VENCIDA - Límite: {tarea.FechaLimite:yyyy-MM-dd})");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"○ {tarea.Titulo} (Límite: {tarea.FechaLimite:yyyy-MM-dd})");
            }
        }
    }

    static void CargarTareas()
    {
        if (File.Exists(archivoTareas))
        {
            try
            {
                string json = File.ReadAllText(archivoTareas);
                tareas = JsonSerializer.Deserialize<List<Tarea>>(json) ?? new();
                Console.WriteLine($"{tareas.Count} tarea(s) cargada(s) desde {archivoTareas}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar tareas: {ex.Message}");
                tareas = new();
            }
        }
        else
        {
            Console.WriteLine("No se encontraron tareas previas. Iniciando lista vacía.");
            tareas = new();
        }
    }

    static void GuardarTareas()
    {
        try
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(tareas, opciones);
            File.WriteAllText(archivoTareas, json);
            Console.WriteLine($"Tareas guardadas en {archivoTareas}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al guardar tareas: {ex.Message}");
        }
    }
}

class Tarea
{
    public string Titulo { get; set; } = "";
    public DateTime FechaLimite { get; set; }
    public bool EsCompletada { get; set; }
}
