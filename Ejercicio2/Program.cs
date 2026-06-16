using System;
using System.Linq;
using System.Collections.Generic;

class Program
{
	static void Main()
	{
		while (true) // ciclo principal que reinicia el proceso si la confirmación falla
		{
			string password = PromptForValidPassword();

			Console.Write("Reingrese la contraseña para confirmar: ");
			string confirm = Console.ReadLine() ?? string.Empty;

			if (confirm == password)
			{
				Console.WriteLine("Contraseña confirmada. Proceso completado.");
				break;
			}
			else
			{
				Console.WriteLine("Las contraseñas no coinciden. Reiniciando el proceso desde el principio.\n");
				// loop se repite y solicita una nueva contraseña desde cero
			}
		}
	}

	static string PromptForValidPassword()
	{
		while (true)
		{
			Console.Write("Ingrese una contraseña: ");
			string pwd = Console.ReadLine() ?? string.Empty;

			var errors = ValidatePassword(pwd);

			if (errors.Count == 0)
			{
				Console.WriteLine("La contraseña cumple todas las reglas.\n");
				return pwd;
			}

			// Mostrar feedback inmediato, una línea por regla fallida
			foreach (var err in errors)
			{
				Console.WriteLine(err);
			}
			Console.WriteLine();
			// Vuelve a pedir contraseña
		}
	}

	static List<string> ValidatePassword(string pwd)
	{
		var errors = new List<string>();

		if (pwd.Length < 12)
			errors.Add("Falta: tener al menos 12 caracteres.");

		if (!pwd.Any(char.IsUpper))
			errors.Add("Falta una mayúscula.");

		if (!pwd.Any(char.IsDigit))
			errors.Add("Falta un número.");

		var lower = pwd.ToLowerInvariant();
		if (lower.Contains("password"))
			errors.Add("No puede contener la palabra \"password\".");

		if (lower.Contains("123"))
			errors.Add("No puede contener \"123\".");

		return errors;
	}
}
