namespace Factory
{

    public interface IMensajeDeBienvenida
    {
        string GetMessage();
    }

    public class MensajeBienvenidaA : IMensajeDeBienvenida
    {
        public string GetMessage() =>
            "Bienvenido usuario tipo A";
    }


    public class MensajeBienvenidaB : IMensajeDeBienvenida
    {
        public string GetMessage() =>
            "Hola usuario tipo B";
    }

    public class MensajeBienvenidaC : IMensajeDeBienvenida
    {
        public string GetMessage() =>
            "Saludos usuario tipo C";
    }
}