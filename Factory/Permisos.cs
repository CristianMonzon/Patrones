namespace Factory
{

    public interface ÎPermiso
    {
        string GetPermiso();
    }

    public class PermisoCompleto : ÎPermiso
    {
        public string GetPermiso() =>
            "Read, Write, Delete";
    }

    public class PermisoMedio : ÎPermiso
    {
        public string GetPermiso() =>
            "Read, Write";
    }

    public class PermisoSoloLectura : ÎPermiso
    {
        public string GetPermiso() =>
            "Read";
    }

}