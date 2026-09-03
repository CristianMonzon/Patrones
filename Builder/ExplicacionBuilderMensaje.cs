namespace Builder
{
    public interface IMensajeDeBienvenida
    {
        string GetMessage();


        string GetImpovement();
    }
    public class ExplicacionBuilderMensaje : IMensajeDeBienvenida
    {
        public string GetImpovement()
        {
            return """
                Sugerencias IA:

                Usaría Builder cuando:
                - Hay muchos parámetros (más de 5 o 6).
                - Existen validaciones durante la construcción.
                - El objeto final es inmutable.
                - Hay configuraciones opcionales.
                - La construcción requiere varios pasos o recetas diferentes.

                No usaría Builder cuando:
                - Es un DTO simple.
                - Solo hay unas pocas propiedades.
                - No existen reglas de construcción.
                - Un inicializador de objetos o un record son suficientes.

                Observaciones sobre este ejemplo:
                - El Director aporta valor al centralizar distintas recetas de construcción (UsuarioA, UsuarioB, Administrador).
                - El acoplamiento entre MensajeBuilder y MensajeCompleto es correcto y forma parte de la responsabilidad del patrón.
                - El ejemplo ganaría todavía más valor si MensajeCompleto fuese inmutable y Build() realizara validaciones antes de devolver el objeto construido.
                """;
        }

        public string GetMessage()
        {
            return "Este ejemplo implementa el patrón Builder porque:\n" +
                "- MensajeCompleto representa el producto que se desea construir.\n" +
                "- MensajeBuilder sabe cómo ejecutar cada operación de construcción y cómo generar el objeto final mediante Build(), mientras que MensajeDirector decide qué operaciones utilizar para cada variante de mensaje.\n" +
                "- MensajeDirector define distintas recetas de construcción (UsuarioA, UsuarioB y Administrador), indicando qué pasos debe ejecutar el Builder en cada caso.\n" +
                "- La definición de cómo se construye cada tipo de mensaje queda separada del objeto MensajeCompleto, que representa el resultado final.\n" +
                "- Es posible definir nuevas recetas de construcción para generar distintos tipos de mensajes reutilizando el mismo Builder.\n" +
                "- El acoplamiento entre MensajeBuilder y MensajeCompleto es intencionado. Un Builder tiene la responsabilidad de construir un producto concreto, por lo que es normal que conozca la clase que genera.\n" +
                "\nResumen:\n" +
                "- MensajeDirector -> Decide QUÉ construir.\n" +
                "- MensajeBuilder  -> Sabe CÓMO construirlo.\n" +
                "- MensajeCompleto -> Es el producto final.\n";
        }

    }
}
