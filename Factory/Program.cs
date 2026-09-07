// See https://aka.ms/new-console-template for more information
using Factory;

Console.WriteLine("Factory Method → La clase abastracta base UsuarioBase delega en las subclases la creación de objetos.");

{
    var administrador = new Administrador();
    administrador.CrearMensaje();
    Console.WriteLine($"Saludo {administrador.MostrarBienvenida()}");
    Console.WriteLine($"Permiso {administrador.MostrarPemiso()}");
}
{
    var cliente = new Cliente();
    cliente.CrearMensaje();
    Console.WriteLine($"Saludo {cliente.MostrarBienvenida()}");
    Console.WriteLine($"Permiso {cliente.MostrarPemiso()}");
}

{
    var invitado = new Invitado();
    invitado.CrearMensaje();
    Console.WriteLine($"Saludo: {invitado.CrearMensaje()}");
    Console.WriteLine($"Permiso {invitado.MostrarPemiso()}");
}

Console.WriteLine();
{
    var explicacionFactoryMethod = new ExplicacionFactoryMethod();
    var mensaje= explicacionFactoryMethod.mensajeDeBienvenida.GetMessage();
    Console.WriteLine(mensaje);
}

Console.WriteLine();
{
    var notasAdicionales = new NotasAdicionales();
    var mensaje = notasAdicionales.mensajeDeBienvenida.GetMessage();
    Console.WriteLine(mensaje);
}

Console.WriteLine();
Console.WriteLine("Fin del patrón Factory.");