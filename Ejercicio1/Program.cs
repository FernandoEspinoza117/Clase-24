using System;

namespace JuegoCombateTurnos
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BIENVENIDO AL JUEGO DE COMBATE ===");
            
            // 1. Creación del personaje del Jugador
            Console.Write("Introduce el nombre de tu héroe: ");
            string nombreJugador = Console.ReadLine();
            Personaje jugador;

            // Asignamos la clase según la elección
      
                jugador = new Heroe(nombreJugador);
            
            Personaje enemigo;
            enemigo = new Heroe("Orco Malvado");
            
            Console.WriteLine($"\n¡Un {enemigo.Nombre} (Clase: {enemigo.GetType().Name}) ha aparecido!");
            Console.WriteLine("========================================");

            int puntaje = 0;

            // 3. Bucle Principal del Combate
            while (jugador.EstaVivo() && enemigo.EstaVivo())
            {
                // --- TURNO DEL JUGADOR ---
                Console.WriteLine($"\n--- Turno de {jugador.Nombre} (Salud: {jugador.Salud})(Vidas: {jugador.Vidas}) ---");
                Console.WriteLine("¿Qué deseas hacer?");
                Console.WriteLine("1. Atacar");
                Console.WriteLine("2. Curarse");
                Console.Write("Elige tu acción: ");
                string accion = Console.ReadLine();


                if (accion == "1")
                {
                    int dano = jugador.Atacar();
                    enemigo.RecibirDanio(dano);
                    puntaje += 10; // Puntos por ataque exitoso
                }
                else if (accion == "2")
                {
                    jugador.Curarse();
                }
                else
                {
                    Console.WriteLine("Acción inválida, pierdes el turno por distraído.");
                }

                // Verificar si el enemigo murió tras el ataque del jugador
                if (!enemigo.EstaVivo()) break;

                // --- TURNO DEL ENEMIGO ---
                Console.WriteLine($"\n--- Turno de {enemigo.Nombre} (Vida: {enemigo.Salud}) ---");
               

                int accionEnemigo = 1; // El enemigo decide al azar entre 1 y 3

                if (accionEnemigo == 1)
                {
                    int danoEnemigo = enemigo.Atacar();
                    jugador.RecibirDanio(danoEnemigo);
                }
              
            }

            // 4. Fin del Juego y Resultados
            Console.WriteLine("\n========================================");
            Console.WriteLine("===          FIN DEL COMBATE         ===");
            Console.WriteLine("========================================");

            if (jugador.EstaVivo())
            {
                Console.WriteLine($"¡Felicidades, {jugador.Nombre}! Has derrotado al enemigo.");
                puntaje += 100; // Bono por ganar
            }
            else
            {
                Console.WriteLine("Has sido derrotado... Mejor suerte la próxima vez.");
            }

            Console.WriteLine($"Puntaje final acumulado: {puntaje} puntos.");
            Console.ReadLine(); // Pausa para que no se cierre la consola inmediatamente
        }
    }

    // CLASE BASE (POO)
    class Personaje
    { 
        public int Vidas { get; set; }
        public string Nombre { get; set; }
        public int Salud { get; set; }
        public int Ataque { get; set; }
        public bool Estacurandose { get; set; }

        public Personaje(string nombre, int salud)
        { 
            Vidas= 3;
            Nombre = nombre;
            Salud = salud;
            Ataque = new Random().Next(5, 12); // Ataque aleatorio entre 5 y 12
            Estacurandose = false;
        }

        public bool EstaVivo()
        {
            return Salud > 0;
        }

        // Método virtual para que las clases hijas lo usen o modifiquen si quieren
        public virtual int Atacar()
        {
            Console.WriteLine($"{Nombre} lanza un ataque básico e inflige {Ataque} de daño.");
            return Ataque;
        }

        public void Curarse()
        {
            Estacurandose = true;
            Console.WriteLine($"{Nombre} ha usado una pocion. ¡vida +10!");
            if(Vidas > 0)
            {
                Salud += 10;
                if (Salud > 50) Salud = 50; // Limite de salud máxima
                Vidas--;
            }
            else
            {
                Console.WriteLine($"{Nombre} no tiene pociones restantes.");
            }
        }

        public void RecibirDanio(int cantidad)
        {
           
            Console.WriteLine($"{Nombre} recibe {cantidad} de daño.");
            

            Salud -= cantidad;
            if (Salud < 0) Salud = 0; // Evitamos que la salud sea negativa
        }

        // Este método lo personalizará cada clase hija de forma obligatoria
        public virtual int UsarHabilidadEspecial()
        {
            return 0; 
        }
    }

    // ==========================================
    // CLASES HIJAS (HERENCIA)
    // ==========================================

    class Heroe : Personaje
    {
       
        public Heroe(string nombre) : base(nombre, 50) { }

    }

}