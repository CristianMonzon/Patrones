/// <summary>
/// Clase de tipo record que representa un mensaje completo con varias partes opcionales: bienvenida, despedida, error y notas.
/// </summary>
public record MensajeCompleto
{
    public string? Bienvenida { get; set; }
    public string? Despedida { get; set; }
    public string? Error { get; set; }
    public string? Notas { get; set; }

    public override string ToString()
    {
        var partes = new List<string>();

        if (!string.IsNullOrWhiteSpace(Bienvenida)) partes.Add(Bienvenida);

        if (!string.IsNullOrWhiteSpace(Notas)) partes.Add($"Nota: {Notas}");

        if (!string.IsNullOrWhiteSpace(Error)) partes.Add($"Error: {Error}");

        if (!string.IsNullOrWhiteSpace(Despedida)) partes.Add(Despedida);

        return string.Join(Environment.NewLine, partes);
    }

}


