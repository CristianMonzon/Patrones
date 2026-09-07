using Factory;

public class ExplicacionFactoryMethod
{

    public readonly IMensajeDeBienvenida mensajeDeBienvenida;

    public ExplicacionFactoryMethod()
    {
        mensajeDeBienvenida = new ExplicacionFactoryMethodMensaje();
    }

    public IMensajeDeBienvenida CrearMensaje()
    {
        return mensajeDeBienvenida;
    }
}

public class ExplicacionFactoryMethodMensaje : IMensajeDeBienvenida
{
    public string GetMessage()
    {
        return
            "Este ejemplo implementa Factory Method porque:\n" +
            "- UsuarioBase define métodos fábrica para crear productos.\n" +
            "- CrearMensaje() crea objetos IMensajeDeBienvenida.\n" +
            "- CrearPermiso() crea objetos IPermiso.\n" +
            "- Cada subclase (Administrador, Cliente e Invitado) decide qué productos concretos crear.\n" +
            "- El cliente trabaja contra las abstracciones IMensajeDeBienvenida e IPermiso.\n" +
            "- El cliente no necesita conocer las implementaciones concretas.\n" +
            "- El sistema cumple el principio Open/Closed (OCP).\n" +
            "- Es posible añadir nuevos tipos de usuario y nuevos productos sin modificar el código existente.\n" +
            "- Se desacopla la creación de objetos de su utilización.\n";
    }
}
