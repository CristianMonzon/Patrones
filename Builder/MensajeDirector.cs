using Builder;

/// <summary>
/// Define los pasos de construcción de los distintos tipos de mensajes.
/// El Director no conoce los detalles de implementación del producto,
/// únicamente coordina los pasos que debe ejecutar el Builder.
/// </summary>
public class MensajeDirector
{
    public MensajeCompleto ConstruirUsuarioA(IMensajeBuilder builder)
    {
        return builder
            .ConBienvenida("Hola usuario A")
            .ConNotas("Estas son tus notas")
            .Build();
    }

    public MensajeCompleto ConstruirUsuarioB(IMensajeBuilder builder)
    {
        return builder
            .ConBienvenida("Hola usuario B")
            .ConError("Error en ultimo acceso")
            .Build();
    }

    public MensajeCompleto ConstruirAdministrador(IMensajeBuilder builder)
    {
        return builder
            .ConBienvenida("Hola administrador")
            .ConNotas("Acceso completo")
            .ConDespedida("Hasta luego administrador")
            .Build();
    }
}
