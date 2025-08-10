namespace BibliotecaApp;

public class Persona
{
    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public int Edad { get; set; }

    public void Saludar()
    {
        Console.WriteLine($"hola soy {Nombre} {Apellido} y tengo {Edad} años.");
    }
}
