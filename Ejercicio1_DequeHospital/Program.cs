using System;
using System.Collections.Generic;

class Paciente
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Prioridad { get; set; }

    public override string ToString()
    {
        return $"({Id}, {Nombre}, {Prioridad})";
    }
}

class Program
{
    static void Main()
    {
        LinkedList<Paciente> deque = new LinkedList<Paciente>();

        void MostrarCola(string operacion)
        {
            Console.WriteLine($"\nDespués de {operacion}:");
            Console.WriteLine("FRONT → ");

            foreach (var p in deque)
                Console.Write(p + "  ");

            Console.WriteLine(" ← END");
        }


        deque.AddFirst(new Paciente { Id = 1, Nombre = "Ana", Prioridad = "alta" });
        MostrarCola("Agregar al frente (1, Ana, alta)");

        deque.AddLast(new Paciente { Id = 2, Nombre = "Luis", Prioridad = "baja" });
        MostrarCola("Agregar al final (2, Luis, baja)");

        deque.AddFirst(new Paciente { Id = 3, Nombre = "María", Prioridad = "alta" });
        MostrarCola("Agregar al frente (3, María, alta)");

        deque.AddLast(new Paciente { Id = 4, Nombre = "Carlos", Prioridad = "media" });
        MostrarCola("Agregar al final (4, Carlos, media)");

        deque.RemoveFirst();
        MostrarCola("Eliminar por el frente");

        deque.AddFirst(new Paciente { Id = 5, Nombre = "Jorge", Prioridad = "alta" });
        MostrarCola("Agregar al frente (5, Jorge, alta)");

        deque.RemoveLast();
        MostrarCola("Eliminar por el final");

        Console.WriteLine("\nPaciente atendido primero: " + deque.First.Value);
        Console.WriteLine("Paciente al final de la cola: " + deque.Last.Value);
    }
}
