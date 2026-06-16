using System;
using System.Collections.Generic;

bool salir = false;
while (!salir)
{
    Crud.MostrarMenu();
    string opcion = Console.ReadLine()!;

    switch (opcion)
    {
        case "1":
            Crud.LlegadaCliente();
            break;
        case "2":
            Crud.AtenderSiguiente();
            break;
        case "3":
            Crud.EstadoCola();
            break;
        case "4":
            salir = true;
            Console.WriteLine("\n¡Hasta luego!");
            break;
        default:
            Console.WriteLine("\nOpción no válida. Intenta de nuevo.\n");
            break;
    }
}

public static class Crud
{
    private static Queue<Cliente> colaEspera = new Queue<Cliente>();

    public static void MostrarMenu()
    {
        Console.WriteLine("\n===== PANTALLA DE TURNOS DEL BANCO =====");
        Console.WriteLine("1. Llegada del cliente");
        Console.WriteLine("2. Atender siguiente");
        Console.WriteLine("3. Estado de la cola");
        Console.WriteLine("4. Salir");
        Console.Write("Elige una opción: ");
    }

    public static void LlegadaCliente()
    {
        Console.WriteLine("\n--- LLEGADA DEL CLIENTE ---");
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine()!;

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("Nombre no puede estar vacío. Intenta de nuevo.\n");
            return;
        }

        Cliente cliente = new Cliente(nombre.Trim());
        colaEspera.Enqueue(cliente);
        Console.WriteLine($"Bienvenido {cliente.Nombre}, su turno es {cliente.NumeroTurno}\n");
    }

    public static void AtenderSiguiente()
    {
        Console.WriteLine("\n--- ATENDER SIGUIENTE ---");

        if (colaEspera.Count == 0)
        {
            Console.WriteLine("No hay clientes en espera.\n");
            return;
        }

        Cliente siguiente = colaEspera.Dequeue();
        Console.WriteLine($"Atendiendo al turno {siguiente.NumeroTurno} - {siguiente.Nombre}\n");
    }

    public static void EstadoCola()
    {
        Console.WriteLine("\n--- ESTADO DE LA COLA ---");

        if (colaEspera.Count == 0)
        {
            Console.WriteLine("No hay clientes esperando.\n");
            return;
        }

        Cliente siguiente = colaEspera.Peek();
        Console.WriteLine($"Clientes en espera: {colaEspera.Count}");
        Console.WriteLine($"Siguiente: turno {siguiente.NumeroTurno} - {siguiente.Nombre}\n");
    }
}

public class Cliente
{
    private static int siguienteNumero = 1;

    public int NumeroTurno { get; }
    public string Nombre { get; }

    public Cliente(string nombre)
    {
        Nombre = nombre;
        NumeroTurno = siguienteNumero++;
    }
}