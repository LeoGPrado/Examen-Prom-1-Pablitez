using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// Cosas por hacer : 
// El usuario debe crear su personaje 
// El usuario debe poder asignar los datos que prefiera siempre y cuando la vida y el daño no superen 100​
// Introducir la cantidad de enemigos que habrían.
// Se debe introducir cuánta vida y cuánto daño causaría cada enemigo.
// El enemigo al ser creado debe ser añadido en una lista
// El juego es por turnos, cada turno el jugador puede atacar un enemigo y luego 1 de los enemigo puede atacar al jugador.​
// Si el enemigo está muerto, el jugador ya no debe poder atacarlo.​
// Si el jugador se queda sin vida, debe mostrar un mensaje indicando derrota.​
// Si se acaban los enemigos, debe mostrar un mensaje indicando victoria
// Si termina el juego, el jugador debe poder reiniciar la partida.



namespace ExamenPablezProm1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool seguirjugando = true;
            
             while (seguirjugando)
             {
                    Console.Clear();
                    Console.WriteLine("Bienvenido al examen");
                    Random random = new Random();

                    Console.WriteLine("Cuanta vida va a tener tu personaje (Maximo 100)");
                    int vidajugador = int.Parse(Console.ReadLine());
                    if (vidajugador > 100) vidajugador = 100;
                    Console.Write("Cuanto daño causara tu jugador? (max 100): ");
                    int dañoJugador = int.Parse(Console.ReadLine());
                    if (dañoJugador > 100) dañoJugador = 100;

                    Jugador jugador = new Jugador(vidajugador, dañoJugador);
                    Console.WriteLine("Cantidad de enemigos");
                    int numeroDeEnemigos = int.Parse(Console.ReadLine());
                    List<Enemigo> enemigos = new List<Enemigo>();

                    for (int i = 0; i < numeroDeEnemigos; i++)
                    {
                        Console.WriteLine($"Enemigo {i + 1}:");
                        Console.Write("Vida: ");
                        int vidaEnemigo = int.Parse(Console.ReadLine());
                        if (vidaEnemigo > 100) vidaEnemigo = 100;

                        Console.Write("Daño: ");
                        int dañoEnemigo = int.Parse(Console.ReadLine());
                        if (dañoEnemigo > 100) dañoEnemigo = 100;
                        enemigos.Add(new Enemigo(vidaEnemigo, dañoEnemigo));

                    }
                while (jugador.SigueVivo() && enemigos.Exists(e => e.SigueVivo()))
                {
                    Console.Clear();
                    Console.WriteLine($" Vida del jugador: {jugador.Vida}");
                    Console.WriteLine("Enemigos:");

                    for (int i = 0; i < numeroDeEnemigos; i++)
                    {
                        Console.WriteLine($"{i + 1}. Vida: {enemigos[i].Vida} - Estado: {(enemigos[i].SigueVivo() ? "vivo" : "muerto")}");
                    }

                    Console.WriteLine("Escoge a quien vas a atacar");
                    int index = int.Parse(Console.ReadLine()) - 1;

                    if (index >= 0 && index < enemigos.Count && enemigos[index].SigueVivo())
                    {
                        enemigos[index].RecibirDaño(jugador.Atacar());
                        Console.WriteLine($"Atacaste a el enemigo {index + 1} causando {jugador.Atacar()} de daño.");
                    }


                    else
                    {
                        Console.WriteLine("Ese enemigo no esta disponible");
                    }

                    List<Enemigo> vivos = enemigos.FindAll(e => e.SigueVivo());

                    if (vivos.Count > 0)
                    {
                        Enemigo enemigoqueAtaca = vivos[random.Next(vivos.Count)];
                        jugador.RecibirDaño(enemigoqueAtaca.Atacar());
                        Console.WriteLine($"El enemigo te hizo {enemigoqueAtaca.Atacar()}");
                    }
                    Console.WriteLine("presiona para continuar...");
                    Console.ReadLine();
                }

                if (jugador.SigueVivo()) 
                    {
                    Console.WriteLine("¡Has derrotado a todos los enemigos!");
                    }
                else
                {
                    Console.WriteLine("Perdiste, intentalo de nuevo");
                }    
                    


              
                Console.Write("¿Quieres jugar de nuevo? pon: (Si/No): ");
                string respuesta = Console.ReadLine().ToLower();
                seguirjugando = respuesta == "si";








                    
             }
           
        }
    }
}
