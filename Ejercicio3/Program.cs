using System;
using System.Collections.Generic;
using System.Linq;

// Programa principal
List<Empleado> empleados = new List<Empleado>();
bool salir = false;

while (!salir)
{
    MostrarMenu();
    string opcion = Console.ReadLine()!;

    switch (opcion)
    {
        case "1":
            AgregarEmpleado(empleados);
            break;
        case "2":
            ListarEmpleados(empleados);
            break;
        case "3":
            BuscarEmpleado(empleados);
            break;
        case "4":
            EliminarEmpleado(empleados);
            break;
        case "5":
            salir = true;
            Console.WriteLine("\n¡Hasta luego!");
            break;
        default:
            Console.WriteLine("\nOpción no válida. Intenta de nuevo.\n");
            break;
    }
}

// Métodos
void MostrarMenu()
{
    Console.WriteLine("\n========== SISTEMA DE GESTIÓN DE EMPLEADOS ==========");
    Console.WriteLine("1. Agregar empleado");
    Console.WriteLine("2. Listar todos los empleados");
    Console.WriteLine("3. Buscar empleado por ID");
    Console.WriteLine("4. Eliminar empleado");
    Console.WriteLine("5. Salir");
    Console.Write("Elige una opción: ");
}

void AgregarEmpleado(List<Empleado> lista)
{
    Console.WriteLine("\n--- AGREGAR EMPLEADO ---");
    int id;
    while (true)
    {
        Console.Write("Id: ");
        if (int.TryParse(Console.ReadLine(), out id))
        {
            if (lista.Exists(e => e.Id == id))
            {
                Console.WriteLine("Error: Este id ya existe. Ingresa otro ID.");
                continue;
            }
            break;
        }
        Console.WriteLine("Error: El ID debe ser un número entero.");
    }

    Console.Write("Nombre: ");
    string nombre = Console.ReadLine()!;

    Console.Write("Puesto: ");
    string puesto = Console.ReadLine()!;

    // Validar salario no negativo
    decimal salario;
    while (true)
    {
        Console.Write("Salario: $");
        if (decimal.TryParse(Console.ReadLine(), out salario) && salario >= 0)
        {
            break;
        }
        Console.WriteLine("Error: El salario debe ser un número no negativo.");
    }

    Empleado nuevoEmpleado = new Empleado(id, nombre, puesto, salario);
    lista.Add(nuevoEmpleado);
    Console.WriteLine($" Empleado '{nombre}' agregado exitosamente con ID: {nuevoEmpleado.Id}\n");
}

void ListarEmpleados(List<Empleado> lista)
{
    Console.WriteLine("\n--- LISTA DE EMPLEADOS ---");

    if (lista.Count == 0)
    {
        Console.WriteLine("No hay empleados registrados.\n");
        return;
    }

    foreach (var emp in lista)
    {
        Console.WriteLine($"[id: {emp.Id}] {emp.Nombre} - {emp.Puesto} - ${emp.Salario:F2}");
    }
    Console.WriteLine();
}

void BuscarEmpleado(List<Empleado> lista)
{
    Console.WriteLine("\n--- BUSCAR EMPLEADO ---");
    Console.Write("Ingresa el ID a buscar: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Error: El ID debe ser un número entero.\n");
        return;
    }

    // Usar LINQ Find
    Empleado? empleado = lista.Find(e => e.Id == id);

    if (empleado != null)
    {
        Console.WriteLine("\nEmpleado encontrado:");
        Console.WriteLine($"  ID: {empleado.Id}");
        Console.WriteLine($"  Nombre: {empleado.Nombre}");
        Console.WriteLine($"  Puesto: {empleado.Puesto}");
        Console.WriteLine($"  Salario: ${empleado.Salario:F2}\n");
    }
    else
    {
        Console.WriteLine("Error: Empleado no encontrado.\n");
    }
}

void EliminarEmpleado(List<Empleado> lista)
{
    Console.WriteLine("\n--- ELIMINAR EMPLEADO ---");
    Console.Write("Ingresa el ID a eliminar: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Error: El ID debe ser un número entero.\n");
        return;
    }

    Empleado? empleado = lista.Find(e => e.Id == id);

    if (empleado != null)
    {
        lista.Remove(empleado);
        Console.WriteLine($" Empleado '{empleado.Nombre}' eliminado exitosamente.\n");
    }
    else
    {
        Console.WriteLine("Error: El ID no existe.\n");
    }
}

// Clase Empleado - sin Console.WriteLine
public class Empleado
{
   
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Puesto { get; set; }
    public decimal Salario { get; set; }

    public Empleado(int id, string nombre, string puesto, decimal salario)
    {
        Id = id;
        Nombre = nombre;
        Puesto = puesto;
        Salario = salario;
    }
}
