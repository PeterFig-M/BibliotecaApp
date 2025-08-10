using System.Collections.Generic;

namespace BibliotecaApp;

public class Estante
{
    public int NumeroEstante { get; set; }
    public int CapacidadMaxima { get; set; }
    public List<Libro> LibrosEnEstante { get; set; } = new();

    public bool AgregarLibro(Libro libro)
    {
        if (LibrosEnEstante.Count >= CapacidadMaxima) return false;
        LibrosEnEstante.Add(libro);
        return true;
    }

    public void MostrarContenido()
    {
        Console.WriteLine($"Estante #{NumeroEstante} (capacidad: {CapacidadMaxima})");
        if (LibrosEnEstante.Count == 0)
        {
            Console.WriteLine("Actualmente no hay libros en este estante.");
            return;
        }

        Console.WriteLine("Libros en el estante:");
        foreach (var libro in LibrosEnEstante)
            libro.MostrarInformacion();
    }
}
