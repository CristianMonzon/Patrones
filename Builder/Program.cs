// See https://aka.ms/new-console-template for more information
using Builder;
Console.WriteLine("Builder → Quiero construir un objeto complejo paso a paso");
Console.WriteLine("Principios que satisface el patrón Builder:");
Console.WriteLine("Separar la construcción del objeto de su representación final.");
Console.WriteLine("Construir un objeto complejo paso a paso.");
Console.WriteLine("Permitir diferentes configuraciones del mismo objeto sin usar constructores gigantes.");
Console.WriteLine();

var builder = new MensajeBuilder(); 
var director = new MensajeDirector();
MensajeCompleto usuarioA = director.ConstruirUsuarioA(builder);
Console.WriteLine(usuarioA.ToString());
Console.WriteLine();

MensajeCompleto usuarioB = director.ConstruirUsuarioB(builder);
Console.WriteLine(usuarioB.ToString());
Console.WriteLine();

MensajeCompleto administrador = director.ConstruirAdministrador(builder);
Console.WriteLine(administrador.ToString());
Console.WriteLine();

var explicacion = new ExplicacionBuilderMensaje();
Console.WriteLine(explicacion.GetMessage());
Console.WriteLine(explicacion.GetImpovement());
Console.WriteLine();
Console.WriteLine("Fin del patrón Builder.");


