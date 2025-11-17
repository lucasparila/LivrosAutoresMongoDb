public class ResultadoVerificado
{
    public bool Status { get; }
    public string? Message { get; }
    public Exception? Exception { get; }

    public ResultadoVerificado(bool status, string? message, Exception? exception)
    {
        this.Status = status;
        this.Message = message;
        this.Exception = exception;
    }

    public override string ToString()
    {
        if (Status)
            return $"SUCESSO: {Message}";

        if (Exception != null)
            return $"ERRO: {Message}\nEXCEÇÃO: {Exception.StackTrace}";

        return $"ERRO: {Message}";
    }
}
