using BibliotecaApp;

// ===== libros =====
var libro1 = new Libro { Titulo = "El coronel no tiene quien le escriba", Autor = "Gabriel García Márquez", AñoPublicacion = 1953 };
var libro2 = new Libro { Titulo = "Cien años de soledad", Autor = "Gabriel García Márquez", AñoPublicacion = 1967 };
var libro3 = new Libro { Titulo = "Padre rico padre pobre", Autor = "Robert T Kiyosaki", AñoPublicacion = 1997 };

// ===== personas =====
var persona1 = new Persona { Nombre = "Pedro", Apellido = "Figueroa", Edad = 25 };
var persona2 = new Persona { Nombre = "Luis", Apellido = "Sabillon", Edad = 31 };

// ===== Cel estante =====
var estante = new Estante
{
    NumeroEstante = 1,
    CapacidadMaxima = 5
};

// los libros del estante
estante.AgregarLibro(libro1);
estante.AgregarLibro(libro2);
estante.AgregarLibro(libro3);

// consola
Console.WriteLine("=== LIBROS ===");
libro1.MostrarInformacion();
libro2.MostrarInformacion();
libro3.MostrarInformacion();

Console.WriteLine("\n=== ESTANTE ===");
estante.MostrarContenido();

Console.WriteLine("\n=== PERSONAS ===");
persona1.Saludar();
persona2.Saludar();

Console.WriteLine("\nPresione una tecla para salir");
Console.ReadKey();
