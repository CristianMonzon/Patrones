namespace Factory
{
    public abstract class UsuarioBase
    {
        public abstract ÎPermiso CrearPermiso();

        public abstract IMensajeDeBienvenida CrearMensaje();

        public string MostrarBienvenida()
        {
            var mensaje = CrearMensaje();
            return mensaje.GetMessage();
        }
        
        public string MostrarPemiso()
        {
            var permiso = CrearPermiso();
            return permiso.GetPermiso();
        }        
    }

    public class Administrador : UsuarioBase
    {
        public override IMensajeDeBienvenida CrearMensaje()
        {
            return new MensajeBienvenidaA();
        }

        public override ÎPermiso CrearPermiso()
        {
            return new PermisoCompleto();
        }
    }

    public class Cliente : UsuarioBase
    {
        public override IMensajeDeBienvenida CrearMensaje()
        {
            return new MensajeBienvenidaB();
        }

        public override ÎPermiso CrearPermiso()
        {
            return new PermisoMedio();
        }
    }

    public class Invitado : UsuarioBase
    {
        public override IMensajeDeBienvenida CrearMensaje()
        {
            return new MensajeBienvenidaC();
        }

        public override ÎPermiso CrearPermiso()
        {
            return new PermisoSoloLectura();
        }
    }


}